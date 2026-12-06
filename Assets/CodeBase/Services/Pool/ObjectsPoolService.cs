using System;
using System.Collections.Generic;
using System.Linq;
using CodeBase.Infrastructure.AssetManagement;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.ShotVfxs;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CodeBase.Services.Pool
{
    // The pool lives for the whole session. Its roots are DontDestroyOnLoad, so pooled objects
    // survive level loads. Before, the roots were recreated on every level load while the previous
    // scene was still active. On WebGL, Addressables instantiation is truly async, so objects ended
    // up in whichever scene was active at that moment and were destroyed with it.
    public class ObjectsPoolService : IObjectsPoolService
    {
        // Projectiles stay out until they hit or their lifetime ends (up to 10 s), so several of a kind
        // are in use at once. With 1 warmed-up object almost every shot had to wait for new ones.
        private const int InitialVfxCapacity = 3;
        private const int InitialEnemyProjectilesCapacity = 10;
        private const int InitialHeroProjectilesCapacity = 5;
        private const int AdditionalCount = 5;
        private const bool EnableDebugLog = false;

        private readonly IAssets _assets;
        private readonly Dictionary<Pools, Pool> _pools = new()
        {
            [Pools.HeroProjectiles] = new Pool(),
            [Pools.EnemyProjectiles] = new Pool(),
            [Pools.ShotVfxs] = new Pool(),
        };

        private UniTask _initialization;
        private bool _initializationStarted;

        public ObjectsPoolService(IAssets assets) => _assets = assets;

        public void GenerateObjects()
        {
            if (_initializationStarted && RootsAlive())
            {
                // Already built: take back everything still out, before the old scene is unloaded
                // and destroys the objects parented to it.
                ReclaimAll();
                return;
            }

            _initializationStarted = true;
            _initialization = Initialize().Preserve();
        }

        private bool RootsAlive() =>
            _pools.Values.All(pool => pool.Root != null);

        private async UniTask Initialize()
        {
            foreach (Pool pool in _pools.Values)
                pool.Clear();

            _pools[Pools.HeroProjectiles].Root = await InstantiateRoot(AssetAddresses.HeroProjectilesRoot);
            _pools[Pools.EnemyProjectiles].Root = await InstantiateRoot(AssetAddresses.EnemyProjectilesRoot);
            _pools[Pools.ShotVfxs].Root = await InstantiateRoot(AssetAddresses.ShotVfxsRoot);

            await UniTask.WhenAll(
                AddTypes(Pools.HeroProjectiles, InitialHeroProjectilesCapacity, ProjectileTypeId.Grenade,
                    ProjectileTypeId.RpgRocket, ProjectileTypeId.RocketLauncherRocket, ProjectileTypeId.Bomb),
                AddTypes(Pools.EnemyProjectiles, InitialEnemyProjectilesCapacity, ProjectileTypeId.PistolBullet,
                    ProjectileTypeId.RifleBullet, ProjectileTypeId.Shot),
                AddTypes(Pools.ShotVfxs, InitialVfxCapacity, ShotVfxTypeId.Grenade, ShotVfxTypeId.RpgRocket,
                    ShotVfxTypeId.RocketLauncherRocket, ShotVfxTypeId.Bomb, ShotVfxTypeId.Bullet, ShotVfxTypeId.Shot));
        }

        private async UniTask<Transform> InstantiateRoot(string address)
        {
            GameObject rootPrefab = await _assets.Load<GameObject>(address);

            if (rootPrefab == null)
            {
                Debug.LogError($"[Pool Error] Could not load root prefab at {address}");
                return null;
            }

            GameObject root = Object.Instantiate(rootPrefab);
            Object.DontDestroyOnLoad(root);
            return root.transform;
        }

        private UniTask AddTypes(Pools pool, int count, params Enum[] typeIds) =>
            UniTask.WhenAll(typeIds.Select(typeId => AddType(pool, typeId.ToString(), count)));

        private async UniTask AddType(Pools pool, string name, int count)
        {
            List<GameObject> created = await CreateObjects(pool, name, count);
            _pools[pool].Passive(name).AddRange(created);
        }

        public UniTask<GameObject> GetEnemyProjectile(string name) =>
            GetGameObject(Pools.EnemyProjectiles, name);

        public UniTask<GameObject> GetHeroProjectile(string name) =>
            GetGameObject(Pools.HeroProjectiles, name);

        public UniTask<GameObject> GetShotVfx(ShotVfxTypeId typeId) =>
            GetGameObject(Pools.ShotVfxs, typeId.ToString());

        public void ReturnEnemyProjectile(string name, GameObject go) =>
            Return(Pools.EnemyProjectiles, name, go);

        public void ReturnHeroProjectile(string name, GameObject go) =>
            Return(Pools.HeroProjectiles, name, go);

        public void ReturnShotVfx(string name, GameObject go) =>
            Return(Pools.ShotVfxs, name, go);

        private void Return(Pools pool, string name, GameObject go)
        {
            if (go == null)
                return;

            List<GameObject> passiveList = _pools[pool].Passive(name);
            List<GameObject> activeList = _pools[pool].Active(name);

            activeList.Remove(go);

            // The same object can be returned more than once (hit + lifetime end, or several
            // subscribers). Adding it twice would hand one object to two shooters later.
            if (!passiveList.Contains(go))
                passiveList.Add(go);

            go.SetActive(false);
            go.transform.SetParent(_pools[pool].Root, false);

            if (EnableDebugLog)
                GameLog.Info($"[Pool Return] {name} -> Active: {activeList.Count}, Passive: {passiveList.Count}");
        }

        private async UniTask<GameObject> GetGameObject(Pools pool, string name)
        {
            if (!_initializationStarted)
                GenerateObjects();

            // Callers may ask before the async warm-up has finished (common on WebGL).
            await _initialization;

            List<GameObject> activeList = _pools[pool].Active(name);
            List<GameObject> passiveList = _pools[pool].Passive(name);

            GameObject obj = TakeAlive(passiveList);

            if (obj == null)
            {
                activeList.RemoveAll(x => x == null);
                List<GameObject> created = await CreateObjects(pool, name, AdditionalCount);
                passiveList.AddRange(created);
                obj = TakeAlive(passiveList);

                if (EnableDebugLog)
                    Debug.LogWarning($"[Pool Extend] {name}. Active: {activeList.Count}, Passive: {passiveList.Count}");
            }

            if (obj == null)
            {
                Debug.LogError($"[Pool Error] No object available for {pool}/{name}");
                return null;
            }

            activeList.Add(obj);
            return obj;
        }

        private static GameObject TakeAlive(List<GameObject> passiveList)
        {
            while (passiveList.Count > 0)
            {
                int last = passiveList.Count - 1;
                GameObject obj = passiveList[last];
                passiveList.RemoveAt(last);

                if (obj != null)
                    return obj;
            }

            return null;
        }

        private async UniTask<List<GameObject>> CreateObjects(Pools pool, string name, int count)
        {
            var tasks = new UniTask<GameObject>[count];

            for (int i = 0; i < count; i++)
                tasks[i] = CreateObject(pool, name);

            GameObject[] results = await UniTask.WhenAll(tasks);
            var created = new List<GameObject>(count);

            foreach (GameObject result in results)
            {
                if (result != null)
                    created.Add(result);
            }

            return created;
        }

        private async UniTask<GameObject> CreateObject(Pools pool, string name)
        {
            string assetAddress = AddressOf(pool, name);
            Transform parent = _pools[pool].Root;

            if (assetAddress == null || parent == null)
            {
                Debug.LogError($"[Pool Error] Invalid asset or parent for {pool}/{name}");
                return null;
            }

            GameObject obj = await _assets.Instantiate(assetAddress, parent);

            if (obj == null)
            {
                Debug.LogError($"[Pool Error] Could not create object for {pool}/{name}");
                return null;
            }

            obj.SetActive(false);
            return obj;
        }

        private void ReclaimAll()
        {
            foreach (Pools pool in _pools.Keys)
                Reclaim(pool);
        }

        private void Reclaim(Pools pool)
        {
            foreach (KeyValuePair<string, List<GameObject>> pair in _pools[pool].ActiveByName)
            {
                List<GameObject> passiveList = _pools[pool].Passive(pair.Key);

                foreach (GameObject go in pair.Value)
                {
                    if (go == null || passiveList.Contains(go))
                        continue;

                    go.SetActive(false);
                    go.transform.SetParent(_pools[pool].Root, false);
                    passiveList.Add(go);
                }

                pair.Value.Clear();
                passiveList.RemoveAll(x => x == null);
            }
        }

        private static string AddressOf(Pools pool, string name) =>
            (pool, name) switch
            {
                (Pools.HeroProjectiles, nameof(ProjectileTypeId.Grenade)) => AssetAddresses.Grenade,
                (Pools.HeroProjectiles, nameof(ProjectileTypeId.RpgRocket)) => AssetAddresses.RpgRocket,
                (Pools.HeroProjectiles, nameof(ProjectileTypeId.RocketLauncherRocket)) =>
                    AssetAddresses.RocketLauncherRocket,
                (Pools.HeroProjectiles, nameof(ProjectileTypeId.Bomb)) => AssetAddresses.Bomb,
                (Pools.EnemyProjectiles, nameof(ProjectileTypeId.PistolBullet)) => AssetAddresses.PistolBullet,
                // Rifles shoot the same bullet as pistols.
                (Pools.EnemyProjectiles, nameof(ProjectileTypeId.RifleBullet)) => AssetAddresses.PistolBullet,
                (Pools.EnemyProjectiles, nameof(ProjectileTypeId.Shot)) => AssetAddresses.Shot,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.Bullet)) => AssetAddresses.BulletMuzzleFire,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.Shot)) => AssetAddresses.ShotMuzzleFire,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.Grenade)) => AssetAddresses.GrenadeMuzzleFire,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.RpgRocket)) => AssetAddresses.RpgMuzzleFire,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.RocketLauncherRocket)) =>
                    AssetAddresses.RocketLauncherMuzzleBlue,
                (Pools.ShotVfxs, nameof(ShotVfxTypeId.Bomb)) => AssetAddresses.BombMuzzle,
                _ => null
            };

        // One kind of pooled objects: their root, and per object name the ones in use and the spare ones.
        private class Pool
        {
            public readonly Dictionary<string, List<GameObject>> ActiveByName = new();
            private readonly Dictionary<string, List<GameObject>> _passiveByName = new();
            public Transform Root;

            public List<GameObject> Active(string name) =>
                GetOrCreate(ActiveByName, name);

            public List<GameObject> Passive(string name) =>
                GetOrCreate(_passiveByName, name);

            public void Clear()
            {
                ActiveByName.Clear();
                _passiveByName.Clear();
            }

            private static List<GameObject> GetOrCreate(Dictionary<string, List<GameObject>> lists, string name)
            {
                if (!lists.TryGetValue(name, out List<GameObject> list))
                {
                    list = new List<GameObject>();
                    lists[name] = list;
                }

                return list;
            }
        }
    }
}
