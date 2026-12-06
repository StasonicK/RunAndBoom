using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CodeBase.Logic.Level
{
    public class AreaTriggersChecker : MonoBehaviour
    {
        [SerializeField] private List<EnemyChecker> _enemyCheckers;

        private const float OffEnemyCheckersTime = 0.2f;

        private bool _open;
        private bool _tempOpen;
        private WaitForSeconds _offEnemyCheckersDelay;
        private Coroutine _offEnemyCheckersCoroutine;
        private float _currentTime;

        public Action Cleared;

        private void Awake()
        {
            _offEnemyCheckersDelay = new WaitForSeconds(OffEnemyCheckersTime);

            foreach (EnemyChecker enemyChecker in _enemyCheckers)
            {
                enemyChecker.Construct(this);
                enemyChecker.gameObject.SetActive(false);
            }
        }

        public void CheckTriggersForEnemies()
        {
            // The area counts as cleared unless a checker finds a living enemy during this check.
            _open = true;

            foreach (EnemyChecker enemyChecker in _enemyCheckers)
            {
                // Re-enable so a restarted check resets the checker and sees overlapping enemies again.
                enemyChecker.gameObject.SetActive(false);
                enemyChecker.gameObject.SetActive(true);
            }

            if (_offEnemyCheckersCoroutine != null)
                StopCoroutine(_offEnemyCheckersCoroutine);

            _offEnemyCheckersCoroutine = StartCoroutine(CoroutineOffEnemyCheckers());
        }

        private IEnumerator CoroutineOffEnemyCheckers()
        {
            yield return _offEnemyCheckersDelay;
            _offEnemyCheckersCoroutine = null;
            FinishCheck();
        }

        // Decides the check once, when it ends, instead of polling for that moment every frame.
        private void FinishCheck()
        {
            // A checker that still has a living enemy keeps the area closed, even if it was opened
            // meanwhile (each checker's Update used to repeat this every 0.2 s).
            foreach (EnemyChecker enemyChecker in _enemyCheckers)
            {
                if (enemyChecker.HasEnemies)
                    _open = false;
            }

            bool cleared = _open;
            OffEnemyCheckers();

            if (cleared)
                Cleared?.Invoke();
        }

        public void NotOpen() =>
            _open = false;

        public void Open() =>
            _open = true;

        private void OffEnemyCheckers()
        {
            foreach (EnemyChecker enemyChecker in _enemyCheckers)
                enemyChecker.gameObject.SetActive(false);
        }
    }
}