using UnityEngine;

namespace LastWarRunner
{
    public static class LevelBuilder
    {
        public const float RoadLength = 55f;
        public const float RoadWidth = 10f;

        public static void BuildIfNeeded()
        {
            if (Object.FindFirstObjectByType<GameManager>() != null)
                return;

            BuildFullLevel();
        }

        public static void BuildFullLevel()
        {
            ClearDefaultSceneJunk();
            CreateLighting();
            CreateArena();
            var player = CreatePlayer();
            CreateCamera(player.transform);
            CreateSystems(player.transform);
        }

        static void ClearDefaultSceneJunk()
        {
            foreach (var c in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (c.GetComponent<FollowCamera>() == null)
                    Object.DestroyImmediate(c.gameObject);
            }

            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                Object.DestroyImmediate(l.gameObject);
        }

        static void CreateLighting()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.25f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.62f, 0.85f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.55f, 0.78f, 1f);
            RenderSettings.fogStartDistance = 35f;
            RenderSettings.fogEndDistance = 70f;
        }

        static void CreateArena()
        {
            // Ocean
            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Ocean";
            ocean.transform.position = new Vector3(0f, -1.2f, 28f);
            ocean.transform.localScale = new Vector3(12f, 1f, 8f);
            ApplyColor(ocean, new Color(0.25f, 0.65f, 1f));
            StripCollider(ocean);

            // Road deck in front of player
            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.position = new Vector3(0f, -0.05f, 24f);
            road.transform.localScale = new Vector3(RoadWidth, 0.1f, RoadLength);
            ApplyColor(road, new Color(0.45f, 0.48f, 0.58f));

            CreateRail(-RoadWidth * 0.5f - 0.25f);
            CreateRail(RoadWidth * 0.5f + 0.25f);

            var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.name = "CenterLine";
            line.transform.position = new Vector3(0f, 0.01f, 24f);
            line.transform.localScale = new Vector3(0.16f, 0.02f, RoadLength);
            ApplyColor(line, Color.white);
            StripCollider(line);

            // Player platform marker
            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "PlayerPad";
            pad.transform.position = new Vector3(0f, 0.02f, 2f);
            pad.transform.localScale = new Vector3(3.2f, 0.02f, 3.2f);
            ApplyColor(pad, new Color(0.2f, 0.4f, 0.85f, 0.35f));
            StripCollider(pad);

            // Distant red pillars for Last-War bridge vibe
            for (int i = 0; i < 4; i++)
            {
                float z = 12f + i * 12f;
                CreatePillar(-6.2f, z);
                CreatePillar(6.2f, z);
            }
        }

        static void CreatePillar(float x, float z)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = "Pillar";
            pillar.transform.position = new Vector3(x, 3f, z);
            pillar.transform.localScale = new Vector3(0.8f, 6f, 0.8f);
            ApplyColor(pillar, new Color(0.85f, 0.15f, 0.15f));
        }

        static void CreateRail(float x)
        {
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "Rail";
            rail.transform.position = new Vector3(x, 0.4f, 24f);
            rail.transform.localScale = new Vector3(0.35f, 0.9f, RoadLength);
            ApplyColor(rail, new Color(0.85f, 0.15f, 0.15f));
        }

        static GameObject CreatePlayer()
        {
            var player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0f, 2f);

            var rb = player.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            var col = player.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.4f, 1.6f, 2.2f);
            col.center = new Vector3(0f, 0.8f, 0f);

            var mover = player.AddComponent<PlayerMover>();
            mover.ApplyUpgrades();

            var crowd = player.AddComponent<CrowdController>();
            crowd.ApplyUpgrades();

            var shooter = player.AddComponent<AutoShooter>();
            shooter.Configure(crowd, null);

            var labelGo = new GameObject("CountLabel");
            labelGo.transform.SetParent(player.transform, false);
            labelGo.transform.localPosition = new Vector3(0f, 2.4f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.16f;
            text.fontSize = 64;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.text = PlayerProgress.StartUnitCount.ToString();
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
            cam.backgroundColor = new Color(0.35f, 0.7f, 1f);
            cam.fieldOfView = 48f;
            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<FollowCamera>();
            // Higher angle looking down the approaching lane
            follow.SetTarget(target);
            follow.SnapToTarget();
        }

        static void CreateSystems(Transform player)
        {
            var systems = new GameObject("GameSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<GameHud>();
            var waves = systems.AddComponent<WaveDirector>();
            waves.Configure(player);
        }

        static void StripCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col != null)
                Object.DestroyImmediate(col);
        }

        public static void ApplyColor(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null)
                return;

            var shader = Shader.Find("LastWar/CartoonToon")
                         ?? Shader.Find("Standard")
                         ?? Shader.Find("Diffuse");

            var mat = new Material(shader);
            if (mat.HasProperty("_Color"))
                mat.color = color;
            if (mat.HasProperty("_ShadowColor"))
                mat.SetColor("_ShadowColor", Color.Lerp(color, new Color(0.5f, 0.55f, 0.8f), 0.4f));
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
    }
}
