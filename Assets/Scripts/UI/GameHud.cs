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

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = 28,
                fontStyle = FontStyle.Bold
            };
            style.normal.textColor = Color.white;

            GUI.Label(new Rect(20, 16, 400, 40), $"Money: {gm.Money}", style);

            if (gm.State == GameState.Won)
            {
                DrawCenter($"FINISH! +{gm.FinishReward} money\nPress R to restart");
            }
            else if (gm.State == GameState.Lost)
            {
                DrawCenter("DEFEATED\nPress R to restart");
            }
        }

        void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null)
                return;

            if ((gm.State == GameState.Won || gm.State == GameState.Lost) && Input.GetKeyDown(KeyCode.R))
                gm.RestartLevel();
        }

        void DrawCenter(string text)
        {
            var style = new GUIStyle(GUI.skin.box)
            {
                fontSize = 36,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter
            };
            style.normal.textColor = Color.white;

            float w = 520f;
            float h = 160f;
            GUI.Box(new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h), text, style);
        }
    }
}
