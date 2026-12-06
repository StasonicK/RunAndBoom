namespace CodeBase.StaticData.Items.Shop.WeaponsUpgrades
{
    // Used as a dictionary key: IEquatable avoids boxing on every lookup and the hash covers both
    // fields (the default struct hash used only the first one).
    public struct ShopUpgradeLevelInfoData : System.IEquatable<ShopUpgradeLevelInfoData>
    {
        public UpgradeTypeId UpgradeTypeId { get; }
        public LevelTypeId LevelTypeId { get; }

        public ShopUpgradeLevelInfoData(UpgradeTypeId upgradeTypeId, LevelTypeId levelTypeId)
        {
            UpgradeTypeId = upgradeTypeId;
            LevelTypeId = levelTypeId;
        }

        public bool Equals(ShopUpgradeLevelInfoData other) =>
            UpgradeTypeId == other.UpgradeTypeId && LevelTypeId == other.LevelTypeId;

        public override bool Equals(object obj) =>
            obj is ShopUpgradeLevelInfoData other && Equals(other);

        public override int GetHashCode() =>
            ((int)UpgradeTypeId * 397) ^ (int)LevelTypeId;
    }
}