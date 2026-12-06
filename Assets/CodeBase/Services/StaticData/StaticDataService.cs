using System;
using System.Collections.Generic;
using System.Linq;
using CodeBase.Data.Progress;
using CodeBase.Services.Pool;
using CodeBase.StaticData.Enemies;
using CodeBase.StaticData.Hits;
using CodeBase.StaticData.Items;
using CodeBase.StaticData.Items.Gifts;
using CodeBase.StaticData.Items.Inventory;
using CodeBase.StaticData.Items.Shop.Ammo;
using CodeBase.StaticData.Items.Shop.Items;
using CodeBase.StaticData.Items.Shop.Weapons;
using CodeBase.StaticData.Items.Shop.WeaponsUpgrades;
using CodeBase.StaticData.Levels;
using CodeBase.StaticData.Projectiles;
using CodeBase.StaticData.ShotVfxs;
using CodeBase.StaticData.Weapons;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CodeBase.Services.StaticData
{
    public class StaticDataService : IStaticDataService
    {
        private const string EnemiesPath = "StaticData/Enemies";
        private const string EnemyWeaponsPath = "StaticData/EnemyWeapons";
        private const string HeroWeaponsPath = "StaticData/HeroWeapons";
        private const string InventoryUpgradeLevelsPath = "StaticData/Items/Inventory/UpgradeLevels";
        private const string InventoryUpgradesPath = "StaticData/Items/Inventory/Upgrades";
        private const string PerksPath = "StaticData/Items/Perks";
        private const string ShopAmmoPath = "StaticData/Items/Shop/Ammo";
        private const string ShopItemsPath = "StaticData/Items/Shop/Items";

        private const string ShopUpgradesUpgradableWeaponsPath =
            "StaticData/Items/Shop/Upgrades/UpgradableWeapons";

        private const string ShopUpgradesUpgradeLevelsPath = "StaticData/Items/Shop/Upgrades/UpgradeLevels";

        private const string ShopUpgradesUpgradeLevelsInfoPath =
            "StaticData/Items/Shop/Upgrades/UpgradeLevelsInfo";

        private const string ShopUpgradesPath = "StaticData/Items/Shop/Upgrades/Upgrades";
        private const string ShopWeaponsPath = "StaticData/Items/Shop/Weapons";
        private const string MoneyPath = "StaticData/Items/Money";
        private const string LevelsPath = "StaticData/Levels";
        private const string ProjectilesPath = "StaticData/Projectiles/Projectiles";
        private const string TrailsPath = "StaticData/Projectiles/Trails";
        private const string ShotVfxsPath = "StaticData/Projectiles/ShotVfxs";
        private const string BlastsPath = "StaticData/Projectiles/Blasts";

        private Dictionary<EnemyTypeId, EnemyStaticData> _enemies;
        private Dictionary<EnemyWeaponTypeId, EnemyWeaponStaticData> _enemyWeapons;
        private Dictionary<HeroWeaponTypeId, HeroWeaponStaticData> _heroWeapons;
        private Dictionary<LevelTypeId, InventoryUpgradeLevelStaticData> _inventoryUpgradeLevels;
        private Dictionary<UpgradeTypeId, InventoryUpgradeStaticData> _inventoryUpgrades;
        private Dictionary<PerkItem, PerkStaticData> _perks;
        private Dictionary<AmmoItem, ShopAmmoStaticData> _shopAmmunition;
        private Dictionary<ItemTypeId, ShopItemStaticData> _shopItems;
        private Dictionary<HeroWeaponTypeId, UpgradableWeaponStaticData> _shopUpgradableWeapons;
        private Dictionary<LevelTypeId, ShopUpgradeLevelStaticData> _shopUpgradeLevels;
        private Dictionary<ShopUpgradeLevelInfoData, UpgradeLevelInfoStaticData> _shopUpgradeLevelsInfo;
        private Dictionary<UpgradeTypeId, ShopUpgradeStaticData> _shopUpgrades;
        private Dictionary<HeroWeaponTypeId, ShopWeaponStaticData> _shopWeapons;
        private Dictionary<SceneId, LevelStaticData> _levels;
        private Dictionary<TrailTypeId, TrailStaticData> _trails;
        private Dictionary<ProjectileTypeId, ProjectileStaticData> _projectiles;
        private Dictionary<ShotVfxTypeId, ShotVfxStaticData> _shotVfxs;
        private Dictionary<BlastTypeId, BlastStaticData> _blasts;
        private Dictionary<MoneyTypeId, MoneyStaticData> _money;

        public void Load()
        {
            _enemies = Load(EnemiesPath, (EnemyStaticData x) => x.EnemyTypeId);
            _enemyWeapons = Load(EnemyWeaponsPath, (EnemyWeaponStaticData x) => x.WeaponTypeId);
            _heroWeapons = Load(HeroWeaponsPath, (HeroWeaponStaticData x) => x.WeaponTypeId);
            _levels = Load(LevelsPath, (LevelStaticData x) => x.Level);
            _projectiles = Load(ProjectilesPath, (ProjectileStaticData x) => x.ProjectileTypeId);
            _trails = Load(TrailsPath, (TrailStaticData x) => x.TrailTypeId);
            _shotVfxs = Load(ShotVfxsPath, (ShotVfxStaticData x) => x.TypeId);
            _blasts = Load(BlastsPath, (BlastStaticData x) => x.TypeId);
            _inventoryUpgradeLevels = Load(InventoryUpgradeLevelsPath,
                (InventoryUpgradeLevelStaticData x) => x.LevelTypeId);
            _inventoryUpgrades = Load(InventoryUpgradesPath, (InventoryUpgradeStaticData x) => x.UpgradeTypeId);
            _perks = Load(PerksPath, (PerkStaticData x) => new PerkItem(x.PerkTypeId, x.ILevelTypeId));
            _shopAmmunition = Load(ShopAmmoPath,
                (ShopAmmoStaticData x) => new AmmoItem(x.WeaponTypeId, x.AmmoCountType));
            _shopItems = Load(ShopItemsPath, (ShopItemStaticData x) => x.TypeId);
            _shopUpgradableWeapons = Load(ShopUpgradesUpgradableWeaponsPath,
                (UpgradableWeaponStaticData x) => x.WeaponTypeId);
            _shopUpgradeLevels = Load(ShopUpgradesUpgradeLevelsPath, (ShopUpgradeLevelStaticData x) => x.LevelTypeId);
            _shopUpgradeLevelsInfo = Load(ShopUpgradesUpgradeLevelsInfoPath,
                (UpgradeLevelInfoStaticData x) => new ShopUpgradeLevelInfoData(x.UpgradeTypeId, x.LevelTypeId));
            _shopUpgrades = Load(ShopUpgradesPath, (ShopUpgradeStaticData x) => x.UpgradeTypeId);
            _shopWeapons = Load(ShopWeaponsPath, (ShopWeaponStaticData x) => x.WeaponTypeId);
            _money = Load(MoneyPath, (MoneyStaticData x) => x.TypeId);
        }

        private static Dictionary<TKey, TData> Load<TKey, TData>(string path, Func<TData, TKey> key)
            where TData : Object =>
            Resources.LoadAll<TData>(path).ToDictionary(key);

        public EnemyStaticData ForEnemy(EnemyTypeId typeId) =>
            _enemies.GetValueOrDefault(typeId);

        public EnemyWeaponStaticData ForEnemyWeapon(EnemyWeaponTypeId typeId) =>
            _enemyWeapons.GetValueOrDefault(typeId);

        public HeroWeaponStaticData ForHeroWeapon(HeroWeaponTypeId typeId) =>
            _heroWeapons.GetValueOrDefault(typeId);

        public LevelStaticData ForLevel(SceneId sceneId) =>
            _levels.GetValueOrDefault(sceneId);

        public ShotVfxStaticData ForShotVfx(ShotVfxTypeId typeId) =>
            _shotVfxs.GetValueOrDefault(typeId);

        public ProjectileStaticData ForProjectile(ProjectileTypeId typeId) =>
            _projectiles.GetValueOrDefault(typeId);

        public TrailStaticData ForTrail(TrailTypeId typeId) =>
            _trails.GetValueOrDefault(typeId);

        public BlastStaticData ForBlast(BlastTypeId typeId) =>
            _blasts.GetValueOrDefault(typeId);

        public InventoryUpgradeLevelStaticData ForInventoryUpgradeLevel(LevelTypeId typeId) =>
            _inventoryUpgradeLevels.GetValueOrDefault(typeId);

        public InventoryUpgradeStaticData ForInventoryUpgrade(UpgradeTypeId typeId) =>
            _inventoryUpgrades.GetValueOrDefault(typeId);

        public PerkStaticData ForPerk(PerkTypeId perkTypeId, LevelTypeId levelTypeId) =>
            _perks.GetValueOrDefault(new PerkItem(perkTypeId, levelTypeId));

        public ShopAmmoStaticData ForShopAmmo(HeroWeaponTypeId typeId, AmmoCountType countType) =>
            _shopAmmunition.GetValueOrDefault(new AmmoItem(typeId, countType));

        public ShopItemStaticData ForShopItem(ItemTypeId typeId) =>
            _shopItems.GetValueOrDefault(typeId);

        public UpgradableWeaponStaticData ForUpgradableWeapon(HeroWeaponTypeId typeId) =>
            _shopUpgradableWeapons.GetValueOrDefault(typeId);

        public ShopUpgradeLevelStaticData ForShopUpgradeLevel(LevelTypeId typeId) =>
            _shopUpgradeLevels.GetValueOrDefault(typeId);

        public UpgradeLevelInfoStaticData ForUpgradeLevelsInfo(UpgradeTypeId upgradeTypeId, LevelTypeId levelTypeId) =>
            _shopUpgradeLevelsInfo.GetValueOrDefault(new ShopUpgradeLevelInfoData(upgradeTypeId, levelTypeId));

        public ShopUpgradeStaticData ForShopUpgrade(UpgradeTypeId typeId) =>
            _shopUpgrades.GetValueOrDefault(typeId);

        public ShopWeaponStaticData ForShopWeapon(HeroWeaponTypeId typeId) =>
            _shopWeapons.GetValueOrDefault(typeId);

        public MoneyStaticData ForMoney(MoneyTypeId typeId) =>
            _money.GetValueOrDefault(typeId);
    }
}