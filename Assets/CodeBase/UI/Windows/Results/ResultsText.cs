using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Results
{
    public class ResultsText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _playTimeSecText;
        [SerializeField] private TextMeshProUGUI _restartText;
        [SerializeField] private TextMeshProUGUI _nextText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.ResultsTitle.Get(language);
            _playTimeSecText.text = LocalizationConstants.ResultsSec.Get(language);
            _restartText.text = LocalizationConstants.Restart.Get(language);
            _nextText.text = LocalizationConstants.Next.Get(language);
        }
    }
}