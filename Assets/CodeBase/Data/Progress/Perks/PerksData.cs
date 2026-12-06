using System;
using System.Collections.Generic;
using System.Linq;
using CodeBase.StaticData.Items;

namespace CodeBase.Data.Progress.Perks
{
    [Serializable]
    public class PerksData
    {
        public List<PerkItemData> Perks;

        public event Action<PerkItemData> NewPerkAdded;

        public PerksData()
        {
            int count = DataExtensions.GetValues<PerkTypeId>().Count();
            Perks = new List<PerkItemData>(count);

            FillEmptyData();
        }

        private void FillEmptyData()
        {
            PerkItemData armor = new PerkItemData(PerkTypeId.Armor);
            PerkItemData regeneration = new PerkItemData(PerkTypeId.Regeneration);
            PerkItemData running = new PerkItemData(PerkTypeId.Running);
            PerkItemData vampire = new PerkItemData(PerkTypeId.Vampire);
            PerkItemData maxHealth = new PerkItemData(PerkTypeId.UpMaxHealth);

            Perks.Add(armor);
            Perks.Add(regeneration);
            Perks.Add(running);
            Perks.Add(vampire);
            Perks.Add(maxHealth);
        }

        public PerkItemData Get(PerkTypeId typeId) =>
            Perks.First(x => x.PerkTypeId == typeId);

        public void LevelUp(PerkTypeId typeId)
        {
            PerkItemData perkItemData = Get(typeId);

            if (perkItemData.LevelTypeId == LevelTypeId.Level_3)
                return;

            perkItemData.Up();

            if (perkItemData.LevelTypeId == LevelTypeId.Level_1)
                NewPerkAdded?.Invoke(perkItemData);
        }

        public PerkItemData GetNextLevelPerk(PerkTypeId typeId)
        {
            PerkItemData perk = Get(typeId);
            LevelTypeId nextLevel = perk.GetNextLevel();
            return new PerkItemData(perk.PerkTypeId, nextLevel);
        }
    }
}