using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CodeBase.Data.Progress;
using CodeBase.Data.Progress.Upgrades;
using CodeBase.Services;
using CodeBase.Services.Audio;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.StaticData;
using CodeBase.StaticData.Items;
using CodeBase.StaticData.Items.Shop.WeaponsUpgrades;
using CodeBase.StaticData.Weapons;
using UnityEngine;

namespace CodeBase.Projectiles.Hit
{
    [RequireComponent(typeof(AudioSource))]
    public class ProjectileBlast : BaseProjectileHit, IProgressReader
    {
        [SerializeField] private DestroyWithBlast _destroyWithBlast;
        [SerializeField] private LayerMask _layerMask;

        private const float BaseRatio = 1f;
        private const float BlastDuration = 2f;
        private const float SphereCastRadius = 0.2f;

        private IStaticDataService _staticDataService;
        private IAudioService _audioService;
        private ProgressData _progressData;
        private float _baseBlastRadius;
        private UpgradeItemData _blastItemData;
        private float _blastRadiusRatio = BaseRatio;
        private GameObject _prefab;
        private float _sphereRadius;
        private ParticleSystem _particleSystem;
        private GameObject _blastVfx;
        private GameObject _blastVfxPrefab;
        private HeroWeaponTypeId? _blastItemWeapon;
        private List<UpgradeItemData> _blastItemSource;
        private float _damage;
        private CapsuleCollider _hitCollider;
        private HeroWeaponTypeId? _heroWeaponTypeId;
        private AudioSource _audioSource;
        private WaitForSeconds _waitForSecondsBlast;
        private bool _exploded;

        private void Awake()
        {
            _hitCollider = GetComponent<CapsuleCollider>();
            _audioSource = GetComponent<AudioSource>();
            Tags = new[]
            {
                Constants.EnemyTag, Constants.ObstacleTag, Constants.BarrierTag, Constants.DestructableTag,
                Constants.WallTag, Constants.GroundTag
            };
        }

        public void OffCollider() =>
            _hitCollider.enabled = false;

        public void OnCollider()
        {
            _exploded = false;
            _hitCollider.enabled = transform;
        }

        private void OnEnable()
        {
            _exploded = false;
            HideBlast();

            if (_blastItemData != null)
            {
                _blastItemData.LevelChanged -= ChangeBlastSize;
                _blastItemData.LevelChanged += ChangeBlastSize;
            }
        }

        private void OnDisable()
        {
            if (_blastItemData != null)
                _blastItemData.LevelChanged -= ChangeBlastSize;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_exploded)
                return;

            string targetTag = other.gameObject.tag;

            if (IsTargetTag(targetTag))
            {
                if (_prefab != null)
                {
                    _exploded = true;
                    ShowBlast();
                    PlaySound();
                    Trail?.HideTrace();
                    _destroyWithBlast.HitAllAround(_sphereRadius, _damage);

                    if (gameObject.activeInHierarchy)
                        StartCoroutine(DestroyBlast());

                    Movement.Stop();
                }
            }
        }

        public void Construct(GameObject prefab, float radius, float damage, HeroWeaponTypeId? heroWeaponTypeId = null)
        {
            _heroWeaponTypeId = heroWeaponTypeId;
            _staticDataService ??= AllServices.Container.Single<IStaticDataService>();
            _audioService ??= AllServices.Container.Single<IAudioService>();

            _prefab = prefab;
            _baseBlastRadius = radius;
            _sphereRadius = radius;
            _damage = damage;
            _waitForSecondsBlast ??= new WaitForSeconds(BlastDuration);
            EnsureBlastVfx();

            if (_heroWeaponTypeId != null)
            {
                _progressData = AllServices.Container.Single<IPlayerProgressService>().ProgressData;
                SetBlastSize();
            }
        }

        private void PlaySound()
        {
            switch (_heroWeaponTypeId)
            {
                case HeroWeaponTypeId.GrenadeLauncher:
                    _audioService.LaunchBlastSound(BlastSoundId.BlastGrenadeLauncher, transform, _audioSource);
                    break;
                case HeroWeaponTypeId.RPG:
                    _audioService.LaunchBlastSound(BlastSoundId.BlastRocketLauncherAndRpg, transform, _audioSource);
                    break;
                case HeroWeaponTypeId.RocketLauncher:
                    _audioService.LaunchBlastSound(BlastSoundId.BlastRocketLauncherAndRpg, transform, _audioSource);
                    break;
                case HeroWeaponTypeId.Mortar:
                    _audioService.LaunchBlastSound(BlastSoundId.BlastMortar, transform, _audioSource);
                    break;
            }
        }

        private void SetBlastSize()
        {
            List<UpgradeItemData> upgrades = _progressData?.WeaponsData?.UpgradesData?.UpgradeItemDatas;

            // Pooled projectiles are constructed on every shot: search the upgrades only when the weapon
            // or the progress data changed, and drop the old subscription first.
            if (_blastItemData == null || _blastItemWeapon != _heroWeaponTypeId || !ReferenceEquals(_blastItemSource, upgrades))
            {
                if (_blastItemData != null)
                    _blastItemData.LevelChanged -= ChangeBlastSize;

                _blastItemData = upgrades?.FirstOrDefault(x =>
                    x.WeaponTypeId == _heroWeaponTypeId && x.UpgradeTypeId == UpgradeTypeId.BlastSize);
                _blastItemWeapon = _heroWeaponTypeId;
                _blastItemSource = upgrades;
            }

            if (_blastItemData != null)
            {
                _blastItemData.LevelChanged -= ChangeBlastSize;
                _blastItemData.LevelChanged += ChangeBlastSize;
            }

            ChangeBlastSize();
        }

        private void ChangeBlastSize()
        {
            _blastRadiusRatio = BaseRatio;

            if (_blastItemData != null && _blastItemData.LevelTypeId != LevelTypeId.None)
            {
                UpgradeLevelInfoStaticData levelInfo = _staticDataService?
                    .ForUpgradeLevelsInfo(_blastItemData.UpgradeTypeId, _blastItemData.LevelTypeId);

                if (levelInfo != null && levelInfo.Value > 0f)
                    _blastRadiusRatio = levelInfo.Value;
            }

            float radius = _baseBlastRadius * _blastRadiusRatio;
            _sphereRadius = radius > 0f ? radius : _baseBlastRadius;
        }

        // The blast effect is created when the projectile is set up, while reloading, instead of at the
        // moment of the hit. It is a root object kept across level loads; before, it belonged to the
        // scene, was destroyed with it and created again on the next level's first hit.
        private void EnsureBlastVfx()
        {
            if (_prefab == null || (_blastVfx != null && _blastVfxPrefab == _prefab))
                return;

            if (_blastVfx != null)
                Destroy(_blastVfx);

            _blastVfx = Instantiate(_prefab, transform.position, Quaternion.identity);
            DontDestroyOnLoad(_blastVfx);
            _blastVfxPrefab = _prefab;
            _particleSystem = _blastVfx.GetComponent<ParticleSystem>();

            if (_particleSystem != null)
                _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void ShowBlast()
        {
            EnsureBlastVfx();

            if (_blastVfx == null)
                return;

            _blastVfx.transform.position = transform.position;

            if (_particleSystem != null)
                _particleSystem.Play(true);
        }

        private void OnDestroy()
        {
            if (_blastVfx != null)
                Destroy(_blastVfx);
        }

        private void HideBlast()
        {
            if (_particleSystem != null)
                _particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private IEnumerator DestroyBlast()
        {
            yield return _waitForSecondsBlast;
            HideBlast();
        }

        public void LoadProgressData(ProgressData progressData)
        {
            _progressData = progressData;

            if (_heroWeaponTypeId != null)
                SetBlastSize();
        }
    }
}