using CodeBase.Logic.Updates;
using UnityEngine;

namespace CodeBase.Enemy.Attacks
{
    [RequireComponent(typeof(EnemyAnimator))]
    public abstract class Attack : MonoBehaviour, ITickable
    {
        [SerializeField] private EnemyAnimator _animator;

        private float _attackCooldown;
        private Transform _heroTransform;
        private float _currentAttackCooldown;

        private bool _isAttacking;
        // private bool _attackIsActive;

        private void OnEnable() =>
            UpdateManager.Register(this);

        private void OnDisable() =>
            UpdateManager.Unregister(this);

        public void Tick(float deltaTime)
        {
            UpdateCooldown(deltaTime);

            if (CanAttack())
                StartAttack();
        }

        protected void Construct(Transform heroTransform, float attackCooldown)
        {
            _heroTransform = heroTransform;
            _attackCooldown = attackCooldown;
        }

        private void UpdateCooldown(float deltaTime)
        {
            if (!CooldownUp())
                _currentAttackCooldown -= deltaTime;
        }

        private void StartAttack()
        {
            transform.LookAt(_heroTransform);
            _animator.PlayAttack();
            _isAttacking = true;
        }

        protected abstract void OnAttack();

        // public void EnableAttack() =>
        //     _attackIsActive = true;

        // public void DisableAttack() =>
        //     _attackIsActive = false;

        private void OnAttackEnded()
        {
            _currentAttackCooldown = _attackCooldown;
            _isAttacking = false;
        }

        private bool CooldownUp() =>
            _currentAttackCooldown <= 0;

        private bool CanAttack() =>
            // _attackIsActive && 
            !_isAttacking && CooldownUp();
    }
}