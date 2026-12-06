using CodeBase.Projectiles;
using CodeBase.Projectiles.Hit;
using CodeBase.Projectiles.Movement;
using CodeBase.Services.StaticData;
using CodeBase.StaticData.Hits;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.Weapons;
using UnityEngine;

namespace CodeBase.Services.Constructor
{
    public class ConstructorService : IConstructorService
    {
        private readonly IStaticDataService _staticDataService;

        public ConstructorService(IStaticDataService staticDataService) =>
            _staticDataService = staticDataService;

        public void ConstructEnemyProjectile(GameObject projectile, float damage, ProjectileTypeId typeId)
        {
            Projectile parts = projectile.GetComponent<Projectile>();
            parts.Construct(typeId);
            parts.Movement.Construct(typeId);
            parts.Hit.Construct(damage);
        }

        public void ConstructHeroProjectile(GameObject projectile, ProjectileTypeId projectileTypeId,
            BlastTypeId blastTypeId, HeroWeaponTypeId heroWeaponTypeId)
        {
            Projectile parts = projectile.GetComponent<Projectile>();
            ProjectileStaticData projectileStaticData = _staticDataService.ForProjectile(projectileTypeId);
            BlastStaticData blastStaticData = _staticDataService.ForBlast(blastTypeId);
            TrailStaticData trailStaticData = _staticDataService.ForTrail(projectileStaticData.TrailTypeId);
            parts.Construct(projectileTypeId);
            parts.Movement
                .Construct(projectileTypeId, heroWeaponTypeId);
            parts.Blast
                .Construct(blastStaticData.Prefab, blastStaticData.Radius, blastStaticData.Damage, heroWeaponTypeId);
            parts.Trail.Construct(trailStaticData);
        }

        public void ConstructProjectileLike(GameObject projectile, GameObject newProjectile)
        {
            ProjectileTypeId projectileTypeId = projectile.GetComponent<Projectile>().ProjectileTypeId;
            Projectile newParts = newProjectile.GetComponent<Projectile>();
            ProjectileStaticData projectileStaticData;
            BlastStaticData blastStaticData;
            TrailStaticData trailStaticData;

            switch (projectileTypeId)
            {
                case ProjectileTypeId.PistolBullet:
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId);
                    break;
                case ProjectileTypeId.RifleBullet:
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId);
                    break;
                case ProjectileTypeId.Shot:
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId);
                    break;
                case ProjectileTypeId.Grenade:
                    projectileStaticData = _staticDataService.ForProjectile(projectileTypeId);
                    blastStaticData = _staticDataService.ForBlast(BlastTypeId.Grenade);
                    trailStaticData = _staticDataService.ForTrail(projectileStaticData.TrailTypeId);
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId, HeroWeaponTypeId.GrenadeLauncher);
                    newParts.Blast
                        .Construct(blastStaticData.Prefab, blastStaticData.Radius, blastStaticData.Damage,
                            HeroWeaponTypeId.GrenadeLauncher);
                    newParts.Trail.Construct(trailStaticData);
                    break;
                case ProjectileTypeId.RpgRocket:
                    projectileStaticData = _staticDataService.ForProjectile(projectileTypeId);
                    blastStaticData = _staticDataService.ForBlast(BlastTypeId.RpgRocket);
                    trailStaticData = _staticDataService.ForTrail(projectileStaticData.TrailTypeId);
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId, HeroWeaponTypeId.RPG);
                    newParts.Blast.Construct(blastStaticData.Prefab,
                        blastStaticData.Radius, blastStaticData.Damage, HeroWeaponTypeId.RPG);
                    newParts.Trail.Construct(trailStaticData);
                    break;
                case ProjectileTypeId.RocketLauncherRocket:
                    projectileStaticData = _staticDataService.ForProjectile(projectileTypeId);
                    blastStaticData = _staticDataService.ForBlast(BlastTypeId.RocketLauncherRocket);
                    trailStaticData = _staticDataService.ForTrail(projectileStaticData.TrailTypeId);
                    newParts.Construct(projectileTypeId);
                    newParts.Movement
                        .Construct(projectileTypeId, HeroWeaponTypeId.RocketLauncher);
                    newParts.Blast
                        .Construct(blastStaticData.Prefab, blastStaticData.Radius, blastStaticData.Damage,
                            HeroWeaponTypeId.RocketLauncher);
                    newParts.Trail.Construct(trailStaticData);
                    break;
                case ProjectileTypeId.Bomb:
                    projectileStaticData = _staticDataService.ForProjectile(projectileTypeId);
                    blastStaticData = _staticDataService.ForBlast(BlastTypeId.Bomb);
                    trailStaticData = _staticDataService.ForTrail(projectileStaticData.TrailTypeId);
                    newParts.Construct(projectileTypeId);
                    newParts.Movement.Construct(projectileTypeId,
                        HeroWeaponTypeId.Mortar);
                    newParts.Blast
                        .Construct(blastStaticData.Prefab, blastStaticData.Radius, blastStaticData.Damage,
                            HeroWeaponTypeId.Mortar);
                    newParts.Trail.Construct(trailStaticData);
                    break;
                case ProjectileTypeId.None: break;
            }
        }
    }
}