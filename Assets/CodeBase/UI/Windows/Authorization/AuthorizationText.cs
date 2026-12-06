using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Authorization
{
    public class AuthorizationText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _messageText;
        [SerializeField] private TextMeshProUGUI _applyText;
        [SerializeField] private TextMeshProUGUI _denyText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.AuthorizationTitle.Get(language);
            _messageText.text = LocalizationConstants.AuthorizationMessage.Get(language);
            _applyText.text = LocalizationConstants.Apply.Get(language);
            _denyText.text = LocalizationConstants.Deny.Get(language);
        }
    }
}