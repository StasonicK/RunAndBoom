using CodeBase.Data.Progress.Perks;
using CodeBase.Data.Progress.Upgrades;
using CodeBase.StaticData.Items;

namespace CodeBase.Services.StaticData
{
    public static class StaticDataExtensions
    {
        // The perk's value at its current level, or notTaken while it has no level yet.
        public static float PerkValue(this IStaticDataService staticData, PerkItemData perk, float notTaken) =>
            perk == null || perk.LevelTypeId == LevelTypeId.None
                ? notTaken
                : staticData.ForPerk(perk.PerkTypeId, perk.LevelTypeId).Value;

        // The upgrade's value at its current level, or notTaken while it has no level yet.
        public static float UpgradeValue(this IStaticDataService staticData, UpgradeItemData upgrade, float notTaken) =>
            upgrade == null || upgrade.LevelTypeId == LevelTypeId.None
                ? notTaken
                : staticData.ForUpgradeLevelsInfo(upgrade.UpgradeTypeId, upgrade.LevelTypeId).Value;
    }
}
