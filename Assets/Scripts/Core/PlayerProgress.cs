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

        // Stronger fantasy curve — feel powerful like the ads
        public static int StartUnitCount => 8 + StartUnitsLevel * 3;
        public static int BulletDamage => 2 + DamageLevel * 2;
        public static float FireInterval => Mathf.Max(0.05f, 0.16f - FireRateLevel * 0.012f);
        public static float MoveSpeed => 8f + SpeedLevel * 0.75f;

        public static int CostFor(int level) => 40 + level * 35;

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
