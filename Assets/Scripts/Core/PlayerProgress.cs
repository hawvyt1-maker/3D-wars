using UnityEngine;

namespace LastWarRunner
{
    public static class PlayerProgress
    {
        const string MoneyKey = "lw_money";
        const string StageKey = "lw_stage";
        const string StartUnitsKey = "lw_start_units";
        const string DamageKey = "lw_damage";
        const string FireRateKey = "lw_firerate";
        const string SpeedKey = "lw_speed";

        public static int Stage
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(StageKey, 1));
            set
            {
                PlayerPrefs.SetInt(StageKey, Mathf.Max(1, value));
                PlayerPrefs.Save();
            }
        }

        public static int Money
        {
            get => PlayerPrefs.GetInt(MoneyKey, 150);
            set
            {
                PlayerPrefs.SetInt(MoneyKey, Mathf.Max(0, value));
                PlayerPrefs.Save();
            }
        }

        public static int StartUnitsLevel
        {
            get => PlayerPrefs.GetInt(StartUnitsKey, 0);
            set { PlayerPrefs.SetInt(StartUnitsKey, value); PlayerPrefs.Save(); }
        }

        public static int DamageLevel
        {
            get => PlayerPrefs.GetInt(DamageKey, 0);
            set { PlayerPrefs.SetInt(DamageKey, value); PlayerPrefs.Save(); }
        }

        public static int FireRateLevel
        {
            get => PlayerPrefs.GetInt(FireRateKey, 0);
            set { PlayerPrefs.SetInt(FireRateKey, value); PlayerPrefs.Save(); }
        }

        public static int SpeedLevel
        {
            get => PlayerPrefs.GetInt(SpeedKey, 0);
            set { PlayerPrefs.SetInt(SpeedKey, value); PlayerPrefs.Save(); }
        }

        public static int StartUnitCount => 5 + StartUnitsLevel * 2;
        public static int BulletDamage => 1 + DamageLevel;
        public static float FireInterval => Mathf.Max(0.08f, 0.2f - FireRateLevel * 0.015f);
        public static float MoveSpeed => 7.5f + SpeedLevel * 0.6f;

        public static int CostFor(int level) => 50 + level * 40;

        public static bool TryUpgradeStartUnits()
        {
            int cost = CostFor(StartUnitsLevel);
            if (Money < cost) return false;
            Money -= cost;
            StartUnitsLevel++;
            return true;
        }

        public static bool TryUpgradeDamage()
        {
            int cost = CostFor(DamageLevel);
            if (Money < cost) return false;
            Money -= cost;
            DamageLevel++;
            return true;
        }

        public static bool TryUpgradeFireRate()
        {
            int cost = CostFor(FireRateLevel);
            if (Money < cost) return false;
            Money -= cost;
            FireRateLevel++;
            return true;
        }

        public static bool TryUpgradeSpeed()
        {
            int cost = CostFor(SpeedLevel);
            if (Money < cost) return false;
            Money -= cost;
            SpeedLevel++;
            return true;
        }
    }
}
