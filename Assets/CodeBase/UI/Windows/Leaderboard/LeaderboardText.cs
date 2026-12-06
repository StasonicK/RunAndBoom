using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Windows.LeaderBoard
{
    public class LeaderBoardText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _next;

        protected override void ApplyTexts(Language language)
        {
            Title.text = LocalizationConstants.LeaderBoardTitle.Get(language);
            _next.text = LocalizationConstants.Next.Get(language);
        }
    }
}