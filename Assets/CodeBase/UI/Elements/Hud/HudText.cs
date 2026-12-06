using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud
{
    public class HudText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _levelTitle;
        [SerializeField] private TextMeshProUGUI _grenadeLauncherText;
        [SerializeField] private TextMeshProUGUI _rpgText;
        [SerializeField] private TextMeshProUGUI _rocketLauncherText;
        [SerializeField] private TextMeshProUGUI _mortarText;

        protected override void ApplyTexts(Language language)
        {
            _levelTitle.text = LocalizationConstants.HudLevel.Get(language);
            _grenadeLauncherText.text = LocalizationConstants.HudGrenadeLauncher.Get(language);
            _rpgText.text = LocalizationConstants.HudRpg.Get(language);
            _rocketLauncherText.text = LocalizationConstants.HudRocketLauncher.Get(language);
            _mortarText.text = LocalizationConstants.HudMortar.Get(language);
        }
    }
}