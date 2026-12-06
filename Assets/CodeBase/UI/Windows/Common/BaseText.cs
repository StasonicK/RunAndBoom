using CodeBase.Data.Settings;
using CodeBase.Services;
using CodeBase.Services.Localization;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Common
{
    public abstract class BaseText : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI Title;

        private ILocalizationService _localizationService;

        private void OnEnable()
        {
            _localizationService = AllServices.Container.Single<ILocalizationService>();
            _localizationService.LanguageChanged += ChangeText;
        }

        private void OnDisable()
        {
            if (_localizationService != null)
                _localizationService.LanguageChanged -= ChangeText;
        }

        private void Start() =>
            ChangeText();

        // Sets every text of this element for the language.
        protected virtual void ApplyTexts(Language language)
        {
        }

        public void ChangeText() =>
            ApplyTexts(AllServices.Container.Single<ILocalizationService>().Language);
    }
}