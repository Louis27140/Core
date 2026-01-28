#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Louis.Core.Input;
using Louis.XR.Interactions.Input;
using UnityEditor;
using UnityEditor.IMGUI.Controls;
using UnityEngine;

namespace Louis.XR.Interactions.Input.Editor
{
    /// <summary>
    /// PropertyDrawer pour InputDefinition qui affiche un dropdown avec recherche des inputs disponibles
    /// Affiche tous les inputs triés par type et crée automatiquement le bon type (Float/Vector2/Bool)
    /// </summary>
    [CustomPropertyDrawer(typeof(Vector2InputDefinition), true)]
    [CustomPropertyDrawer(typeof(FloatInputDefinition), true)]
    [CustomPropertyDrawer(typeof(BoolInputDefinition), true)]
    public class InputDefinitionDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // Ne pas appliquer le drawer si on est dans le XRInputRegistry lui-même
            if (IsInRegistry(property))
            {
                EditorGUI.PropertyField(position, property, label, true);
                EditorGUI.EndProperty();
                return;
            }

            // Récupérer les inputs disponibles depuis XRInputRouter
            string[] availableInputs = XRInputRouter.GetAvailableInputNames();

            if (availableInputs == null || availableInputs.Length == 0)
            {
                // Pas d'inputs disponibles - afficher en mode manuel simple
                EditorGUI.PropertyField(position, property, label, true);
            }
            else
            {
                // Afficher le dropdown compact
                DrawCompactDropdown(position, property, label, availableInputs);
            }

            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            // Ne pas appliquer le drawer si on est dans le XRInputRegistry
            if (IsInRegistry(property))
            {
                return EditorGUI.GetPropertyHeight(property, true);
            }

            string[] availableInputs = XRInputRouter.GetAvailableInputNames();
            if (availableInputs == null || availableInputs.Length == 0)
            {
                return EditorGUI.GetPropertyHeight(property, true);
            }
            
            // Hauteur de base: juste le foldout header
            float lineHeight = EditorGUIUtility.singleLineHeight;
            
            // Si pas déplié, juste une ligne
            if (!property.isExpanded)
            {
                return lineHeight;
            }
            
            // Déplié: calculer la hauteur totale
            SerializedProperty contextMaskProp = property.FindPropertyRelative("contextMask");
            SerializedProperty priorityProp = property.FindPropertyRelative("priority");
            
            float contextMaskHeight = contextMaskProp != null 
                ? EditorGUI.GetPropertyHeight(contextMaskProp, true) 
                : lineHeight;
            
            // La hauteur du priority inclut le Header attribute
            float priorityHeight = priorityProp != null
                ? EditorGUI.GetPropertyHeight(priorityProp, true)
                : lineHeight;
            
            float spacing = 4f;
            float totalHeight = lineHeight + spacing                   // Foldout header
                              + priorityHeight + spacing               // Header + Priority
                              + contextMaskHeight + spacing + 8f;      // ContextMask + bottom margin
            
            return totalHeight;
        }

        private bool IsInRegistry(SerializedProperty property)
        {
            // XRInputRegistry n'existe plus - cette vérification n'est plus nécessaire
            return false;
        }

        private void DrawCompactDropdown(Rect position, SerializedProperty property, GUIContent label, string[] availableInputs)
        {
            // Lire les propriétés actuelles
            SerializedProperty inputNameProp = property.FindPropertyRelative("inputName");
            SerializedProperty priorityProp = property.FindPropertyRelative("priority");
            SerializedProperty contextMaskProp = property.FindPropertyRelative("contextMask");

            if (inputNameProp == null || priorityProp == null)
            {
                EditorGUI.LabelField(position, label, new GUIContent("⚠ Invalid InputDefinition"));
                return;
            }

            // Calcul des rectangles
            float lineHeight = EditorGUIUtility.singleLineHeight;
            float spacing = 4f;
            float yPos = position.y;

            // Ligne 1: Foldout avec le nom de la variable comme header + dropdown à droite
            Rect foldoutRect = new Rect(position.x, yPos, position.width, lineHeight);
            
            int currentIndex = System.Array.IndexOf(availableInputs, inputNameProp.stringValue);
            string currentDisplayName = currentIndex >= 0 ? availableInputs[currentIndex] : "None";
            
            // Dessiner le foldout avec le nom de la variable comme label
            Rect foldoutLabelRect = new Rect(position.x, yPos, EditorGUIUtility.labelWidth, lineHeight);
            property.isExpanded = EditorGUI.Foldout(foldoutLabelRect, property.isExpanded, property.name, true);
            
            // Dropdown à droite du foldout
            Rect dropdownRect = new Rect(position.x + EditorGUIUtility.labelWidth + 2, yPos, position.width - EditorGUIUtility.labelWidth - 2, lineHeight);
            
            if (EditorGUI.DropdownButton(dropdownRect, new GUIContent(currentDisplayName), FocusType.Keyboard))
            {
                var dropdown = new InputSelectorDropdown(
                    new AdvancedDropdownState(),
                    property);
                
                dropdown.Show(dropdownRect);
            }

            // Si pas déplié, on s'arrête ici
            if (!property.isExpanded)
            {
                return;
            }

            yPos += lineHeight + spacing;
            
            // Indenter le contenu
            EditorGUI.indentLevel++;

            // Ligne 2: Priority enum (avec Header "Conflict Resolution" inclus automatiquement)
            float priorityHeight = EditorGUI.GetPropertyHeight(priorityProp, true);
            Rect priorityRect = new Rect(position.x, yPos, position.width, priorityHeight);
            EditorGUI.PropertyField(priorityRect, priorityProp, true);
            yPos += priorityHeight + spacing;

            // Ligne 3: ContextMask avec le drawer personnalisé
            if (contextMaskProp != null)
            {
                float contextMaskHeight = EditorGUI.GetPropertyHeight(contextMaskProp, true);
                Rect contextMaskRect = new Rect(position.x, yPos, position.width, contextMaskHeight);
                
                // Utiliser le PropertyDrawer InputContextMaskDrawer
                EditorGUI.PropertyField(contextMaskRect, contextMaskProp, new GUIContent("Context Mask", "Contextes dans lesquels cet input peut s'exécuter"), true);
            }
            
            EditorGUI.indentLevel--;
        }

        private void DrawManualFields(Rect position, SerializedProperty property, int startLineOffset)
        {
            SerializedProperty inputNameProp = property.FindPropertyRelative("inputName");
            SerializedProperty priorityProp = property.FindPropertyRelative("priority");

            float yOffset = position.y + (EditorGUIUtility.singleLineHeight + 2) * startLineOffset;

            if (inputNameProp != null)
            {
                Rect inputNameRect = new Rect(position.x, yOffset, position.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.PropertyField(inputNameRect, inputNameProp);
                yOffset += EditorGUIUtility.singleLineHeight + 2;
            }

            if (priorityProp != null)
            {
                Rect priorityRect = new Rect(position.x, yOffset, position.width, EditorGUIUtility.singleLineHeight);
                EditorGUI.PropertyField(priorityRect, priorityProp);
            }
        }

    }

    /// <summary>
    /// AdvancedDropdown pour la sélection d'inputs avec barre de recherche intégrée
    /// Affiche tous les inputs groupés par type (Float → Vector2 → Bool)
    /// </summary>
    internal class InputSelectorDropdown : AdvancedDropdown
    {
        private readonly SerializedProperty property;
        private XRInputRouter.InputActionInfo[] allActions;

        public InputSelectorDropdown(
            AdvancedDropdownState state,
            SerializedProperty property) : base(state)
        {
            this.property = property;
            minimumSize = new Vector2(250, 350);
        }

        protected override AdvancedDropdownItem BuildRoot()
        {
            var root = new AdvancedDropdownItem("Select Input");

            // Récupérer toutes les actions avec leurs types
            allActions = XRInputRouter.GetAvailableInputsWithTypes();

            // Créer les groupes par type avec sous-groupes par main
            var floatGroup = new AdvancedDropdownItem("Float");
            var floatLeft = new AdvancedDropdownItem("Left Hand");
            var floatRight = new AdvancedDropdownItem("Right Hand");

            var vector2Group = new AdvancedDropdownItem("Vector2");
            var vector2Left = new AdvancedDropdownItem("Left Hand");
            var vector2Right = new AdvancedDropdownItem("Right Hand");

            var boolGroup = new AdvancedDropdownItem("Bool");
            var boolLeft = new AdvancedDropdownItem("Left Hand");
            var boolRight = new AdvancedDropdownItem("Right Hand");

            // Trier alphabétiquement
            var sortedActions = allActions
                .OrderBy(a => a.name)
                .ToArray();

            for (int i = 0; i < sortedActions.Length; i++)
            {
                var actionInfo = sortedActions[i];
                var item = new AdvancedDropdownItem(actionInfo.GetDisplayName());
                // Stocker l'index dans le tableau original
                item.id = System.Array.IndexOf(allActions, actionInfo);

                // Déterminer le sous-groupe (main) depuis handSide
                AdvancedDropdownItem handGroup;
                bool isLeft = actionInfo.handSide == Louis.XR.Interactions.Input.XRHandSide.Left;
                bool isRight = actionInfo.handSide == Louis.XR.Interactions.Input.XRHandSide.Right;

                switch (actionInfo.type)
                {
                    case Louis.Core.Input.InputType.Float:
                        handGroup = isLeft ? floatLeft : floatRight;
                        handGroup.AddChild(item);
                        break;
                    case Louis.Core.Input.InputType.Vector2:
                        handGroup = isLeft ? vector2Left : vector2Right;
                        handGroup.AddChild(item);
                        break;
                    case Louis.Core.Input.InputType.Bool:
                        handGroup = isLeft ? boolLeft : boolRight;
                        handGroup.AddChild(item);
                        break;
                }
            }

            // Ajouter les sous-groupes aux groupes principaux
            AddHandGroups(floatGroup, floatLeft, floatRight);
            AddHandGroups(vector2Group, vector2Left, vector2Right);
            AddHandGroups(boolGroup, boolLeft, boolRight);

            // Ajouter les groupes principaux dans l'ordre
            if (floatGroup.children.Any())
                root.AddChild(floatGroup);
            if (vector2Group.children.Any())
                root.AddChild(vector2Group);
            if (boolGroup.children.Any())
                root.AddChild(boolGroup);

            return root;
        }

        private void AddHandGroups(AdvancedDropdownItem parent, AdvancedDropdownItem left, AdvancedDropdownItem right)
        {
            if (left.children.Any())
                parent.AddChild(left);
            if (right.children.Any())
                parent.AddChild(right);
        }

        protected override void ItemSelected(AdvancedDropdownItem item)
        {
            int selectedIndex = item.id;
            
            if (selectedIndex >= 0 && selectedIndex < allActions.Length)
            {
                var selectedAction = allActions[selectedIndex];
                
                // Récupérer les valeurs actuelles avant de changer le type
                SerializedProperty priorityProp = property.FindPropertyRelative("priority");
                SerializedProperty contextMaskProp = property.FindPropertyRelative("contextMask");
                
                int currentPriority = priorityProp?.intValue ?? (int)InputPriority.Normal;
                int currentContextMask = contextMaskProp?.intValue ?? ~0;
                
                // Déterminer le type actuel de l'InputDefinition
                Louis.Core.Input.InputType currentType = GetCurrentType();
                
                // Si le type change et qu'on utilise SerializeReference, créer une nouvelle instance
                if (property.propertyType == SerializedPropertyType.ManagedReference && 
                    currentType != selectedAction.type)
                {
                    // Créer une nouvelle instance du bon type
                    object newInstance = CreateInputDefinition(selectedAction.type, selectedAction.name, currentPriority, currentContextMask);
                    property.managedReferenceValue = newInstance;
                }
                else
                {
                    // Même type ou pas de SerializeReference - juste mettre à jour le nom et le type
                    SerializedProperty inputNameProp = property.FindPropertyRelative("inputName");
                    SerializedProperty inputTypeProp = property.FindPropertyRelative("inputType");
                    
                    if (inputNameProp != null)
                        inputNameProp.stringValue = selectedAction.name;
                    if (inputTypeProp != null)
                        inputTypeProp.intValue = (int)selectedAction.type;
                }
                
                property.serializedObject.ApplyModifiedProperties();
            }
        }
        
        private Louis.Core.Input.InputType GetCurrentType()
        {
            // Essayer de récupérer le type depuis la propriété
            if (property.propertyType == SerializedPropertyType.ManagedReference)
            {
                string typeName = property.managedReferenceFullTypename;
                if (typeName.Contains("FloatInputDefinition"))
                    return Louis.Core.Input.InputType.Float;
                if (typeName.Contains("Vector2InputDefinition"))
                    return Louis.Core.Input.InputType.Vector2;
                if (typeName.Contains("BoolInputDefinition"))
                    return Louis.Core.Input.InputType.Bool;
            }
            else
            {
                string typeName = property.type;
                if (typeName.Contains("FloatInputDefinition"))
                    return Louis.Core.Input.InputType.Float;
                if (typeName.Contains("Vector2InputDefinition"))
                    return Louis.Core.Input.InputType.Vector2;
                if (typeName.Contains("BoolInputDefinition"))
                    return Louis.Core.Input.InputType.Bool;
            }
            
            return Louis.Core.Input.InputType.Float;
        }
        
        private object CreateInputDefinition(Louis.Core.Input.InputType type, string inputName, int priority, int contextMask)
        {
            switch (type)
            {
                case Louis.Core.Input.InputType.Float:
                    return new FloatInputDefinition(inputName, (InputPriority)priority);
                case Louis.Core.Input.InputType.Vector2:
                    return new Vector2InputDefinition(inputName, (InputPriority)priority);
                case Louis.Core.Input.InputType.Bool:
                    return new BoolInputDefinition(inputName, (InputPriority)priority);
                default:
                    return new FloatInputDefinition(inputName, (InputPriority)priority);
            }
        }
    }
}
#endif
