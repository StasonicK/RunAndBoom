using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud.TutorialPanel.InnerPanels
{
    public class Movement : IconsPanel
    {
        [SerializeField] private Action _moveForward;
        [SerializeField] private Action _moveBack;
        [SerializeField] private Action _moveLeft;
        [SerializeField] private Action _moveRight;
        [SerializeField] private Action _moveJoystick;

        public override void ShowForPc()
        {
            _moveForward.Show();
            _moveBack.Show();
            _moveLeft.Show();
            _moveRight.Show();
            _moveJoystick.Hide();
        }

        public override void ShowForMobile()
        {
            _moveForward.Hide();
            _moveBack.Hide();
            _moveLeft.Hide();
            _moveRight.Hide();
            _moveJoystick.Show();
        }

        protected override void ApplyTexts(Language language)
        {
            _moveForward.Text.text = LocalizationConstants.TutorialForwardButton.Get(language);
            _moveBack.Text.text = LocalizationConstants.TutorialBackButton.Get(language);
            _moveLeft.Text.text = LocalizationConstants.TutorialLeftButton.Get(language);
            _moveRight.Text.text = LocalizationConstants.TutorialRightButton.Get(language);
            _moveJoystick.Text.text = LocalizationConstants.TutorialMoveJoystick.Get(language);
        }
    }
}