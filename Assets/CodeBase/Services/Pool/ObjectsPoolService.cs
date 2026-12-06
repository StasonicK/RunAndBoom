using System;
using System.Collections.Generic;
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
        private readonly Dictionary<string, List<GameObject>> _activeHeroProjectiles = new();
        private readonly Dictionary<string, List<GameObject>> _passiveHeroProjectiles = new();
        private readonly Dictionary<string, List<GameObject>> _activeEnemyProjectiles = new();
        private readonly Dictionary<string, List<GameObject>> _passiveEnemyProjectiles = new();
        private readonly Dictionary<string, List<GameObject>> _activeShotVfxs = new();
        private readonly Dictionary<string, List<GameObject>> _passiveShotVfxs = new();

        private Transform _enemyProjectilesRoot;
        private Transform _heroProjectilesRoot;
        private Transform _shotVfxsRoot;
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
            _heroProjectilesRoot != null && _enemyProjectilesRoot != null && _shotVfxsRoot != null;

        private async UniTask Initialize()
        {
            ClearAll();

            _heroProjectilesRoot = await InstantiateRoot(AssetAddresses.HeroProjectilesRoot);
            _enemyProjectilesRoot = await InstantiateRoot(AssetAddresses.EnemyProjectilesRoot);
            _shotVfxsRoot = await InstantiateRoot(AssetAddresses.ShotVfxsRoot);

            await UniTask.WhenAll(GenerateHeroProjectiles(), GenerateEnemyProjectiles(), GenerateShotVfxs());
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

        private UniTask GenerateEnemyProjectiles() =>
            UniTask.WhenAll(
                AddType(Pools.EnemyProjectiles, ProjectileTypeId.PistolBullet, InitialEnemyProjectilesCapacity),
                AddType(Pools.EnemyProjectiles, ProjectileTypeId.RifleBullet, InitialEnemyProjectilesCapacity),
                AddType(Pools.EnemyProjectiles, ProjectileTypeId.Shot, InitialEnemyProjectilesCapacity));

        private UniTask GenerateHeroProjectiles() =>
            UniTask.WhenAll(
                AddType(Pools.HeroProjectiles, ProjectileTypeId.Grenade, InitialHeroProjectilesCapacity),
                AddType(Pools.HeroProjectiles, ProjectileTypeId.RpgRocket, InitialHeroProjectilesCapacity),
                AddType(Pools.HeroProjectiles, ProjectileTypeId.RocketLauncherRocket, InitialHeroProjectilesCapacity),
                AddType(Pools.HeroProjectiles, ProjectileTypeId.Bomb, InitialHeroProjectilesCapacity));

        private UniTask GenerateShotVfxs() =>
            UniTask.WhenAll(
                AddType(Pools.ShotVfxs, ShotVfxTypeId.Grenade, InitialVfxCapacity),
                AddType(Pools.ShotVfxs, ShotVfxTypeId.RpgRocket, InitialVfxCapacity),
                AddType(Pools.ShotVfxs, ShotVfxTypeId.RocketLauncherRocket, InitialVfxCapacity),
                AddType(Pools.ShotVfxs, ShotVfxTypeId.Bomb, InitialVfxCapacity),
                AddType(Pools.ShotVfxs, ShotVfxTypeId.Bullet, InitialVfxCapacity),
                AddType(Pools.ShotVfxs, ShotVfxTypeId.Shot, InitialVfxCapacity));

        private async UniTask AddType(Pools pool, Enum typeId, int count)
        {
            string key = typeId.ToString();
            List<GameObject> created = await CreateObjects(pool, key, count);
            GetOrCreateList(PassiveOf(pool), key).AddRange(created);
            GetOrCreateList(ActiveOf(pool), key);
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

            List<GameObject> passiveList = GetOrCreateList(PassiveOf(pool), name);
            List<GameObject> activeList = GetOrCreateList(ActiveOf(pool), name);

            activeList.Remove(go);

            // The same object can be returned more than once (hit + lifetime end, or several
            // subscribers). Adding it twice would hand one object to two shooters later.
            if (!passiveList.Contains(go))
                passiveList.Add(go);

            go.SetActive(false);
            go.transform.SetParent(RootOf(pool), false);

            if (EnableDebugLog)
                GameLog.Info($"[Pool Return] {name} -> Active: {activeList.Count}, Passive: {passiveList.Count}");
        }

        private async UniTask<GameObject> GetGameObject(Pools pool, string name)
        {
            if (!_initializationStarted)
                GenerateObjects();

            // Callers may ask before the async warm-up has finished (common on WebGL).
            await _initialization;

            List<GameObject> activeList = GetOrCreateList(ActiveOf(pool), name);
            List<GameObject> passiveList = GetOrCreateList(PassiveOf(pool), name);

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
            Transform parent = RootOf(pool);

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
            Reclaim(Pools.HeroProjectiles);
            Reclaim(Pools.EnemyProjectiles);
            Reclaim(Pools.ShotVfxs);
        }

        private void Reclaim(Pools pool)
        {
            foreach (KeyValuePair<string, List<GameObject>> pair in ActiveOf(pool))
            {
                List<GameObject> passiveList = GetOrCreateList(PassiveOf(pool), pair.Key);

                foreach (GameObject go in pair.Value)
                {
                    if (go == null || passiveList.Contains(go))
                        continue;

                    go.SetActive(false);
                    go.transform.SetParent(RootOf(pool), false);
                    passiveList.Add(go);
                }

                pair.Value.Clear();
                passiveList.RemoveAll(x => x == null);
            }
        }

        private void ClearAll()
        {
            _activeHeroProjectiles.Clear();
            _passiveHeroProjectiles.Clear();
            _activeEnemyProjectiles.Clear();
            _passiveEnemyProjectiles.Clear();
            _activeShotVfxs.Clear();
            _passiveShotVfxs.Clear();
        }

        private static string AddressOf(Pools pool, string name) =>
            pool switch
            {
                Pools.HeroProjectiles when name == ProjectileTypeId.Grenade.ToString() => AssetAddresses.Grenade,
                Pools.HeroProjectiles when name == ProjectileTypeId.RpgRocket.ToString() => AssetAddresses.RpgRocket,
                Pools.HeroProjectiles when name == ProjectileTypeId.RocketLauncherRocket.ToString() =>
                    AssetAddresses.RocketLauncherRocket,
                Pools.HeroProjectiles when name == ProjectileTypeId.Bomb.ToString() => AssetAddresses.Bomb,
                Pools.EnemyProjectiles when name == ProjectileTypeId.PistolBullet.ToString() =>
                    AssetAddresses.PistolBullet,
                Pools.EnemyProjectiles when name == ProjectileTypeId.RifleBullet.ToString() =>
                    AssetAddresses.PistolBullet,
                Pools.EnemyProjectiles when name == ProjectileTypeId.Shot.ToString() => AssetAddresses.Shot,
                Pools.ShotVfxs when name == ShotVfxTypeId.Bullet.ToString() => AssetAddresses.BulletMuzzleFire,
                Pools.ShotVfxs when name == ShotVfxTypeId.Shot.ToString() => AssetAddresses.ShotMuzzleFire,
                Pools.ShotVfxs when name == ShotVfxTypeId.Grenade.ToString() => AssetAddresses.GrenadeMuzzleFire,
                Pools.ShotVfxs when name == ShotVfxTypeId.RpgRocket.ToString() => AssetAddresses.RpgMuzzleFire,
                Pools.ShotVfxs when name == ShotVfxTypeId.RocketLauncherRocket.ToString() =>
                    AssetAddresses.RocketLauncherMuzzleBlue,
                Pools.ShotVfxs when name == ShotVfxTypeId.Bomb.ToString() => AssetAddresses.BombMuzzle,
                _ => null
            };

        private Transform RootOf(Pools pool) =>
            pool switch
            {
                Pools.HeroProjectiles => _heroProjectilesRoot,
                Pools.EnemyProjectiles => _enemyProjectilesRoot,
                Pools.ShotVfxs => _shotVfxsRoot,
                _ => null
            };

        private Dictionary<string, List<GameObject>> ActiveOf(Pools pool) =>
            pool switch
            {
                Pools.HeroProjectiles => _activeHeroProjectiles,
                Pools.EnemyProjectiles => _activeEnemyProjectiles,
                _ => _activeShotVfxs
            };

        private Dictionary<string, List<GameObject>> PassiveOf(Pools pool) =>
            pool switch
            {
                Pools.HeroProjectiles => _passiveHeroProjectiles,
                Pools.EnemyProjectiles => _passiveEnemyProjectiles,
                _ => _passiveShotVfxs
            };

        private static List<GameObject> GetOrCreateList(Dictionary<string, List<GameObject>> dict, string key)
        {
            if (!dict.TryGetValue(key, out List<GameObject> list))
            {
                list = new List<GameObject>();
                dict[key] = list;
            }

            return list;
        }
    }
}
