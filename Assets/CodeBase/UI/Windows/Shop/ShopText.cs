using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.Shop
{
    public class ShopText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _refreshText;
        [SerializeField] private TextMeshProUGUI _skipText;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.ShopTitle.Get(language);
            _refreshText.text = LocalizationConstants.ShopRefresh.Get(language);
            _skipText.text = LocalizationConstants.ShopSkip.Get(language);
        }
    }
}