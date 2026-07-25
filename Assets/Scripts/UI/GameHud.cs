using UnityEngine;

namespace LastWarRunner
{
    public class GameHud : MonoBehaviour
    {
        void OnGUI()
        {
            var gm = GameManager.Instance;
            if (gm == null)
                return;

            DrawTopBar(gm);

            if (gm.State == GameState.Menu)
                DrawMenu(gm);
            else if (gm.State == GameState.Won)
                DrawEnd($"STAGE CLEAR! +{gm.LastReward}g", gm);
            else if (gm.State == GameState.Lost)
                DrawEnd("OVERRUN", gm);
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null)
                return;

            if (gm.State == GameState.Menu && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                gm.StartRun();

            if ((gm.State == GameState.Won || gm.State == GameState.Lost) && Input.GetKeyDown(KeyCode.R))
                gm.RestartLevel();
        }

        void DrawTopBar(GameManager gm)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 24,
                fontStyle = FontStyle.Bold
            };
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(18, 12, 700, 34), $"Money: {PlayerProgress.Money}", style);

            if (gm.State == GameState.Playing)
            {
                var wave = Object.FindFirstObjectByType<WaveDirector>();
                int left = wave != null ? wave.EnemiesLeft : 0;
                GUI.Label(new Rect(18, 44, 700, 30),
                    $"Stage {gm.CurrentStage}  |  Wave {gm.CurrentWave}  |  Enemies {left}", style);

                var tip = new GUIStyle(GUI.skin.label) { fontSize = 16 };
                tip.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
                GUI.Label(new Rect(18, 74, 700, 24), "Stay put — drag left/right. Enemies walk to you.", tip);
            }
        }

        void DrawMenu(GameManager gm)
        {
            float w = 540f;
            float h = 440f;
            var box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(box, "");

            var title = new GUIStyle(GUI.skin.label)
            {
                fontSize = 34,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            title.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 14, box.width, 42), "3D WARS", title);

            var sub = new GUIStyle(GUI.skin.label)
            {
                fontSize = 17,
                alignment = TextAnchor.MiddleCenter
            };
            sub.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 54, box.width, 28),
                $"Hold the bridge — Stage {gm.CurrentStage}", sub);

            float y = box.y + 95f;
            y = DrawUpgradeButton(box.x + 40, y, box.width - 80,
                $"Soldiers Lv{PlayerProgress.StartUnitsLevel}  (start {PlayerProgress.StartUnitCount})",
                PlayerProgress.CostFor(PlayerProgress.StartUnitsLevel),
                () => PlayerProgress.TryUpgradeStartUnits());

            y = DrawUpgradeButton(box.x + 40, y, box.width - 80,
                $"Damage Lv{PlayerProgress.DamageLevel}  (dmg {PlayerProgress.BulletDamage})",
                PlayerProgress.CostFor(PlayerProgress.DamageLevel),
                () => PlayerProgress.TryUpgradeDamage());

            y = DrawUpgradeButton(box.x + 40, y, box.width - 80,
                $"Fire Rate Lv{PlayerProgress.FireRateLevel}",
                PlayerProgress.CostFor(PlayerProgress.FireRateLevel),
                () => PlayerProgress.TryUpgradeFireRate());

            y = DrawUpgradeButton(box.x + 40, y, box.width - 80,
                $"Control Lv{PlayerProgress.SpeedLevel}",
                PlayerProgress.CostFor(PlayerProgress.SpeedLevel),
                () => PlayerProgress.TryUpgradeSpeed());

            var startStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 26,
                fontStyle = FontStyle.Bold
            };
            if (GUI.Button(new Rect(box.x + 70, box.y + h - 70, box.width - 140, 50), "START STAGE  (Space)", startStyle))
                gm.StartRun();
        }

        float DrawUpgradeButton(float x, float y, float width, string label, int cost, System.Func<bool> buy)
        {
            var style = new GUIStyle(GUI.skin.button) { fontSize = 17 };
            if (GUI.Button(new Rect(x, y, width, 42), $"{label}   -{cost}g", style))
            {
                if (buy())
                    GameManager.Instance?.NotifyMoneyChanged();
            }

            return y + 50f;
        }

        void DrawEnd(string message, GameManager gm)
        {
            float w = 520f;
            float h = 220f;
            var box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(box, "");

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 28, box.width, 80),
                message + $"\nMoney: {PlayerProgress.Money}", style);

            var btn = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
            if (GUI.Button(new Rect(box.x + 80, box.y + 130, box.width - 160, 48), "SHOP / NEXT  (R)", btn))
                gm.RestartLevel();
        }
    }
}
