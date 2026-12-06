using CodeBase.Data.Settings;
using CodeBase.Services.Localization;
using UnityEngine;

namespace CodeBase.UI.Elements.Hud.TutorialPanel.InnerPanels
{
    public class Look : IconsPanel
    {
        [SerializeField] private Action _lookMouse;
        [SerializeField] private Action _lookJoustick;

        public override void ShowForPc()
        {
            _lookMouse.Show();
            _lookJoustick.Hide();
        }

        public override void ShowForMobile()
        {
            _lookJoustick.Show();
            _lookMouse.Hide();
        }

        protected override void ApplyTexts(Language language)
        {
            _lookJoustick.Text.text = LocalizationConstants.TutorialLookJoystick.Get(language);
            _lookMouse.Text.text = LocalizationConstants.TutorialLookMouse.Get(language);
        }
    }
}