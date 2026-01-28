#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace Louis.Core.Inventory.Editor
{
    [CustomEditor(typeof(InventoryItemDefinition))]
    public class InventoryItemDefinitionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            InventoryItemDefinition item = (InventoryItemDefinition)target;

            // Afficher l'ID (lecture seule)
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("ID", item.id);
            if (GUILayout.Button("Regenerate", GUILayout.Width(100)))
            {
                if (EditorUtility.DisplayDialog("Regenerate ID",
                    "Are you sure you want to regenerate the ID? This will break existing references.",
                    "Yes", "Cancel"))
                {
                    item.RegenerateId();
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(5);

            // Afficher les autres propriétés
            DrawPropertiesExcluding(serializedObject, "_id");

            serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif
