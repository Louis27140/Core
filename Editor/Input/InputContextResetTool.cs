#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Reflection;
using Louis.Core.Input;

namespace Louis.Core.Input.Editor
{
    public class InputContextResetTool : EditorWindow
    {
        [MenuItem("Tools/Input/Reset All Context Masks to Everything")]
        public static void ResetAllContextMasks()
        {
            int fixedCount = 0;
            
            // Trouver tous les MonoBehaviour dans la scène
            var allMonoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            
            foreach (var mb in allMonoBehaviours)
            {
                bool changed = false;
                var type = mb.GetType();
                
                // Parcourir tous les champs (y compris privés/sérialisés)
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                
                foreach (var field in fields)
                {
                    // Vérifier si c'est un InputDefinition ou dérivé
                    if (typeof(InputDefinition).IsAssignableFrom(field.FieldType))
                    {
                        var inputDef = field.GetValue(mb) as InputDefinition;
                        if (inputDef != null && inputDef.ContextMask != -1)
                        {
                            // Utiliser la réflexion pour changer le contextMask
                            var contextMaskField = typeof(InputDefinition).GetField("contextMask", 
                                BindingFlags.Instance | BindingFlags.NonPublic);
                            
                            if (contextMaskField != null)
                            {
                                contextMaskField.SetValue(inputDef, -1);
                                changed = true;
                                fixedCount++;
                                Debug.Log($"Reset context mask for '{inputDef.InputName}' on {mb.gameObject.name}");
                            }
                        }
                    }
                }
                
                if (changed)
                {
                    EditorUtility.SetDirty(mb);
                }
            }
            
            if (fixedCount > 0)
            {
                Debug.Log($"<color=green>✓ Reset {fixedCount} context masks to Everything (-1)</color>");
                EditorUtility.DisplayDialog("Success", 
                    $"Reset {fixedCount} InputDefinitions to 'Everything' context.\n\nDon't forget to save your scene!", 
                    "OK");
            }
            else
            {
                Debug.Log("No InputDefinitions found to reset.");
                EditorUtility.DisplayDialog("Info", 
                    "No InputDefinitions found in the current scene.", 
                    "OK");
            }
        }
        
        [MenuItem("Tools/Input/Debug - List All InputDefinitions")]
        public static void ListAllInputDefinitions()
        {
            Debug.Log("=== InputDefinitions in Scene ===");
            
            var allMonoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            int count = 0;
            
            foreach (var mb in allMonoBehaviours)
            {
                var type = mb.GetType();
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                
                foreach (var field in fields)
                {
                    if (typeof(InputDefinition).IsAssignableFrom(field.FieldType))
                    {
                        var inputDef = field.GetValue(mb) as InputDefinition;
                        if (inputDef != null)
                        {
                            count++;
                            string maskBinary = System.Convert.ToString(inputDef.ContextMask, 2).PadLeft(8, '0');
                            Debug.Log($"  • {mb.gameObject.name}.{type.Name}.{field.Name}: " +
                                     $"'{inputDef.InputName}' - Mask: {inputDef.ContextMask} (0b{maskBinary})");
                        }
                    }
                }
            }
            
            Debug.Log($"=== Total: {count} InputDefinitions ===");
        }
    }
}
#endif
