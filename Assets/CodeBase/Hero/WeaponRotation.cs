using System;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.Weapons;
using UnityEngine;

namespace CodeBase.Hero
{
    public class WeaponRotation : MonoBehaviour
    {
        [SerializeField] private HeroWeaponSelection _weaponSelection;
        [SerializeField] private LayerMask _collidableLayers;

        private HeroWeaponStaticData _weaponStaticData;
        private GameObject _currentWeapon;
        private Camera _mainCamera;
        private float _centralPosition = 0.5f;
        private float _rotateDuration = 0.5f;
        private float _maxDistance = 25f;
        // Reused for every raycast: a new array each physics step defeated RaycastNonAlloc.
        private readonly RaycastHit[] _hits = new RaycastHit[1];

        public Action<Vector3> GotTarget;

        private void Start() =>
            _mainCamera = Camera.main;

        private void Awake() =>
            _weaponSelection.WeaponSelected += WeaponChosen;

        private void WeaponChosen(GameObject selectedWeapon, HeroWeaponStaticData weaponStaticData,
            TrailStaticData arg3)
        {
            _currentWeapon = selectedWeapon;
            _weaponStaticData = weaponStaticData;
        }

        // LateUpdate, after HeroRotating has turned the camera in Update: the weapon now aims where the
        // crosshair is this frame instead of lagging a physics step behind, and runs once per frame
        // instead of several times when the frame rate drops.
        private void LateUpdate()
        {
            if (_currentWeapon != null)
            {
                Ray ray = _mainCamera.ViewportPointToRay(new Vector3(_centralPosition, _centralPosition, 0));
                var targetPosition = MaxDistancePosition(ray);
                WeaponLookAt(targetPosition);
            }
        }

        private void WeaponLookAt(Vector3 targetPosition)
        {
            _currentWeapon.transform.LookAt(targetPosition);

            if (_weaponStaticData.WeaponTypeId == HeroWeaponTypeId.Mortar)
                GotTarget?.Invoke(targetPosition);
        }

        private Vector3 MaxDistancePosition(Ray ray)
        {
            int count = Physics.RaycastNonAlloc(ray, _hits, _maxDistance, _collidableLayers);
            return count > 0 ? _hits[0].point : ray.GetPoint(_maxDistance);
        }
    }
}