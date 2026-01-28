#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Louis.Core.Input;
using System.Reflection;

namespace Louis.Core.Input.Editor
{
    public class InputContextDebugWindow : EditorWindow
    {
        private Vector2 scrollPos;
        
        [MenuItem("Tools/Input/Context Debug Window")]
        public static void ShowWindow()
        {
            GetWindow<InputContextDebugWindow>("Input Context Debug");
        }

        private void OnGUI()
        {
            if (!Application.isPlaying)
            {
                EditorGUILayout.HelpBox("Only available in Play Mode", MessageType.Info);
                return;
            }

            EditorGUILayout.LabelField("Input Context Debug", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            // Bouton pour dump les infos
            if (GUILayout.Button("Refresh Debug Info", GUILayout.Height(30)))
            {
                Repaint();
            }

            EditorGUILayout.Space();
            
            scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

            // Trouver tous les MonoBehaviour dans la scène
            var allMonoBehaviours = FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            
            foreach (var mb in allMonoBehaviours)
            {
                var type = mb.GetType();
                var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                
                bool hasInputDef = false;
                foreach (var field in fields)
                {
                    if (typeof(InputDefinition).IsAssignableFrom(field.FieldType))
                    {
                        if (!hasInputDef)
                        {
                            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
                            EditorGUILayout.LabelField($"GameObject: {mb.gameObject.name}", EditorStyles.boldLabel);
                            EditorGUILayout.LabelField($"Script: {type.Name}", EditorStyles.miniLabel);
                            hasInputDef = true;
                        }
                        
                        var inputDef = field.GetValue(mb) as InputDefinition;
                        if (inputDef != null)
                        {
                            EditorGUILayout.Space(5);
                            DrawInputDefinitionInfo(inputDef, field.Name);
                        }
                    }
                }
                
                if (hasInputDef)
                {
                    EditorGUILayout.EndVertical();
                    EditorGUILayout.Space(10);
                }
            }

            EditorGUILayout.EndScrollView();
        }

        private void DrawInputDefinitionInfo(InputDefinition input, string fieldName)
        {
            EditorGUILayout.BeginHorizontal();
            
            // Nom du champ
            EditorGUILayout.LabelField($"• {fieldName}", GUILayout.Width(150));
            
            // Nom de l'input
            EditorGUILayout.LabelField($"'{input.InputName}'", GUILayout.Width(120));
            
            // Type
            EditorGUILayout.LabelField(input.GetType().Name.Replace("InputDefinition", ""), GUILayout.Width(80));
            
            // Priorité
            Color priorityColor = input.Priority switch
            {
                InputPriority.Low => Color.gray,
                InputPriority.Normal => Color.white,
                InputPriority.High => Color.yellow,
                InputPriority.System => Color.red,
                _ => Color.white
            };
            
            var oldColor = GUI.color;
            GUI.color = priorityColor;
            EditorGUILayout.LabelField($"Priority: {input.Priority}", GUILayout.Width(100));
            GUI.color = oldColor;
            
            // Masque
            string maskBinary = System.Convert.ToString(input.ContextMask, 2).PadLeft(8, '0');
            EditorGUILayout.LabelField($"Mask: 0b{maskBinary} ({input.ContextMask})", GUILayout.Width(200));
            
            // Afficher quels contextes sont cochés
            string contexts = GetContextNamesFromMask(input.ContextMask);
            EditorGUILayout.LabelField(contexts, EditorStyles.miniLabel);
            
            EditorGUILayout.EndHorizontal();
        }

        private string GetContextNamesFromMask(int mask)
        {
            if (mask == -1)
                return "Everything";
            if (mask == 0)
                return "Nothing";

            var contextNames = new System.Collections.Generic.List<string>();
            string[] names = { "Default", "Locomotion", "Interaction", "UI", "Grab", "Tool", "Other" };
            
            for (int i = 0; i < names.Length; i++)
            {
                if ((mask & (1 << i)) != 0)
                {
                    contextNames.Add(names[i]);
                }
            }
            
            return string.Join(", ", contextNames);
        }

        private void OnInspectorUpdate()
        {
            if (Application.isPlaying)
            {
                Repaint();
            }
        }
    }
}
#endif
