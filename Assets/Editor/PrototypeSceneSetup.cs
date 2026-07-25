using LastWarRunner;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastWarRunner.EditorTools
{
    public static class PrototypeSceneSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";
        const float RoadLength = 220f;
        const float RoadWidth = 10f;

        [MenuItem("Last War/Create Prototype Scene", priority = 0)]
        public static void CreatePrototypeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            CreateLighting();
            CreateOcean();
            CreateRoad();

            var player = CreatePlayer();
            CreateCamera(player.transform);
            CreateSystems();

            CreateGatePair(35f, -8, 5);
            CreateGatePair(70f, 3, 2, true);
            CreateEnemyBlock(95f, 18);
            CreateGatePair(120f, -4, 8);
            CreateEnemyBlock(150f, 35);
            CreateBoss(180f, 80);
            CreateFinishLine(205f);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);
            EditorSceneManager.OpenScene(ScenePath);

            Selection.activeGameObject = player;
            EditorGUIUtility.PingObject(player);

            Debug.Log("[Last War] Prototype scene ready. Press Play, drag left/right to steer, reach the finish line.");
        }

        static void CreateLighting()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.2f;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.55f, 0.7f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.45f, 0.7f, 0.95f);
            RenderSettings.fogStartDistance = 80f;
            RenderSettings.fogEndDistance = 220f;
        }

        static void CreateOcean()
        {
            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Ocean";
            ocean.transform.position = new Vector3(0f, -1.2f, RoadLength * 0.5f);
            ocean.transform.localScale = new Vector3(40f, 1f, RoadLength / 8f);
            ApplyColor(ocean, new Color(0.15f, 0.45f, 0.85f));
            Object.DestroyImmediate(ocean.GetComponent<Collider>());
        }

        static void CreateRoad()
        {
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.position = new Vector3(0f, -0.05f, RoadLength * 0.5f);
            road.transform.localScale = new Vector3(RoadWidth, 0.1f, RoadLength);
            ApplyColor(road, new Color(0.28f, 0.28f, 0.3f));

            CreateRail(-RoadWidth * 0.5f - 0.25f);
            CreateRail(RoadWidth * 0.5f + 0.25f);

            var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = "CenterLine";
            line.transform.position = new Vector3(0f, 0.01f, RoadLength * 0.5f);
            line.transform.localScale = new Vector3(0.18f, 0.02f, RoadLength);
            ApplyColor(line, Color.white);
            Object.DestroyImmediate(line.GetComponent<Collider>());
        }

        static void CreateRail(float x)
        {
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "Rail";
            rail.transform.position = new Vector3(x, 0.4f, RoadLength * 0.5f);
            rail.transform.localScale = new Vector3(0.35f, 0.9f, RoadLength);
            ApplyColor(rail, new Color(0.85f, 0.15f, 0.15f));
        }

        static GameObject CreatePlayer()
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0f, 2f);
            player.tag = "Player";

            var rb = player.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var col = player.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 1.5f, 2.2f);
            col.center = new Vector3(0f, 0.75f, 0f);

            player.AddComponent<PlayerMover>();
            var crowd = player.AddComponent<CrowdController>();
            var shooter = player.AddComponent<AutoShooter>();
            shooter.Configure(crowd, null);

            var labelGo = new GameObject("CountLabel");
            labelGo.transform.SetParent(player.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 2.2f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.18f;
            text.fontSize = 64;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.text = "5";
            crowd.SetCountLabel(text);
            labelGo.AddComponent<Billboard>();
            return player;
        }

        static void CreateCamera(Transform target)
        {
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.4f, 0.75f, 1f);
            cam.fieldOfView = 50f;
            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<FollowCamera>();
            follow.SetTarget(target);
            follow.SnapToTarget();
        }

        static void CreateSystems()
        {
            var systems = new GameObject("GameSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<GameHud>();
        }

        static void CreateGatePair(float z, int leftValue, int rightValue, bool rightIsMultiply = false)
        {
            float half = RoadWidth * 0.25f;
            CreateGate(new Vector3(-half, 1.2f, z), leftValue < 0 ? GateOp.Add : GateOp.Add, leftValue, leftValue < 0);
            if (rightIsMultiply)
                CreateGate(new Vector3(half, 1.2f, z), GateOp.Multiply, rightValue, false);
            else
                CreateGate(new Vector3(half, 1.2f, z), GateOp.Add, rightValue, false);
        }

        static void CreateGate(Vector3 pos, GateOp op, int value, bool forceRed)
        {
            var gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gate.name = $"Gate_{op}_{value}";
            gate.transform.position = pos;
            gate.transform.localScale = new Vector3(RoadWidth * 0.45f, 2.4f, 0.35f);

            Object.DestroyImmediate(gate.GetComponent<Collider>());
            var box = gate.AddComponent<BoxCollider>();
            box.isTrigger = true;

            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(gate.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0f, -0.6f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.15f;
            text.fontSize = 80;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            labelGo.AddComponent<Billboard>();

            var gateComp = gate.AddComponent<MathGate>();
            gateComp.Configure(op, value, text);

            // Color hint before Configure materials settle
            if (forceRed || (op == GateOp.Add && value < 0))
                ApplyColor(gate, new Color(1f, 0.2f, 0.2f, 0.55f));
            else if (op == GateOp.Multiply)
                ApplyColor(gate, new Color(0.2f, 0.85f, 0.4f, 0.55f));
            else
                ApplyColor(gate, new Color(0.2f, 0.5f, 1f, 0.55f));
        }

        static void CreateEnemyBlock(float z, int hp)
        {
            var enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemy.name = $"Enemy_{hp}";
            enemy.transform.position = new Vector3(0f, 0.9f, z);
            enemy.transform.localScale = new Vector3(1.2f, 0.9f, 1.2f);
            ApplyColor(enemy, new Color(0.95f, 0.2f, 0.25f));

            Object.DestroyImmediate(enemy.GetComponent<Collider>());
            var col = enemy.AddComponent<CapsuleCollider>();
            col.isTrigger = true;

            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(enemy.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.12f;
            text.fontSize = 70;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            labelGo.AddComponent<Billboard>();

            var dmg = enemy.AddComponent<Damageable>();
            dmg.Configure(hp, text, true);
        }

        static void CreateBoss(float z, int hp)
        {
            var boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            boss.name = $"Boss_{hp}";
            boss.transform.position = new Vector3(0f, 1.6f, z);
            boss.transform.localScale = new Vector3(2.2f, 1.6f, 2.2f);
            ApplyColor(boss, new Color(0.9f, 0.35f, 0.1f));

            Object.DestroyImmediate(boss.GetComponent<Collider>());
            var col = boss.AddComponent<CapsuleCollider>();
            col.isTrigger = true;

            var labelGo = new GameObject("HpLabel");
            labelGo.transform.SetParent(boss.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.1f;
            text.fontSize = 80;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            labelGo.AddComponent<Billboard>();

            var dmg = boss.AddComponent<Damageable>();
            dmg.Configure(hp, text, true);
        }

        static void CreateFinishLine(float z)
        {
            var finish = GameObject.CreatePrimitive(PrimitiveType.Cube);
            finish.name = "FinishLine";
            finish.transform.position = new Vector3(0f, 1.5f, z);
            finish.transform.localScale = new Vector3(RoadWidth, 3f, 0.5f);
            ApplyColor(finish, new Color(1f, 0.85f, 0.1f, 0.7f));

            Object.DestroyImmediate(finish.GetComponent<Collider>());
            var box = finish.AddComponent<BoxCollider>();
            box.isTrigger = true;
            finish.AddComponent<FinishLine>();

            var labelGo = new GameObject("Label");
            labelGo.transform.SetParent(finish.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 0.2f, -0.8f);
            var text = labelGo.AddComponent<TextMesh>();
            text.text = "FINISH";
            text.characterSize = 0.18f;
            text.fontSize = 70;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.black;
            labelGo.AddComponent<Billboard>();
        }

        static void ApplyColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
                return;

            var shader = Shader.Find("Standard");
            if (shader == null)
                shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Diffuse");

            var mat = new Material(shader);
            mat.color = color;
            if (color.a < 0.99f)
            {
                mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
            }

            renderer.sharedMaterial = mat;
        }

        static void AddSceneToBuildSettings(string path)
        {
            var scenes = EditorBuildSettings.scenes;
            for (int i = 0; i < scenes.Length; i++)
            {
                if (scenes[i].path == path)
                    return;
            }

            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(scenes)
            {
                new EditorBuildSettingsScene(path, true)
            };
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
