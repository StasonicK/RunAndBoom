using System;
using UnityEngine;

namespace CodeBase.Data.Progress.Stats
{
    [Serializable]
    public class LevelStats
    {
        private const int TargetScore = 100;
        private const int AddingForRestarts = 1;

        public SceneId SceneId;
        public MoneyData MoneyData;

        public PlayTimeData PlayTimeData;

        public RestartsData RestartsData;
        public int StarsCount;
        public int Score;
        public int MaxStarsScore;

        public LevelStats(SceneId sceneId, int targetPlayTime, int maxStarsScore, int totalEnemies)
        {
            MaxStarsScore = maxStarsScore;
            SceneId = sceneId;
            MoneyData = new MoneyData();
            PlayTimeData = new PlayTimeData(targetPlayTime);
            RestartsData = new RestartsData();
            StarsCount = (int)Constants.Zero;
            Score = (int)Constants.Zero;
        }

        public void CalculateScore()
        {
            CalculatePlayTime();
            CalculateRestarts();
            CalculateStars();
            GameLog.Info($"Score {Score}");
        }

        private void CalculatePlayTime()
        {
            Score += (int)(TargetScore * PlayTimeData.Ratio);
        }

        private void CalculateRestarts()
        {
            Score += TargetScore / (RestartsData.Count + AddingForRestarts);
        }

        private void CalculateStars()
        {
            if (Score > MaxStarsScore)
            {
                StarsCount = 3;
                return;
            }

            if (Score > MaxStarsScore * 2 / 3)
            {
                StarsCount = 2;
                return;
            }

            if (Score > MaxStarsScore / 3)
                StarsCount = 1;
        }
    }
}