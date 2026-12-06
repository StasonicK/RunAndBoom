using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using CodeBase.UI.Windows.Common;
using TMPro;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud.TutorialPanel
{
    public class TutorialText : BaseText
    {
        [SerializeField] private TextMeshProUGUI _settingsText;
        [SerializeField] private TextMeshProUGUI _aimText;
        [SerializeField] private TextMeshProUGUI _movementText;
        [SerializeField] private TextMeshProUGUI _shootText;
        [SerializeField] private TextMeshProUGUI _weaponsText;
        [SerializeField] private TextMeshProUGUI _leaderBoardText;

        protected override void ApplyTexts(Language language)
        {
            _settingsText.text = LocalizationConstants.TutorialSettings.Get(language);
            _aimText.text = LocalizationConstants.TutorialRotation.Get(language);
            _movementText.text = LocalizationConstants.TutorialMovement.Get(language);
            _shootText.text = LocalizationConstants.TutorialShoot.Get(language);
            _weaponsText.text = LocalizationConstants.TutorialWeapons.Get(language);
            _leaderBoardText.text = LocalizationConstants.TutorialLeaderBoard.Get(language);
        }
    }
}