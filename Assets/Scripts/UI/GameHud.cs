using UnityEngine;

namespace LastWarRunner
{
    public class GameHud : MonoBehaviour
    {
        GUIStyle _title;
        GUIStyle _body;
        GUIStyle _btn;
        GUIStyle _bar;
        bool _ready;

        void EnsureStyles()
        {
            if (_ready) return;
            _ready = true;

            _title = new GUIStyle(GUI.skin.label)
            {
                fontSize = 36,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            _title.normal.textColor = Color.white;

            _body = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            _body.normal.textColor = new Color(0.95f, 0.97f, 1f);

            _btn = new GUIStyle(GUI.skin.button)
            {
                fontSize = 20,
                fontStyle = FontStyle.Bold
            };

            _bar = new GUIStyle(GUI.skin.label)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };
            _bar.normal.textColor = Color.white;
        }

        void OnGUI()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            EnsureStyles();

            // Top bar background
            DrawRect(new Rect(0, 0, Screen.width, gm.State == GameState.Playing ? 96 : 56),
                new Color(0.05f, 0.08f, 0.14f, 0.55f));

            GUI.Label(new Rect(20, 12, 400, 32), $"$ {PlayerProgress.Money}", _bar);

            if (gm.State == GameState.Playing)
            {
                var wave = Object.FindAnyObjectByType<WaveDirector>();
                GUI.Label(new Rect(20, 44, 820, 28),
                    $"STAGE {gm.CurrentStage}  WAVE {gm.CurrentWave}/5  ENEMIES {wave?.EnemiesLeft ?? 0}  |  {WeaponLoadout.TierName}", _bar);
                GUI.Label(new Rect(20, 72, 820, 22),
                    "Shoot + / x gates  •  Break crates for upgrades  •  Collect loot", _body);
            }

            if (gm.State == GameState.Menu) DrawMenu(gm);
            else if (gm.State == GameState.Won) DrawEnd($"STAGE CLEAR\n+{gm.LastReward} gold", gm, true);
            else if (gm.State == GameState.Lost) DrawEnd("DEFEATED", gm, false);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            if (gm.State == GameState.Menu && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                gm.StartRun();
            if ((gm.State == GameState.Won || gm.State == GameState.Lost) && Input.GetKeyDown(KeyCode.R))
                gm.RestartLevel();
        }

        void DrawMenu(GameManager gm)
        {
            var box = Center(540, 520);
            DrawRect(box, new Color(0.08f, 0.12f, 0.2f, 0.92f));
            DrawRect(new Rect(box.x, box.y, box.width, 6), VisualStyle.PlayerBlue);

            GUI.Label(new Rect(box.x, box.y + 14, box.width, 40), "3D WARS", _title);
            GUI.Label(new Rect(box.x, box.y + 52, box.width, 22),
                $"Last War style  •  Stage {gm.CurrentStage}  •  {WeaponLoadout.TierName}", _body);

            float y = box.y + 85;
            y = Upgrade(box.x + 36, y, box.width - 72,
                $"Weapon  {WeaponLoadout.TierName}",
                WeaponLoadout.MetaTier >= 3 ? "MAX tier" : "Rifle → Gatling → Rocket → Beam",
                WeaponLoadout.MetaUpgradeCost,
                () =>
                {
                    bool ok = WeaponLoadout.TryUpgradeMetaWeapon();
                    if (ok) Object.FindAnyObjectByType<CrowdController>()?.RefreshModels();
                    return ok;
                });

            y = Upgrade(box.x + 36, y, box.width - 72,
                $"Troops  Lv{PlayerProgress.StartUnitsLevel}",
                $"Start with {PlayerProgress.StartUnitCount} soldiers",
                PlayerProgress.CostFor(PlayerProgress.StartUnitsLevel),
                PlayerProgress.TryUpgradeStartUnits);

            y = Upgrade(box.x + 36, y, box.width - 72,
                $"Damage  Lv{PlayerProgress.DamageLevel}",
                $"Base dmg {PlayerProgress.BulletDamage} x weapon",
                PlayerProgress.CostFor(PlayerProgress.DamageLevel),
                PlayerProgress.TryUpgradeDamage);

            y = Upgrade(box.x + 36, y, box.width - 72,
                $"Fire Rate  Lv{PlayerProgress.FireRateLevel}",
                "Faster auto-fire",
                PlayerProgress.CostFor(PlayerProgress.FireRateLevel),
                PlayerProgress.TryUpgradeFireRate);

            y = Upgrade(box.x + 36, y, box.width - 72,
                $"Control  Lv{PlayerProgress.SpeedLevel}",
                "Smoother dodge",
                PlayerProgress.CostFor(PlayerProgress.SpeedLevel),
                PlayerProgress.TryUpgradeSpeed);

            if (GUI.Button(new Rect(box.x + 80, box.y + box.height - 68, box.width - 160, 50), "START BATTLE  (Space)", _btn))
                gm.StartRun();
        }

        float Upgrade(float x, float y, float w, string title, string sub, int cost, System.Func<bool> buy)
        {
            DrawRect(new Rect(x, y, w, 52), new Color(1f, 1f, 1f, 0.06f));
            var left = new GUIStyle(_body) { alignment = TextAnchor.MiddleLeft, fontSize = 17, fontStyle = FontStyle.Bold };
            left.normal.textColor = Color.white;
            var small = new GUIStyle(_body) { alignment = TextAnchor.MiddleLeft, fontSize = 14 };
            small.normal.textColor = new Color(0.8f, 0.85f, 0.95f);

            GUI.Label(new Rect(x + 12, y + 4, w - 120, 24), title, left);
            GUI.Label(new Rect(x + 12, y + 26, w - 120, 20), sub, small);

            if (GUI.Button(new Rect(x + w - 108, y + 10, 96, 32), $"-{cost}g", _btn))
            {
                if (buy())
                    GameManager.Instance?.NotifyMoneyChanged();
            }

            return y + 60;
        }

        void DrawEnd(string msg, GameManager gm, bool win)
        {
            var box = Center(480, 210);
            DrawRect(box, new Color(0.08f, 0.12f, 0.2f, 0.94f));
            DrawRect(new Rect(box.x, box.y, box.width, 6), win ? VisualStyle.Gold : VisualStyle.EnemyRed);
            GUI.Label(new Rect(box.x, box.y + 28, box.width, 80), msg + $"\n$ {PlayerProgress.Money}", _title);
            if (GUI.Button(new Rect(box.x + 90, box.y + 130, box.width - 180, 48), "CONTINUE  (R)", _btn))
                gm.RestartLevel();
        }

        static Rect Center(float w, float h) =>
            new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);

        static void DrawRect(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }
    }
}
