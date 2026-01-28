using UnityEditor;
using UnityEngine;
using Louis.Core.Input;

namespace Louis.Core.Input.Editor
{
    /// <summary>
    /// PropertyDrawer pour afficher un masque de contextes (multi-sélection)
    /// Similaire au LayerMask de Unity
    /// </summary>
    [CustomPropertyDrawer(typeof(InputContextMaskAttribute))]
    public class InputContextMaskDrawer : PropertyDrawer
    {
        // Cache des settings pour éviter les recherches répétées
        private static InputContextSettings cachedSettings;
        private static double lastSettingsCheck;
        
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Integer)
            {
                EditorGUI.LabelField(position, label.text, "Use InputContextMask with int fields only");
                return;
            }

            EditorGUI.BeginProperty(position, label, property);

            // Récupérer les settings (avec cache pour performance)
            InputContextSettings settings = GetContextSettings();

            if (settings == null || settings.ContextNames == null || settings.ContextNames.Length == 0)
            {
                // Afficher un fallback avec valeur numérique
                var rect = EditorGUI.PrefixLabel(position, label);
                EditorGUI.LabelField(rect, $"Mask: {property.intValue} (No InputContextSettings found)");
                EditorGUI.EndProperty();
                return;
            }

            // Convertir le masque en tableau de noms
            string[] contextNames = settings.ContextNames;
            
            // Afficher un label avec instructions
            var labelRect = EditorGUI.PrefixLabel(position, new GUIContent(label.text, 
                "Input is ACTIVE in checked contexts. Uncheck to DISABLE in specific contexts.\n" +
                "Default: Everything (all contexts enabled)"));
            
            // Créer le MaskField
            int currentMask = property.intValue;
            int newMask = EditorGUI.MaskField(labelRect, currentMask, contextNames);

            if (newMask != currentMask)
            {
                property.intValue = newMask;
            }
            
            // Debug tooltip
            if (Event.current.type == EventType.Repaint && position.Contains(Event.current.mousePosition))
            {
                string binaryMask = System.Convert.ToString(currentMask, 2).PadLeft(8, '0');
                EditorGUI.LabelField(new Rect(position.x, position.yMax, position.width, 16), 
                    $"Mask: 0b{binaryMask} ({currentMask})", EditorStyles.miniLabel);
            }

            EditorGUI.EndProperty();
        }
        
        private static InputContextSettings GetContextSettings()
        {
            // Refresh cache toutes les 2 secondes
            if (EditorApplication.timeSinceStartup - lastSettingsCheck > 2.0)
            {
                cachedSettings = null;
                lastSettingsCheck = EditorApplication.timeSinceStartup;
            }
            
            if (cachedSettings != null)
                return cachedSettings;
            
            // 1. Chercher via XRInputRouter dans la scène
            var router = Object.FindObjectOfType<Louis.XR.Interactions.Input.XRInputRouter>();
            if (router != null && router.ContextSettings != null)
            {
                cachedSettings = router.ContextSettings;
                return cachedSettings;
            }
            
            // 2. Chercher un InputContextSettings dans le projet
            string[] guids = AssetDatabase.FindAssets("t:InputContextSettings");
            if (guids.Length > 0)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[0]);
                cachedSettings = AssetDatabase.LoadAssetAtPath<InputContextSettings>(path);
                return cachedSettings;
            }
            
            return null;
        }
        
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }
    }
}
