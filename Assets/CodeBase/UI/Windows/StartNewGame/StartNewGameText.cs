using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.StartNewGame
{
    public class StartNewGameText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _startNewStandardGameButtonText;
        [SerializeField] private TextMeshProUGUI _startNewAsianGameButtonText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.StartNewGame.Get(language);
            _startNewStandardGameButtonText.text = LocalizationConstants.GameEndStartNewStardardGame.Get(language);
            _startNewAsianGameButtonText.text = LocalizationConstants.GameEndStartNewAsianGame.Get(language);
        }
    }
}