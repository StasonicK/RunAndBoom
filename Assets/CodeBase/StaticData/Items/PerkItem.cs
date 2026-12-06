namespace CodeBase.StaticData.Items
{
    // Used as a dictionary key: IEquatable avoids boxing on every lookup and the hash covers both
    // fields (the default struct hash used only the first one).
    public struct PerkItem : System.IEquatable<PerkItem>
    {
        public PerkTypeId PerkTypeId { get; private set; }
        public LevelTypeId LevelTypeId { get; private set; }

        public PerkItem(PerkTypeId perkTypeId, LevelTypeId levelTypeId)
        {
            PerkTypeId = perkTypeId;
            LevelTypeId = levelTypeId;
        }

        public bool Equals(PerkItem other) =>
            PerkTypeId == other.PerkTypeId && LevelTypeId == other.LevelTypeId;

        public override bool Equals(object obj) =>
            obj is PerkItem other && Equals(other);

        public override int GetHashCode() =>
            ((int)PerkTypeId * 397) ^ (int)LevelTypeId;
    }
}