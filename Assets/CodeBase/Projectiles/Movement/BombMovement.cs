using System;
using UnityEngine;

namespace CodeBase.Projectiles.Movement
{
    [RequireComponent(typeof(Rigidbody))]
    public class BombMovement : ProjectileMovement
    {
        private Rigidbody Rigidbody { get; set; }
        private Vector3 _targetPosition;

        public override event Action Stoped;

        private void Awake() =>
            Rigidbody = GetComponent<Rigidbody>();

        public void SetTargetPosition(Vector3 targetPosition) =>
            _targetPosition = targetPosition;

        public override void Launch()
        {
            StartCoroutine(LaunchTime());

            Rigidbody.isKinematic = false;
            Rigidbody.linearVelocity = Vector3.zero;
            Rigidbody.angularVelocity = Vector3.zero;
            Vector3 aim = _targetPosition - transform.position;
            float lenght = Vector3.Distance(_targetPosition, transform.position);
            float time = lenght / Speed;
            float antiGravity = -Physics.gravity.y * time / 2;
            float deltaY = (_targetPosition.y - transform.position.y) / time;
            Vector3 bombSpeed = aim.normalized * Speed;
            bombSpeed.y = antiGravity + deltaY;
            Rigidbody.linearVelocity = bombSpeed;

            // The target is a position, not a direction: face the launch velocity instead.
            if (bombSpeed.sqrMagnitude > Mathf.Epsilon)
                transform.forward = bombSpeed.normalized;
        }

        public override void Stop()
        {
            OffMove();
            Rigidbody.isKinematic = true;
            Stoped?.Invoke();
        }
    }
}