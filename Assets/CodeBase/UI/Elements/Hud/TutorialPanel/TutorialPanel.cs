using CodeBase.Services;
using CodeBase.Services.Input;
using CodeBase.UI.Elements.Hud.TutorialPanel.InnerPanels;
using CodeBase.UI.Services;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.Elements.Hud.TutorialPanel
{
    public class TutorialPanel : MonoBehaviour
    {
        [SerializeField] private Image _background;
        [SerializeField] private Settings _settings;
        [SerializeField] private Look _look;
        [SerializeField] private Movement _movement;
        [SerializeField] private Shoot _shoot;
        [SerializeField] private InnerPanels.Weapons _weapons;
        [SerializeField] private LeaderBoard _leaderBoard;
        [SerializeField] public bool _hideAtStage;

        private IInputService _inputService;
        private float _visibleTransparentValue = 0.07058824f;
        private bool _hidden;

        private void Awake()
        {
            _inputService = AllServices.Container.Single<IInputService>();
            _hidden = false;
        }

        private void Start()
        {
            if (_inputService is MobileInputService)
            {
                _look.ShowForMobile();
                _settings.ShowForMobile();
                _movement.ShowForMobile();
                _shoot.ShowForMobile();
                _weapons.ShowForMobile();
                _leaderBoard.ShowForMobile();
            }
            else
            {
                _look.ShowForPc();
                _settings.ShowForPc();
                _movement.ShowForPc();
                _shoot.ShowForPc();
                _weapons.ShowForPc();
                _leaderBoard.ShowForPc();
            }

            _background.ChangeImageAlpha(_visibleTransparentValue);
        }

        public void HidePanel()
        {
            if (_hideAtStage)
                return;

            ForceHidePanel();
        }

        public void ForceHidePanel()
        {
            if (_hidden)
                return;

            _settings.Hide();
            _look.Hide();
            _movement.Hide();
            _shoot.Hide();
            _weapons.Hide();
            _leaderBoard.Hide();
            _background.ChangeImageAlpha(Constants.Invisible);
            _hidden = true;
            _hideAtStage = false;
        }
    }
}