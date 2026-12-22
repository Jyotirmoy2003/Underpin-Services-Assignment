using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using SlotGame.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SlotGame.Tests
{
    /// <summary>
    /// Finds Inspector references that were left empty. A WebGL build does not report a missing
    /// reference, it just misbehaves, so it has to be caught before building.
    /// </summary>
    public sealed class SceneWiringTests
    {
        private const string ScenePath = "Assets/Scenes/SlotMachine.unity";
        private const string PrefabFolder = "Assets/Prefabs";

        [Test]
        public void Scene_HasNoEmptyReferences()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            AssertFullyWired(scene.GetRootGameObjects());
        }

        [Test]
        public void Prefabs_HaveNoEmptyReferences()
        {
            IEnumerable<GameObject> prefabs = AssetDatabase.FindAssets("t:Prefab", new[] { PrefabFolder })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<GameObject>);

            AssertFullyWired(prefabs);
        }

        private static void AssertFullyWired(IEnumerable<GameObject> roots)
        {
            List<MonoBehaviour> scripts = roots
                .SelectMany(root => root.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(script => script.GetType().Assembly == typeof(GameController).Assembly)
                .ToList();

            Assert.IsNotEmpty(scripts);
            CollectionAssert.IsEmpty(scripts.SelectMany(FindEmptyReferences));
        }

        private static IEnumerable<string> FindEmptyReferences(MonoBehaviour script)
        {
            SerializedProperty property = new SerializedObject(script).GetIterator();
            while (property.NextVisible(true))
            {
                if (property.propertyType == SerializedPropertyType.ObjectReference
                    && property.objectReferenceValue == null)
                {
                    yield return $"{script.name}.{script.GetType().Name}.{property.propertyPath}";
                }
            }
        }
    }
}
