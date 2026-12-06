using System.Collections;
using System.Collections.Generic;
using CodeBase.Hero;
using CodeBase.Projectiles.Hit;
using CodeBase.Projectiles.Movement;
using CodeBase.Services.Audio;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.Weapons;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace CodeBase.Weapons
{
    public class HeroWeaponAppearance : BaseWeaponAppearance
    {
        [SerializeField] private List<GameObject> _projectiles;
        [HideInInspector] protected Vector3 _targetPosition;

        private HeroReloading _heroReloading;
        private HeroWeaponSelection _heroWeaponSelection;
        private HeroWeaponTypeId _heroWeaponTypeId;
        private HeroDeath _death;
        private HeroWeaponStaticData _heroWeaponStaticData;
        private bool _filled;
        private bool _filling;

        public void Construct(HeroDeath death, HeroReloading heroReloading, HeroWeaponSelection heroWeaponSelection)
        {
            _death = death;
            _heroReloading = heroReloading;
            _heroWeaponSelection = heroWeaponSelection;
            _projectiles = new List<GameObject>(_projectilesRespawns.Length);

            // Subscribe once. Before, every weapon selection added more handlers to every weapon,
            // so one reload started several overlapping refills.
            _heroWeaponSelection.WeaponSelected -= InitializeSelectedWeapon;
            _heroWeaponSelection.WeaponSelected += InitializeSelectedWeapon;
            _heroReloading.OnStopReloading -= ReadyToShoot;
            _heroReloading.OnStopReloading += ReadyToShoot;
        }

        // On WebGL the pool hands projectiles out asynchronously and may need several frames to create
        // more. Shooting before they arrive used to play the shot (sound, flash, ammo, cooldown) with
        // nothing to launch.
        public bool IsLoaded => !_filling && _projectiles.Count > 0;

        // Starts loading if nothing is loaded or loading: a refill can be skipped while another one runs.
        public void EnsureLoaded() =>
            ReadyToShoot();

        private void InitializeSelectedWeapon(GameObject weaponPrefab, HeroWeaponStaticData weaponStaticData,
            TrailStaticData trailStaticData)
        {
            // The event is raised for the selected weapon only; the other weapons must keep their own data.
            if (weaponPrefab != gameObject)
                return;

            base.Construct(_death, weaponStaticData.ShotVfxLifeTime, weaponStaticData.Cooldown,
                weaponStaticData.ProjectileTypeId, weaponStaticData.ShotVfxTypeId);
            _heroWeaponTypeId = weaponStaticData.WeaponTypeId;

            ReadyToShoot();
        }

        private async void ReadyToShoot()
        {
            if (_filling || !gameObject.activeInHierarchy || !_enabled || _projectileTypeId == null)
                return;

            if (_filled && _projectiles.Count != 0)
                return;

            // Getting projectiles from the pool is async (always on WebGL), so a second call could
            // start before this one finished and load two projectiles per respawn.
            _filling = true;

            try
            {
                _projectiles.Clear();

                foreach (Transform respawn in _projectilesRespawns)
                {
                    GameObject projectile = await SetNewProjectile(respawn);

                    if (projectile == null)
                        continue;

                    if (this == null)
                        return;

                    projectile.SetActive(true);
                    projectile.GetComponentInChildren<MeshRenderer>().enabled = _showProjectiles;
                    projectile.GetComponentInChildren<ProjectileBlast>()?.OffCollider();
                    _projectiles.Add(projectile);
                }

                _filled = _projectiles.Count > 0;
            }
            finally
            {
                _filling = false;
            }
        }

        public void ShootTo()
        {
            int count = _projectiles.Count;
            for (int i = 0; i < count; i++)
            {
                if (_projectiles.Count == 0) break;
                StartCoroutine(CoroutineShootTo(_projectiles[0]));
                Release(_projectiles[0]);
            }

            _shotVfxsContainer.ShowShotVfx(_shotVfxsRespawns[0]);
            PlayShootSound();
        }

        public void ReturnShotsVfx() =>
            _shotVfxsContainer.ReturnShotVfx();

        protected virtual IEnumerator CoroutineShootTo(GameObject projectile)
        {
            Launch(projectile);
            yield return _launchProjectileCooldown;
        }

        protected override void PlayShootSound()
        {
            ShotSoundId? soundId = _heroWeaponTypeId switch
            {
                HeroWeaponTypeId.GrenadeLauncher => ShotSoundId.ShotGl,
                HeroWeaponTypeId.RPG => ShotSoundId.ShotRpg,
                HeroWeaponTypeId.RocketLauncher => ShotSoundId.ShotRl,
                HeroWeaponTypeId.Mortar => ShotSoundId.ShotMortar,
                _ => null
            };

            if (soundId != null)
                _audioService.LaunchShotSound(soundId.Value, transform, _audioSource);
        }

        protected override async UniTask<GameObject> GetProjectile()
        {
            var projectile = await _poolService.GetHeroProjectile(_projectileTypeId.ToString());

            if (projectile == null)
                return null;

            _heroWeaponStaticData = _staticDataService.ForHeroWeapon(_heroWeaponTypeId);
            _constructorService.ConstructHeroProjectile(projectile, _heroWeaponStaticData.ProjectileTypeId,
                _heroWeaponStaticData.BlastTypeId, _heroWeaponTypeId);
            return projectile;
        }

        protected override void ReturnUnused(GameObject projectile) =>
            _poolService.ReturnHeroProjectile(_projectileTypeId.ToString(), projectile);

        protected override void Launch()
        {
            if (_projectiles.Count == 0) return;
            Launch(_projectiles[0]);
        }

        protected void Launch(GameObject projectile)
        {
            ProjectileMovement projectileMovement = projectile.GetComponent<ProjectileMovement>();
            TuneProjectileBeforeLaunch(projectile, projectileMovement);
        }

        protected override void Launch(Vector3 targetPosition)
        {
            if (_projectiles.Count == 0) return;
            var projectile = _projectiles[0];
            ProjectileMovement projectileMovement = projectile.GetComponent<ProjectileMovement>();
            (projectileMovement as BombMovement)?.SetTargetPosition(targetPosition);
            TuneProjectileBeforeLaunch(projectile, projectileMovement);
        }

        private void Release(GameObject projectile)
        {
            _projectiles.Remove(projectile);
            if (_projectiles.Count == 0)
                _filled = false;
        }
    }
}