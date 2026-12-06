using CodeBase.Logic;
using CodeBase.Logic.Updates;
using UnityEngine;
using UnityEngine.AI;

namespace CodeBase.Enemy
{
    [RequireComponent(typeof(NavMeshAgent))]
    [RequireComponent(typeof(EnemyAnimator))]
    public class AnimateAlongAgent : MonoBehaviour, IOnOffable, ITickable
    {
        [SerializeField] private NavMeshAgent _agent;
        [SerializeField] private EnemyAnimator _animator;

        private const float MinimalVelocitySqr = 0.1f * 0.1f;

        private bool _run;

        private void Awake() =>
            On();

        private void OnEnable() =>
            UpdateManager.Register(this);

        private void OnDisable() =>
            UpdateManager.Unregister(this);

        public void Tick(float deltaTime)
        {
            if (ShouldMove() && _run)
                _animator.Move();
            else
                _animator.StopMoving();
        }

        private bool ShouldMove()
        {
            if (_agent == null || !_agent.enabled)
                return false;

            return _agent.velocity.sqrMagnitude > MinimalVelocitySqr && _agent.remainingDistance > _agent.radius;
        }

        public void On() =>
            _run = true;

        public void Off() =>
            _run = false;
    }
}