using CodeBase.Logic.Updates;
using UnityEngine;

namespace CodeBase.UI.Elements.Enemy
{
    // Turns an enemy health bar to face the camera. All bars are turned from one LateUpdate, after the
    // camera has moved this frame, instead of each bar running its own endless coroutine.
    public class LookAtCamera : MonoBehaviour, ILateTickable
    {
        private Camera _camera;

        private void OnEnable() =>
            UpdateManager.Register(this);

        private void OnDisable() =>
            UpdateManager.Unregister(this);

        public void LateTick(float deltaTime)
        {
            // The hero camera can be created after the enemies, and is recreated with every level:
            // look it up again whenever the cached one is gone or off. Camera.main is cached by Unity.
            if (_camera == null || !_camera.isActiveAndEnabled)
            {
                _camera = Camera.main;

                if (_camera == null)
                    return;
            }

            Quaternion rotation = _camera.transform.rotation;
            transform.LookAt(transform.position + rotation * Vector3.back, rotation * Vector3.up);
        }
    }
}