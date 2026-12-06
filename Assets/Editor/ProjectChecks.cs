using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CoreEscape
{
    public static class ProjectChecks
    {
        private static readonly string[] Scenes = { "MainMenu", "Gameplay", "Results", "Multiplayer_01", "VR_01" };
        private static readonly string[] Prefabs = { "Player", "Crystal", "Enemy", "Door", "Wall", "CollectEffect", "NetworkPlayer", "XRCrystal", "XRTestCube" };

        [MenuItem("Tools/CORE ESCAPE/Validate Scene Assets")]
        public static void ValidateAssets()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;
            string original = SceneManager.GetActiveScene().path;
            foreach (string name in Scenes)
            {
                var scene = EditorSceneManager.OpenScene($"Assets/Scenes/{name}.unity");
                foreach (GameObject root in scene.GetRootGameObjects())
                    CheckHierarchy(root);
            }
            foreach (string name in Prefabs)
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/{name}.prefab");
                if (root == null)
                    throw new InvalidOperationException("Отсутствует префаб " + name);
                CheckHierarchy(root);
            }
            if (!string.IsNullOrEmpty(original))
                EditorSceneManager.OpenScene(original);
            Debug.Log("CORE ESCAPE CHECK: 5 scenes and 9 prefabs contain no missing scripts or broken references.");
        }

        public static void Play()
        {
            ValidateAssets();
            EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        private static void CheckHierarchy(GameObject root)
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
            {
                if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(item.gameObject) != 0)
                    throw new InvalidOperationException("Missing Script: " + item.name);

                foreach (Component component in item.GetComponents<Component>())
                {
                    if (component == null || component is Transform)
                        continue;
                    SerializedProperty property = new SerializedObject(component).GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ObjectReference &&
                            property.objectReferenceValue == null && property.objectReferenceEntityIdValue != default)
                            throw new InvalidOperationException($"Разорванная ссылка: {item.name}/{component.GetType().Name}/{property.propertyPath}");
                    }
                }
            }
        }
    }
}
