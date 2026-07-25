using UnityEngine;

namespace LastWarRunner
{
    /// <summary>In-run + meta weapon power for Last War style fantasy.</summary>
    public static class WeaponLoadout
    {
        const string TierKey = "lw_weapon_tier";

        public static int MetaTier
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(TierKey, 0), 0, 3);
            set
            {
                PlayerPrefs.SetInt(TierKey, Mathf.Clamp(value, 0, 3));
                PlayerPrefs.Save();
            }
        }

        public static int RunBonusTier;

        public static int CurrentTier => Mathf.Clamp(MetaTier + RunBonusTier, 0, 3);

        public static string TierName
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return "Rifle";
                    case 1: return "Gatling";
                    case 2: return "Rocket";
                    default: return "Beam Dual";
                }
            }
        }

        public static Color BulletColor
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return new Color(0.45f, 0.85f, 1f); // light blue like ad
                    case 1: return new Color(1f, 0.92f, 0.3f);
                    case 2: return new Color(1f, 0.45f, 0.15f);
                    default: return new Color(0.5f, 1f, 1f);
                }
            }
        }

        public static float BulletScale
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return 0.18f;
                    case 1: return 0.16f;
                    case 2: return 0.28f;
                    default: return 0.2f;
                }
            }
        }

        public static int DamageMult
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return 1;
                    case 1: return 2;
                    case 2: return 4;
                    default: return 6;
                }
            }
        }

        public static float FireIntervalMult
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return 1f;
                    case 1: return 0.7f;
                    case 2: return 0.85f;
                    default: return 0.55f;
                }
            }
        }

        public static int BurstBonus
        {
            get
            {
                switch (CurrentTier)
                {
                    case 0: return 0;
                    case 1: return 4;
                    case 2: return 2;
                    default: return 8;
                }
            }
        }

        public static void ResetRun() => RunBonusTier = 0;

        public static void AddRunTier(int n) => RunBonusTier = Mathf.Clamp(RunBonusTier + n, 0, 3);

        public static int MetaUpgradeCost => 120 + MetaTier * 100;

        public static bool TryUpgradeMetaWeapon()
        {
            if (MetaTier >= 3) return false;
            int cost = MetaUpgradeCost;
            if (PlayerProgress.Money < cost) return false;
            PlayerProgress.Money -= cost;
            MetaTier++;
            return true;
        }
    }
}
