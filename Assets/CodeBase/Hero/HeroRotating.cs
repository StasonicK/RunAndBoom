using CodeBase.Data.Settings;
using CodeBase.Services.Input;
using CodeBase.Services.PersistentProgress;
using CodeBase.UI.Elements.Hud.MobileInputPanel.Joysticks;
using UnityEngine;

namespace CodeBase.Hero
{
    public class HeroRotating : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private Camera _camera;

        [Header("Sensitivity")]
        [SerializeField] private float _desktopBaseSensitivity = 10.0f;
        [SerializeField] private float _mobileBaseSensitivity = 200.0f;

        [Header("Clamp")]
        [SerializeField] private float _edgeAngle = 85f;

        private IInputService _inputService;
        private IPlayerProgressService _playerProgressService;
        private SettingsData _settingsData;
        private LookJoystick _lookJoystick;

        private bool _isMobile;
        private bool _update;
        private bool _canRotate = true;

        private float _verticalRotation;
        private Vector2 _lookInput = Vector2.zero;
        private float _sensitivity;

        public void ConstructDesktopPlatform(IInputService inputService, IPlayerProgressService playerProgressService)
        {
            _inputService = inputService;
            _playerProgressService = playerProgressService;
            _isMobile = false;
            _update = true;

            _inputService.Looked -= OnDesktopLook;
            _inputService.Looked += OnDesktopLook;
            SubscribeSensitivity();
        }

        public void ConstructMobilePlatform(LookJoystick lookJoystick, IPlayerProgressService playerProgressService)
        {
            _lookJoystick = lookJoystick;
            _playerProgressService = playerProgressService;
            _isMobile = true;
            _update = true;

            SubscribeSensitivity();
        }

        // One sensitivity value drives both horizontal and vertical rotation.
        private void SubscribeSensitivity()
        {
            UnsubscribeSensitivity();
            _settingsData = _playerProgressService.SettingsData;
            _settingsData.AimSensitiveMultiplierChanged += UpdateSensitivity;
            UpdateSensitivity();
        }

        private void UnsubscribeSensitivity()
        {
            if (_settingsData != null)
                _settingsData.AimSensitiveMultiplierChanged -= UpdateSensitivity;
        }

        // Settings data and the input service live for the whole session; the hero is recreated on every
        // level, so without this each old hero stayed subscribed.
        private void OnDestroy()
        {
            UnsubscribeSensitivity();

            if (_inputService != null)
                _inputService.Looked -= OnDesktopLook;
        }

        private void OnDesktopLook(Vector2 lookInput) =>
            _lookInput = lookInput;

        private void UpdateSensitivity()
        {
            float baseSensitivity = _isMobile ? _mobileBaseSensitivity : _desktopBaseSensitivity;
            _sensitivity = _settingsData.AimSensitiveMultiplier * baseSensitivity;
        }

        private void Start()
        {
            TurnOff();

            Cursor.lockState = _inputService is DesktopInputService
                ? CursorLockMode.Locked
                : CursorLockMode.Confined;
        }

        private void Update()
        {
            if (!_update || !_canRotate)
                return;

            if (_isMobile)
                RotateMobile();
            else
                RotateDesktop();
        }

        private void RotateDesktop()
        {
            transform.Rotate(Vector3.up * _lookInput.x * _sensitivity * Time.deltaTime);
            _verticalRotation -= _lookInput.y * _sensitivity * Time.deltaTime;

            ClampVerticalRotation();
            _camera.transform.localRotation = Quaternion.Euler(_verticalRotation, 0, 0);
        }

        private void RotateMobile()
        {
            if (_lookJoystick.Input.sqrMagnitude <= Constants.RotationEpsilon)
                return;

            transform.Rotate(Vector3.up * _lookJoystick.Input.x * _sensitivity * Time.deltaTime);
            _verticalRotation -= _lookJoystick.Input.y * _sensitivity * Time.deltaTime;

            ClampVerticalRotation();
            _camera.transform.localRotation = Quaternion.Euler(_verticalRotation, 0, 0);
        }

        private void ClampVerticalRotation()
        {
            _verticalRotation = Mathf.Clamp(_verticalRotation, -_edgeAngle, _edgeAngle);
        }

        public void TurnOn() =>
            _canRotate = true;

        public void TurnOff()
        {
            _canRotate = false;
            _lookInput = Vector2.zero;
        }
    }
}
