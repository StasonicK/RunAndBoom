using CodeBase.Data.Progress;
using CodeBase.Data.Settings;
using CodeBase.Services;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.SaveLoad;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.Windows.Settings.AimSensitive
{
    public class AimSensitiveSlider : MonoBehaviour, IProgressReader
    {
        [SerializeField] private Slider _slider;

        private SettingsData _settingsData;
        private ISaveLoadService _saveLoadService;

        private void Awake()
        {
            _slider.minValue = Constants.MinAimSliderValue;
            _slider.maxValue = Constants.MaxAimSliderValue;
        }

        // Services are resolved lazily: LoadProgressData can run before Start (window hidden in the
        // same frame it was created), and the settings data can be replaced when a new game starts.
        private void ResolveServices()
        {
            _settingsData = AllServices.Container.Single<IPlayerProgressService>().SettingsData;

            if (_saveLoadService == null)
                _saveLoadService = AllServices.Container.Single<ISaveLoadService>();
        }

        private void OnEnable() =>
            _slider.onValueChanged.AddListener(ChangeValue);

        private void OnDisable() =>
            _slider.onValueChanged.RemoveListener(ChangeValue);

        private void ChangeValue(float value)
        {
            ResolveServices();
            _saveLoadService.SaveAimValue(value);
        }

        public void LoadProgressData(ProgressData progressData)
        {
            ResolveServices();
            _slider.SetValueWithoutNotify(_settingsData.AimSensitiveMultiplier);
        }
    }
}