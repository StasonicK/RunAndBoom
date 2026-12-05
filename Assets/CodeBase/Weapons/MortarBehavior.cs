using System.Collections;
using CodeBase.Hero;
using CodeBase.Projectiles.Movement;
using UnityEngine;

namespace CodeBase.Weapons
{
    public class MortarBehavior : HeroWeaponAppearance
    {
        [SerializeField] private WeaponRotation _weaponRotation;

        protected override void Awake()
        {
            base.Awake();
            _weaponRotation.GotTarget += SetTarget;
        }

        private void OnDestroy()
        {
            if (_weaponRotation != null)
                _weaponRotation.GotTarget -= SetTarget;
        }

        private void SetTarget(Vector3 targetPosition) =>
            _targetPosition = targetPosition;

        protected override IEnumerator CoroutineShootTo(GameObject projectile)
        {
            BombMovement bombMovement = projectile.GetComponent<BombMovement>();

            if (bombMovement != null)
                bombMovement.SetTargetPosition(_targetPosition);

            Launch(projectile);
            yield return _launchProjectileCooldown;
        }
    }
}