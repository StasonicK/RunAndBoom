using System;
using CodeBase.StaticData.Weapons;
using UnityEngine;

namespace CodeBase.Data.Progress.Weapons
{
    [Serializable]
    public class WeaponsAmmoData : ItemData
    {
        private const int InitialMobileGlAmmoCount = 18;
        private const int InitialMobileRpgAmmoCount = 9;
        private const int InitialMobileRlAmmoCount = 15;
        private const int InitialMobileMortarAmmoCount = 6;
        private const int InitialDesktopGlAmmoCount = 12;
        private const int InitialDesktopRpgAmmoCount = 6;
        private const int InitialDesktopRlAmmoCount = 9;
        private const int InitialDesktopMortarAmmoCount = 3;

        private HeroWeaponTypeId _currentHeroWeaponTypeId;
        public AmunitionDataDictionary Amunition = new();
        public BarrelDataDictionary Barrels = new();

        // The weapon and its new ammo count.
        public event Action<HeroWeaponTypeId, int> AmmoChanged;

        public WeaponsAmmoData(SceneId sceneId, bool isAsianMode)
        {
            if (sceneId == SceneId.Level_1)
                FillAmmo(isAsianMode);

            FillWeaponsBarrels();
        }

        // In the Asian mode the hero starts with the grenade launcher ammo only.
        private void FillAmmo(bool isAsianMode)
        {
            bool mobile = Application.isMobilePlatform;
            Amunition.Dictionary[HeroWeaponTypeId.GrenadeLauncher] =
                mobile ? InitialMobileGlAmmoCount : InitialDesktopGlAmmoCount;
            Amunition.Dictionary[HeroWeaponTypeId.RPG] =
                isAsianMode ? 0 : mobile ? InitialMobileRpgAmmoCount : InitialDesktopRpgAmmoCount;
            Amunition.Dictionary[HeroWeaponTypeId.RocketLauncher] =
                isAsianMode ? 0 : mobile ? InitialMobileRlAmmoCount : InitialDesktopRlAmmoCount;
            Amunition.Dictionary[HeroWeaponTypeId.Mortar] =
                isAsianMode ? 0 : mobile ? InitialMobileMortarAmmoCount : InitialDesktopMortarAmmoCount;
        }

        private void FillWeaponsBarrels()
        {
            Barrels.Dictionary[HeroWeaponTypeId.GrenadeLauncher] = 1;
            Barrels.Dictionary[HeroWeaponTypeId.RPG] = 1;
            Barrels.Dictionary[HeroWeaponTypeId.RocketLauncher] = 3;
            Barrels.Dictionary[HeroWeaponTypeId.Mortar] = 1;
        }

        public void SetCurrentWeapon(HeroWeaponTypeId typeId) =>
            _currentHeroWeaponTypeId = typeId;

        public void AddAmmo(HeroWeaponTypeId typeId, int ammo)
        {
            Amunition.Dictionary[typeId] += ammo;
            AmmoChanged?.Invoke(typeId, Amunition.Dictionary[typeId]);
        }

        public bool IsAmmoAvailable() =>
            Barrels.Dictionary[_currentHeroWeaponTypeId] <= Amunition.Dictionary[_currentHeroWeaponTypeId];

        public void ReduceAmmo() =>
            AddAmmo(_currentHeroWeaponTypeId, -Barrels.Dictionary[_currentHeroWeaponTypeId]);
    }
}
