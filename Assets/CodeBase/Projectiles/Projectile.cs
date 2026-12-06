using CodeBase.Projectiles.Hit;
using CodeBase.Projectiles.Movement;
using CodeBase.Services;
using CodeBase.Services.Pool;
using CodeBase.StaticData.Projectiles;
using UnityEngine;

namespace CodeBase.Projectiles
{
    public class Projectile : MonoBehaviour
    {
        private IObjectsPoolService _objectsPoolService;
        private ProjectileMovement _projectileMovement;
        private ProjectileHit _hit;
        private ProjectileBlast _blast;
        private ProjectileTrail _trail;
        private bool _partsCached;

        public ProjectileTypeId ProjectileTypeId { get; private set; }

        // A pooled projectile is set up again on every shot. Looking its parts up once instead of
        // with several GetComponent calls per shot.
        public ProjectileMovement Movement
        {
            get
            {
                CacheParts();
                return _projectileMovement;
            }
        }

        public ProjectileHit Hit
        {
            get
            {
                CacheParts();
                return _hit;
            }
        }

        public ProjectileBlast Blast
        {
            get
            {
                CacheParts();
                return _blast;
            }
        }

        public ProjectileTrail Trail
        {
            get
            {
                CacheParts();
                return _trail;
            }
        }

        private void CacheParts()
        {
            if (_partsCached)
                return;

            _partsCached = true;
            _projectileMovement = GetComponent<ProjectileMovement>();
            _hit = GetComponentInChildren<ProjectileHit>(true);
            _blast = GetComponentInChildren<ProjectileBlast>(true);
            _trail = GetComponent<ProjectileTrail>();
        }

        public void Construct(ProjectileTypeId projectileTypeId)
        {
            ProjectileTypeId = projectileTypeId;
            CacheParts();
            // Construct runs on every reuse from the pool: re-subscribing without removing first
            // made one stop return the object to the pool several times.
            _projectileMovement.Stoped -= ReturnToRoot;
            _projectileMovement.Stoped += ReturnToRoot;
        }

        private void Awake() =>
            _objectsPoolService = AllServices.Container.Single<IObjectsPoolService>();

        private void ReturnToRoot()
        {
            switch (ProjectileTypeId)
            {
                case ProjectileTypeId.PistolBullet:
                case ProjectileTypeId.RifleBullet:
                case ProjectileTypeId.Shot:
                    _objectsPoolService.ReturnEnemyProjectile(ProjectileTypeId.ToString(), gameObject);
                    break;

                case ProjectileTypeId.None:
                case ProjectileTypeId.Grenade:
                case ProjectileTypeId.RocketLauncherRocket:
                case ProjectileTypeId.RpgRocket:
                case ProjectileTypeId.Bomb:
                default:
                    _objectsPoolService.ReturnHeroProjectile(ProjectileTypeId.ToString(), gameObject);
                    break;
            }
        }
    }
}