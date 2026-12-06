using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Settings
{
    public class SettingsText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _restartText;
        [SerializeField] private TextMeshProUGUI _startNewGameText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.SettingsTitle.Get(language);
            _restartText.text = LocalizationConstants.Restart.Get(language);
            _startNewGameText.text = LocalizationConstants.StartNewGame.Get(language);
        }
    }
}