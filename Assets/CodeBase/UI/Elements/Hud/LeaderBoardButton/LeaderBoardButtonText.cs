using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;

namespace CodeBase.UI.Elements.Hud.LeaderBoardButton
{
    public class LeaderBoardButtonText : BaseText
    {
        protected override void ApplyTexts(Language language) =>
            Title.text = LocalizationConstants.LeaderBoardTitle.Get(language);
    }
}