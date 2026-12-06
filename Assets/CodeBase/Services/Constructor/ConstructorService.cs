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

        // Sets up newProjectile as the same kind of projectile as projectile.
        public void ConstructProjectileLike(GameObject projectile, GameObject newProjectile)
        {
            ProjectileTypeId projectileTypeId = projectile.GetComponent<Projectile>().ProjectileTypeId;

            switch (projectileTypeId)
            {
                case ProjectileTypeId.PistolBullet:
                case ProjectileTypeId.RifleBullet:
                case ProjectileTypeId.Shot:
                    Projectile newParts = newProjectile.GetComponent<Projectile>();
                    newParts.Construct(projectileTypeId);
                    newParts.Movement.Construct(projectileTypeId);
                    break;
                case ProjectileTypeId.Grenade:
                    ConstructHeroProjectile(newProjectile, projectileTypeId, BlastTypeId.Grenade,
                        HeroWeaponTypeId.GrenadeLauncher);
                    break;
                case ProjectileTypeId.RpgRocket:
                    ConstructHeroProjectile(newProjectile, projectileTypeId, BlastTypeId.RpgRocket,
                        HeroWeaponTypeId.RPG);
                    break;
                case ProjectileTypeId.RocketLauncherRocket:
                    ConstructHeroProjectile(newProjectile, projectileTypeId, BlastTypeId.RocketLauncherRocket,
                        HeroWeaponTypeId.RocketLauncher);
                    break;
                case ProjectileTypeId.Bomb:
                    ConstructHeroProjectile(newProjectile, projectileTypeId, BlastTypeId.Bomb,
                        HeroWeaponTypeId.Mortar);
                    break;
            }
        }
    }
}