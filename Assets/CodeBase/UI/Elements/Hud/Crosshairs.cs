using CodeBase.Hero;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.Weapons;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud
{
    public class Crosshairs : MonoBehaviour
    {
        [SerializeField] private GameObject _grenadeLauncher;
        [SerializeField] private GameObject _rpg;
        [SerializeField] private GameObject _rocketLauncher;
        [SerializeField] private GameObject _mortar;

        private HeroWeaponSelection _heroWeaponSelection;
        private HeroWeaponTypeId _heroWeaponTypeId;
        private HeroReloading _heroReloading;
        private bool _hidden;

        public void Construct(HeroReloading heroShooting, HeroWeaponSelection heroWeaponSelection)
        {
            _heroReloading = heroShooting;
            _heroWeaponSelection = heroWeaponSelection;

            _heroReloading.OnStartReloading += Hide;
            _heroReloading.OnStopReloading += Show;
            _heroWeaponSelection.WeaponSelected += ChangeCrosshair;
        }

        private void ChangeCrosshair(GameObject arg1, HeroWeaponStaticData weaponStaticData, TrailStaticData arg3)
        {
            _heroWeaponTypeId = weaponStaticData.WeaponTypeId;
            Show();
        }

        // Reloading reports its progress every frame: hide the crosshairs once, not on every report.
        private void Hide(float f)
        {
            if (_hidden)
                return;

            _hidden = true;
            ShowOnly(null);
        }

        private void Show()
        {
            _hidden = false;
            ShowOnly(CrosshairFor(_heroWeaponTypeId));
        }

        private GameObject CrosshairFor(HeroWeaponTypeId weaponTypeId) =>
            weaponTypeId switch
            {
                HeroWeaponTypeId.GrenadeLauncher => _grenadeLauncher,
                HeroWeaponTypeId.RPG => _rpg,
                HeroWeaponTypeId.RocketLauncher => _rocketLauncher,
                HeroWeaponTypeId.Mortar => _mortar,
                _ => null
            };

        private void ShowOnly(GameObject crosshair)
        {
            _grenadeLauncher.SetActive(crosshair == _grenadeLauncher);
            _rpg.SetActive(crosshair == _rpg);
            _rocketLauncher.SetActive(crosshair == _rocketLauncher);
            _mortar.SetActive(crosshair == _mortar);
        }
    }
}