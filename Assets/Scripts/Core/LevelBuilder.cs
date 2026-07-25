using UnityEngine;

namespace LastWarRunner
{
    public static class LevelBuilder
    {
        public const float RoadLength = 55f;
        public const float RoadWidth = 10f;

        public static void BuildIfNeeded()
        {
            if (Object.FindAnyObjectByType<GameManager>() != null)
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
            foreach (var c in Object.FindObjectsByType<Camera>())
            {
                if (c.GetComponent<FollowCamera>() == null)
                    Object.DestroyImmediate(c.gameObject);
            }

            foreach (var l in Object.FindObjectsByType<Light>())
                Object.DestroyImmediate(l.gameObject);
        }

        static void CreateLighting()
        {
            var lightGo = new GameObject("Directional Light");
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.97f, 0.92f);
            light.intensity = 1.35f;
            light.shadows = LightShadows.Soft;
            lightGo.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.7f, 1f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.6f, 0.7f);
            RenderSettings.ambientGroundColor = new Color(0.25f, 0.3f, 0.35f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.55f, 0.78f, 1f);
            RenderSettings.fogStartDistance = 28f;
            RenderSettings.fogEndDistance = 65f;
        }

        static void CreateArena()
        {
            var ocean = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ocean.name = "Ocean";
            ocean.transform.position = new Vector3(0f, -1.15f, 28f);
            ocean.transform.localScale = new Vector3(14f, 1f, 9f);
            VisualStyle.Paint(ocean, VisualStyle.Water, 0.9f);
            Strip(ocean);

            var road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.position = new Vector3(0f, -0.05f, 24f);
            road.transform.localScale = new Vector3(RoadWidth, 0.12f, RoadLength);
            VisualStyle.Paint(road, VisualStyle.Road, 0.25f);

            // Lane markings
            for (int i = 0; i < 10; i++)
            {
                var dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dash.name = "Dash";
                dash.transform.position = new Vector3(0f, 0.02f, 4f + i * 5f);
                dash.transform.localScale = new Vector3(0.22f, 0.02f, 2.2f);
                VisualStyle.Paint(dash, Color.white, 0.2f);
                Strip(dash);
            }

            CreateRail(-RoadWidth * 0.5f - 0.22f);
            CreateRail(RoadWidth * 0.5f + 0.22f);

            for (int i = 0; i < 4; i++)
            {
                float z = 10f + i * 11f;
                CreatePillar(-5.9f, z);
                CreatePillar(5.9f, z);
            }

            // Glowing white circle under squad (Last War ad)
            var pad = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pad.name = "PlayerPad";
            pad.transform.position = new Vector3(0f, 0.03f, 2f);
            pad.transform.localScale = new Vector3(3.6f, 0.02f, 3.6f);
            VisualStyle.Paint(pad, new Color(0.85f, 0.95f, 1f), 0.95f, true);
            Strip(pad);

            var padRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            padRing.name = "PlayerPadRing";
            padRing.transform.position = new Vector3(0f, 0.04f, 2f);
            padRing.transform.localScale = new Vector3(3.9f, 0.015f, 3.9f);
            VisualStyle.Paint(padRing, new Color(0.35f, 0.75f, 1f), 0.9f, true);
            Strip(padRing);

            // Horizon block (soft backdrop)
            var sky = GameObject.CreatePrimitive(PrimitiveType.Quad);
            sky.name = "SkyCard";
            sky.transform.position = new Vector3(0f, 8f, 58f);
            sky.transform.localScale = new Vector3(40f, 18f, 1f);
            VisualStyle.Paint(sky, new Color(0.45f, 0.75f, 1f), 0.1f);
            Strip(sky);
        }

        static void CreatePillar(float x, float z)
        {
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pillar.name = "Pillar";
            pillar.transform.position = new Vector3(x, 2.8f, z);
            pillar.transform.localScale = new Vector3(0.7f, 5.6f, 0.7f);
            VisualStyle.Paint(pillar, VisualStyle.EnemyRed, 0.45f);

            var top = GameObject.CreatePrimitive(PrimitiveType.Cube);
            top.name = "PillarTop";
            top.transform.position = new Vector3(x, 5.7f, z);
            top.transform.localScale = new Vector3(1.1f, 0.35f, 1.1f);
            VisualStyle.Paint(top, new Color(0.75f, 0.12f, 0.15f), 0.5f);
        }

        static void CreateRail(float x)
        {
            var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rail.name = "Rail";
            rail.transform.position = new Vector3(x, 0.35f, 24f);
            rail.transform.localScale = new Vector3(0.28f, 0.7f, RoadLength);
            VisualStyle.Paint(rail, VisualStyle.EnemyRed, 0.4f);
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
            labelGo.transform.localPosition = new Vector3(0f, 2.55f, 0f);
            var text = labelGo.AddComponent<TextMesh>();
            text.characterSize = 0.15f;
            text.fontSize = 70;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = Color.white;
            text.fontStyle = FontStyle.Bold;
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
            cam.backgroundColor = new Color(0.42f, 0.72f, 1f);
            cam.fieldOfView = 46f;
            cam.farClipPlane = 120f;
            camGo.AddComponent<AudioListener>();

            var follow = camGo.AddComponent<FollowCamera>();
            follow.SetTarget(target);
            follow.SnapToTarget();
        }

        static void CreateSystems(Transform player)
        {
            var systems = new GameObject("GameSystems");
            systems.AddComponent<GameManager>();
            systems.AddComponent<GameHud>();
            systems.AddComponent<GameJuice>();
            var waves = systems.AddComponent<WaveDirector>();
            waves.Configure(player);
        }

        static void Strip(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col != null)
                Object.DestroyImmediate(col);
        }

        public static void ApplyColor(GameObject go, Color color)
        {
            VisualStyle.Paint(go, color);
        }
    }
}
