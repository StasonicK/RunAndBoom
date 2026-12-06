using System;
using CodeBase.StaticData.Items;

namespace CodeBase.Data.Progress
{
    [Serializable]
    public class LevelingItemData : ItemData
    {
        public LevelTypeId LevelTypeId;

        public event Action LevelChanged;

        protected void InitNew()
        {
            LevelTypeId = LevelTypeId.None;
        }

        // Subscribes once: pooled and reloaded objects subscribe again on every setup, so drop any
        // earlier subscription of the same handler first.
        public void ListenLevelChanged(Action handler)
        {
            LevelChanged -= handler;
            LevelChanged += handler;
        }

        protected void Up()
        {
            LevelTypeId nextLevel = GetNextLevel();

            if (nextLevel == LevelTypeId.None)
                return;

            LevelTypeId = nextLevel;
            LevelChanged?.Invoke();
        }

        // None after the last level.
        protected LevelTypeId GetNextLevel() =>
            LevelTypeId switch
            {
                LevelTypeId.None => LevelTypeId.Level_1,
                LevelTypeId.Level_1 => LevelTypeId.Level_2,
                LevelTypeId.Level_2 => LevelTypeId.Level_3,
                _ => LevelTypeId.None
            };
    }
}