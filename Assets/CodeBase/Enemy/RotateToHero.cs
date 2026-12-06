using CodeBase.Logic;
using CodeBase.Logic.Updates;
using UnityEngine;

namespace CodeBase.Enemy
{
    public class RotateToHero : MonoBehaviour, IOnOffable, ITickable
    {
        [SerializeField] private float _speed;

        private Transform _heroTransform;
        private Vector3 _directionToLook;
        private Quaternion _targetRotation;
        private bool _run;

        private void OnEnable() =>
            UpdateManager.Register(this);

        private void OnDisable() =>
            UpdateManager.Unregister(this);

        public void Tick(float deltaTime)
        {
            if (_heroTransform && _run)
                RotateTowardsHero(deltaTime);
        }

        public void Construct(Transform heroTransform)
        {
            _heroTransform = heroTransform;
            On();
        }

        private void RotateTowardsHero(float deltaTime)
        {
            UpdatePositionToLookAt();

            // The hero is straight above/below or at the same point: no flat direction to look at.
            if (_directionToLook.sqrMagnitude < Mathf.Epsilon)
                return;

            _targetRotation = Quaternion.LookRotation(_directionToLook, Vector3.up);
            Quaternion rotation = Quaternion.Lerp(transform.rotation, _targetRotation, _speed * deltaTime);
            // Keep only the yaw, in a single transform write.
            transform.rotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
        }

        private void UpdatePositionToLookAt()
        {
            Vector3 positionDelta = _heroTransform.position - transform.position;
            _directionToLook = new Vector3(positionDelta.x, 0f, positionDelta.z).normalized;
        }

        public void On() =>
            _run = true;

        public void Off() =>
            _run = false;
    }
}