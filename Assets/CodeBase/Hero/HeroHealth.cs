using System;
using CodeBase.Data.Progress;
using CodeBase.Data.Progress.Perks;
using CodeBase.Logic;
using CodeBase.Services.PersistentProgress;
using CodeBase.Services.StaticData;
using CodeBase.StaticData.Items;
using UnityEngine;

namespace CodeBase.Hero
{
    public class HeroHealth : MonoBehaviour, IHealth, IProgressSaver
    {
        private const float BaseRatio = 1f;
        private const float BaseArmorRatio = 0f;
        private const float ZeroValue = 0f;

        private IStaticDataService _staticDataService;
        private ProgressData _progressData;
        private PerkItemData _regenerationItemData;
        private PerkItemData _vampirismItemData;
        private PerkItemData _upMaxHealthItemData;
        private PerkItemData _armorItemData;
        private float _regenerationValue;
        private float _regenerationCurrentTime = 1f;
        private float _regenerationDelay = 1f;
        private float _vampirismValue;
        private float _maxHealthRatio = 1.0f;
        private float _armorRatio = 0.0f;

        public float Current { get; private set; }
        public float Max { get; private set; }

        public event Action HealthChanged;
        public event Action HealthDamaged;

        private void OnEnable()
        {
            _regenerationItemData?.ListenLevelChanged(ChangeRegeneration);
            _vampirismItemData?.ListenLevelChanged(ChangeVampirism);
            _upMaxHealthItemData?.ListenLevelChanged(ChangeMaxHealth);
            _armorItemData?.ListenLevelChanged(ChangeArmor);
        }

        private void OnDisable() =>
            UnsubscribePerks();

        private void UnsubscribePerks()
        {
            if (_regenerationItemData != null)
                _regenerationItemData.LevelChanged -= ChangeRegeneration;

            if (_vampirismItemData != null)
                _vampirismItemData.LevelChanged -= ChangeVampirism;

            if (_upMaxHealthItemData != null)
                _upMaxHealthItemData.LevelChanged -= ChangeMaxHealth;

            if (_armorItemData != null)
                _armorItemData.LevelChanged -= ChangeArmor;
        }

        private void Update()
        {
            TryRegenerate();
        }

        public void Recover()
        {
            _progressData.HealthState.CurrentHp = Max;
            Current = Max;
            HealthChanged?.Invoke();
        }

        private void TryRegenerate()
        {
            if (NeedRegenerate())
            {
                if (!IsDelaySpent())
                {
                    _regenerationCurrentTime -= Time.deltaTime;
                }
                else
                {
                    _regenerationCurrentTime = _regenerationDelay;
                    IncreaseCurrent(_regenerationValue);
                }
            }
        }

        private bool NeedRegenerate() =>
            _regenerationValue > 0 && Current < Max;

        private bool IsDelaySpent() =>
            _regenerationCurrentTime <= 0f;

        public void Construct(IStaticDataService staticDataService) =>
            _staticDataService = staticDataService;

        public void LoadProgressData(ProgressData progressData)
        {
            // Progress can be loaded again: drop the subscriptions to the previous perks first.
            UnsubscribePerks();
            _progressData = progressData;
            PerksData perks = _progressData.PerksData;

            _upMaxHealthItemData = perks.Get(PerkTypeId.UpMaxHealth);
            _upMaxHealthItemData.ListenLevelChanged(ChangeMaxHealth);
            _maxHealthRatio = PerkValue(_upMaxHealthItemData, BaseRatio);
            // The saved health already includes the max health perk.
            Max = _progressData.HealthState.MaxHp;
            Current = _progressData.HealthState.CurrentHp;
            HealthChanged?.Invoke();

            _regenerationItemData = perks.Get(PerkTypeId.Regeneration);
            _regenerationItemData.ListenLevelChanged(ChangeRegeneration);
            ChangeRegeneration();
            _regenerationCurrentTime = _regenerationDelay;

            _vampirismItemData = perks.Get(PerkTypeId.Vampire);
            _vampirismItemData.ListenLevelChanged(ChangeVampirism);
            // Before, the vampirism value was only read when the perk leveled up, so a perk loaded
            // from a save did nothing until the next level up.
            ChangeVampirism();

            _armorItemData = perks.Get(PerkTypeId.Armor);
            _armorItemData.ListenLevelChanged(ChangeArmor);
            ChangeArmor();
        }

        public void UpdateProgressData(ProgressData progressData)
        {
            _progressData.HealthState.CurrentHp = Current;
            _progressData.HealthState.MaxHp = Max;
        }

        public void Vampire(float enemyHealth) =>
            IncreaseCurrent(enemyHealth * _vampirismValue);

        private void ChangeRegeneration() =>
            _regenerationValue = PerkValue(_regenerationItemData, ZeroValue);

        private void ChangeVampirism() =>
            _vampirismValue = PerkValue(_vampirismItemData, ZeroValue);

        private void ChangeArmor() =>
            _armorRatio = PerkValue(_armorItemData, BaseArmorRatio);

        private void ChangeMaxHealth()
        {
            _maxHealthRatio = PerkValue(_upMaxHealthItemData, BaseRatio);
            Max = Constants.InitialMaxHp * _maxHealthRatio;
            Current = Max;
            _progressData.HealthState.MaxHp = Max;
            _progressData.HealthState.CurrentHp = Current;
            HealthChanged?.Invoke();
        }

        private float PerkValue(PerkItemData perk, float notTaken) =>
            _staticDataService.PerkValue(perk, notTaken);

        private void IncreaseCurrent(float value)
        {
            if (value <= ZeroValue)
                return;

            float next = Current + value;
            Current = next > Max ? Max : next;
            _progressData.HealthState.CurrentHp = Current;
            HealthChanged?.Invoke();
        }

        public void TakeDamage(float damage)
        {
            if (Current <= 0)
                return;

            float result = (BaseRatio - _armorRatio) * damage;
            Current -= result;
            _progressData.HealthState.CurrentHp = Current;
            HealthChanged?.Invoke();
            HealthDamaged?.Invoke();
        }
    }
}