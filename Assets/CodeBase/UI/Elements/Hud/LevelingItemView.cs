using CodeBase.Data.Progress;
using CodeBase.Services;
using CodeBase.Services.StaticData;
using CodeBase.StaticData.Items;
using CodeBase.UI.Services;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.UI.Elements.Hud
{
    public abstract class LevelingItemView : MonoBehaviour
    {
        public Image MainTypeImage;
        public Image LevelTypeImage;

        protected IStaticDataService StaticDataService;
        protected LevelingItemData ItemData;
        protected ILeveling LevelingStaticData;

        private void Awake()
        {
            if (StaticDataService == null)
                StaticDataService = AllServices.Container.Single<IStaticDataService>();
        }

        private void OnEnable()
        {
            if (ItemData == null)
                return;

            Subscribe();
            ChangeLevel();
        }

        private void OnDisable() =>
            Unsubscribe();

        private void OnDestroy() =>
            Unsubscribe();

        protected void Construct(LevelingItemData itemData)
        {
            Unsubscribe();
            ItemData = itemData;
            Subscribe();
            ChangeLevel();
        }

        // Reads the static data for the current level into LevelingStaticData and sets the sprites.
        protected abstract void RefreshStaticData();

        private void Subscribe()
        {
            ItemData.LevelChanged -= ChangeLevel;
            ItemData.LevelChanged += ChangeLevel;
        }

        private void Unsubscribe()
        {
            if (ItemData != null)
                ItemData.LevelChanged -= ChangeLevel;
        }

        private void ChangeLevel()
        {
            RefreshStaticData();

            if (LevelingStaticData == null || LevelingStaticData.ILevelTypeId == LevelTypeId.None)
            {
                MainTypeImage.ChangeImageAlpha(Constants.Invisible);
                LevelTypeImage.ChangeImageAlpha(Constants.Invisible);
                return;
            }

            if (LevelingStaticData.ILevelTypeId == LevelTypeId.Level_1)
                LevelTypeImage.ChangeImageAlpha(Constants.Invisible);
            else
                LevelTypeImage.ChangeImageAlpha(Constants.Visible);

            MainTypeImage.ChangeImageAlpha(Constants.Visible);
        }
    }
}