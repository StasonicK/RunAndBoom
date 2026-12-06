using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Death
{
    public class DeathText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _recoverText;
        [SerializeField] private TextMeshProUGUI _restartText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.DeathTitle.Get(language);
            _recoverText.text = LocalizationConstants.DeathRecover.Get(language);
            _restartText.text = LocalizationConstants.Restart.Get(language);
        }
    }
}