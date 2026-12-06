using CodeBase.Logic.Updates;
using UnityEngine;
using UnityEngine.AI;

namespace CodeBase.Enemy
{
    public class AgentMoveToHero : Follow, ITickable
    {
        // Setting a destination makes the agent recalculate its path. Doing that every frame for every
        // enemy was the biggest per-frame cost, so paths are refreshed a few times per second and only
        // when the hero has actually moved.
        private const float RepathInterval = 0.25f;
        private const float MinHeroShiftSqr = 0.25f;

        [SerializeField] private NavMeshAgent _agent;

        private Transform _heroTransform;
        private bool _move;
        private bool _isMovable;
        private float _repathTimer;
        private bool _hasDestination;
        private Vector3 _lastDestination;

        private void OnEnable() =>
            UpdateManager.Register(this);

        private void OnDisable() =>
            UpdateManager.Unregister(this);

        public void Construct(Transform heroTransform, float speed, bool isMovable)
        {
            _isMovable = isMovable;
            _heroTransform = heroTransform;
            _agent.speed = speed;
            _agent.enabled = false;
        }

        public void Tick(float deltaTime)
        {
            if (!_move || !_isMovable)
                return;

            _repathTimer -= deltaTime;

            if (_repathTimer > 0f)
                return;

            _repathTimer = RepathInterval;
            SetDestinationForAgent();
        }

        private void SetDestinationForAgent()
        {
            if (_heroTransform == null || _agent == null || !_agent.enabled || !_agent.isOnNavMesh)
                return;

            Vector3 target = _heroTransform.position;

            if (_hasDestination && (target - _lastDestination).sqrMagnitude < MinHeroShiftSqr)
                return;

            _agent.SetDestination(target);
            _lastDestination = target;
            _hasDestination = true;
        }

        public override void Move()
        {
            _move = true;
            _agent.enabled = true;
            _hasDestination = false;
            SetDestinationForAgent();
            // Spread the enemies' later path requests over different frames.
            _repathTimer = Random.Range(0f, RepathInterval);
        }

        public override void Stop()
        {
            _move = false;
            _agent.enabled = false;
        }
    }
}