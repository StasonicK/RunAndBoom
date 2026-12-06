using CodeBase.Enemy;
using UnityEngine;

namespace CodeBase.Logic.Level
{
    public class EnemyChecker : MonoBehaviour
    {
        private AreaTriggersChecker _areaTriggersChecker;
        private int _count;

        // A checker is enabled once per check, so its state starts fresh for every check.
        private void OnEnable()
        {
            _count = 0;
        }

        public bool HasEnemies => _count > 0;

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