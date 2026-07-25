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
                DrawEnd($"FINISH! +{gm.LastReward} money", gm);
            else if (gm.State == GameState.Lost)
                DrawEnd("DEFEATED", gm);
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
                fontSize = 26,
                fontStyle = FontStyle.Bold
            };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(18, 12, 500, 36), $"Money: {PlayerProgress.Money}", style);

            if (gm.State == GameState.Playing)
            {
                var tip = new GUIStyle(GUI.skin.label) { fontSize = 18 };
                tip.normal.textColor = new Color(1f, 1f, 1f, 0.85f);
                GUI.Label(new Rect(18, 48, 600, 28), "Drag left/right to steer", tip);
            }
        }

        void DrawMenu(GameManager gm)
        {
            float w = 520f;
            float h = 420f;
            var box = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.Box(box, "");

            var title = new GUIStyle(GUI.skin.label)
            {
                fontSize = 34,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            title.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 16, box.width, 44), "3D WARS", title);

            var sub = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                alignment = TextAnchor.MiddleCenter
            };
            sub.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 58, box.width, 28), "Upgrade then start the bridge run", sub);

            float y = box.y + 100f;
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
                $"Speed Lv{PlayerProgress.SpeedLevel}",
                PlayerProgress.CostFor(PlayerProgress.SpeedLevel),
                () => PlayerProgress.TryUpgradeSpeed());

            var startStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = 28,
                fontStyle = FontStyle.Bold
            };
            if (GUI.Button(new Rect(box.x + 70, box.y + h - 70, box.width - 140, 50), "START RUN  (Space)", startStyle))
                gm.StartRun();
        }

        float DrawUpgradeButton(float x, float y, float width, string label, int cost, System.Func<bool> buy)
        {
            var style = new GUIStyle(GUI.skin.button) { fontSize = 18 };
            string text = $"{label}   -{cost}g";
            if (GUI.Button(new Rect(x, y, width, 42), text, style))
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
                fontSize = 32,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;
            GUI.Label(new Rect(box.x, box.y + 30, box.width, 80), message + $"\nMoney: {PlayerProgress.Money}", style);

            var btn = new GUIStyle(GUI.skin.button) { fontSize = 22, fontStyle = FontStyle.Bold };
            if (GUI.Button(new Rect(box.x + 80, box.y + 130, box.width - 160, 48), "SHOP / RETRY  (R)", btn))
                gm.RestartLevel();
        }
    }
}
