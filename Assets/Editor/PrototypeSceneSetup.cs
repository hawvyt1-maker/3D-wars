using LastWarRunner;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LastWarRunner.EditorTools
{
    public static class PrototypeSceneSetup
    {
        const string ScenePath = "Assets/Scenes/Game.unity";

        [MenuItem("Last War/Create Prototype Scene", priority = 0)]
        public static void CreatePrototypeScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            LevelBuilder.BuildFullLevel();
            System.IO.Directory.CreateDirectory("Assets/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);
            AddSceneToBuildSettings(ScenePath);

            if (!Application.isBatchMode)
            {
                EditorSceneManager.OpenScene(ScenePath);
                var player = GameObject.Find("Player");
                if (player != null)
                {
                    Selection.activeGameObject = player;
                    EditorGUIUtility.PingObject(player);
                }
            }

            Debug.Log("[Last War] Scene ready at Assets/Scenes/Game.unity — Press Play.");
        }

        // Unity batchmode: -executeMethod LastWarRunner.EditorTools.PrototypeSceneSetup.CreatePrototypeSceneBatch
        public static void CreatePrototypeSceneBatch()
        {
            CreatePrototypeScene();
            EditorApplication.Exit(0);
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
