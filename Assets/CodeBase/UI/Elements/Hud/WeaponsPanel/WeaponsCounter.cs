using System.Collections.Generic;
using CodeBase.Data.Progress;
using CodeBase.Data.Progress.Weapons;
using CodeBase.Services;
using CodeBase.Services.Localization;
using CodeBase.Services.PersistentProgress;
using CodeBase.StaticData.Weapons;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud.WeaponsPanel
{
    public class WeaponsCounter : MonoBehaviour, IProgressReader
    {
        [SerializeField] private TextMeshProUGUI _grenadeLaucher;
        [SerializeField] private TextMeshProUGUI _rpg;
        [SerializeField] private TextMeshProUGUI _rocketLaucher;
        [SerializeField] private TextMeshProUGUI _mortar;

        private ILocalizationService _localizationService;
        private ProgressData _progressData;

        private void OnEnable()
        {
            if (_progressData != null)
                Subscribe();

            if (_localizationService == null)
                _localizationService = AllServices.Container.Single<ILocalizationService>();

            _localizationService.LanguageChanged += RefreshAmmo;
        }

        private void OnDisable()
        {
            if (_progressData?.WeaponsData != null)
                _progressData.WeaponsData.WeaponsAmmoData.AmmoChanged -= ChangeAmmo;

            if (_localizationService != null)
                _localizationService.LanguageChanged -= RefreshAmmo;
        }

        public void LoadProgressData(ProgressData progressData)
        {
            _progressData = progressData;
            Subscribe();
            RefreshAmmo();
        }

        // Subscribes once, whichever of OnEnable and LoadProgressData comes first.
        private void Subscribe()
        {
            WeaponsAmmoData ammoData = _progressData.WeaponsData.WeaponsAmmoData;
            ammoData.AmmoChanged -= ChangeAmmo;
            ammoData.AmmoChanged += ChangeAmmo;
        }

        private void RefreshAmmo()
        {
            if (_progressData == null)
                return;

            foreach (KeyValuePair<HeroWeaponTypeId, int> ammo in
                     _progressData.WeaponsData.WeaponsAmmoData.Amunition.Dictionary)
                ChangeAmmo(ammo.Key, ammo.Value);
        }

        private void ChangeAmmo(HeroWeaponTypeId typeId, int ammo)
        {
            TextMeshProUGUI text = typeId switch
            {
                HeroWeaponTypeId.GrenadeLauncher => _grenadeLaucher,
                HeroWeaponTypeId.RPG => _rpg,
                HeroWeaponTypeId.RocketLauncher => _rocketLaucher,
                HeroWeaponTypeId.Mortar => _mortar,
                _ => null
            };

            if (text != null)
                text.text = $"{ammo}";
        }
    }
}
