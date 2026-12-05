using System;
using UnityEngine;

namespace CodeBase.Data.Progress.Stats
{
    [Serializable]
    public class PlayTimeData
    {
        public float PlayTime;
        [SerializeField] private float _targetPlayTime;

        public float Ratio => PlayTime > 0f ? _targetPlayTime / PlayTime : 0f;

        public PlayTimeData(int targetPlayTime)
        {
            _targetPlayTime = targetPlayTime;
            Clear();
        }

        public void Add(float deltaTime) =>
            PlayTime += deltaTime;

        public void Clear() =>
            PlayTime = Constants.Zero;

        public bool IsPlayTimeLessTarget() =>
            _targetPlayTime < PlayTime;

        public void Stop()
        {
        }
    }
}