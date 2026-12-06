using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.GameFinished
{
    public class GameFinishedText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _writeReviewText;
        [SerializeField] private TextMeshProUGUI _startNewStandardGameText;
        [SerializeField] private TextMeshProUGUI _startNewAsianGameText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.GameFinishedTitle.Get(language);
            _writeReviewText.text = LocalizationConstants.GameEndWriteReview.Get(language);
            _startNewStandardGameText.text = LocalizationConstants.GameEndStartNewStardardGame.Get(language);
            _startNewAsianGameText.text = LocalizationConstants.GameEndStartNewAsianGame.Get(language);
        }
    }
}