using CodeBase.Data.Progress.Perks;
using CodeBase.StaticData.Items;

namespace CodeBase.UI.Elements.Hud.PerksPanel
{
    public class PerkView : LevelingItemView
    {
        private PerkItemData _perkItemData;
        private PerkStaticData _perkStaticData;

        public void Construct(PerkItemData perkItemData)
        {
            _perkItemData = perkItemData;
            base.Construct(perkItemData);
        }

        protected override void RefreshStaticData()
        {
            _perkStaticData = StaticDataService.ForPerk(_perkItemData.PerkTypeId, _perkItemData.LevelTypeId);
            LevelingStaticData = _perkStaticData;

            MainTypeImage.sprite = _perkStaticData.MainImage;
            LevelTypeImage.sprite = _perkStaticData.ILevel;
        }
    }
}