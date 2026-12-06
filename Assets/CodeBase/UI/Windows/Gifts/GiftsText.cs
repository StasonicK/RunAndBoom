using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Gifts
{
    public class GiftsText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _nextText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.FinishTitle.Get(language);
            _nextText.text = LocalizationConstants.Next.Get(language);
        }
    }
}