using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud.TutorialPanel.InnerPanels
{
    public class Shoot : IconsPanel
    {
        [SerializeField] private Action _lmbClick;
        [SerializeField] private Action _buttonClick;

        public override void ShowForPc()
        {
            _lmbClick.Show();
            _buttonClick.Hide();
        }

        public override void ShowForMobile()
        {
            _buttonClick.Show();
            _lmbClick.Hide();
        }

        protected override void ApplyTexts(Language language)
        {
            _lmbClick.Text.text = LocalizationConstants.TutorialLmb.Get(language);
            _buttonClick.Text.text = LocalizationConstants.TutorialShootButton.Get(language);
        }
    }
}