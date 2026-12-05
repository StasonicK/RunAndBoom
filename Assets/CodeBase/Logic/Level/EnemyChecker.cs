using CodeBase.Enemy;
using UnityEngine;

namespace CodeBase.Logic.Level
{
    public class EnemyChecker : MonoBehaviour
    {
        private const float Delay = 0.2f;

        private AreaTriggersChecker _areaTriggersChecker;
        private int _count;
        private float _currentTime;

        // A checker is enabled once per check, so its state starts fresh for every check.
        private void OnEnable()
        {
            _count = 0;
            _currentTime = 0f;
        }

        private void Update()
        {
            _currentTime += Time.deltaTime;

            if (_currentTime >= Delay)
            {
                _currentTime = 0f;

                // Only report enemies. The area starts each check as open and any checker that
                // found a living enemy closes it, so one checker can't overwrite another's result.
                if (_count > 0)
                    _areaTriggersChecker.NotOpen();
            }
        }

        public void Construct(AreaTriggersChecker areaTriggersChecker) =>
            _areaTriggersChecker = areaTriggersChecker;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(Constants.EnemyTag))
            {
                EnemyHealth enemyHealth = other.gameObject.GetComponentInParent<EnemyHealth>();

                if (enemyHealth != null && enemyHealth.Current > 0)
                {
                    _count++;
                    _areaTriggersChecker.NotOpen();
                }
            }
        }
    }
}