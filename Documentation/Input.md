# 🎮 Système d'Input (Input)

[← Retour au README principal](../README.md)

Système d'abstraction d'input extensible avec gestion des priorités et contextes. Conçu pour permettre à **plusieurs systèmes de partager le même input physique** (ex: joystick utilisé par Locomotion, Grab Manipulation, UI Navigation) avec résolution automatique des conflits.

## Architecture

```mermaid
classDiagram
    class InputDefinition {
        <<abstract>>
        +string InputName
        +InputType InputType
        +InputPriority Priority
        +int ContextMask
        #GetSource() IInputSource
        #CanReadInput(channel) bool
    }
    
    class FloatInputDefinition {
        +GetValue(channel) float
        +OnValueChanged event
        +OnPressed event
        +OnReleased event
    }
    
    class Vector2InputDefinition {
        +GetValue(channel) Vector2
        +OnValueChanged event
    }
    
    class BoolInputDefinition {
        +GetValue(channel) bool
        +OnPressed event
        +OnReleased event
    }
    
    class IInputSource {
        <<interface>>
        +string SourceName
        +bool IsActive
        +ReadFloat(name, channel) float
        +ReadVector2(name, channel) Vector2
        +ReadBool(name, channel) bool
    }
    
    class InputContextSettings {
        <<ScriptableObject>>
        +string[] ContextNames
        +GetContextIndex(name) int
        +GetContextName(index) string
        +IsContextInMask(mask, index) bool
    }
    
    class InputPriority {
        <<enum>>
        Low = 0
        Normal = 1
        High = 2
        System = 3
    }
    
    InputDefinition <|-- FloatInputDefinition
    InputDefinition <|-- Vector2InputDefinition
    InputDefinition <|-- BoolInputDefinition
    InputDefinition ..> IInputSource : uses
    InputDefinition ..> InputContextSettings : uses
    InputDefinition --> InputPriority : has
```

## Pourquoi ce système ?

| Problème | Solution |
|----------|----------|
| Joystick partagé entre Locomotion et Grab | **Context Stack** : Push "Grab" context → Locomotion inputs bloqués |
| Plusieurs systèmes veulent le même bouton | **Priorités** : System > High > Normal > Low |
| Configuration Inspector-friendly | **InputDefinition** sérialisables avec dropdown des actions |
| Découplage source/consommateur | **IInputSource** interface (XRInputRouter l'implémente) |

## Cas d'usage prévus

1. **Grab avec manipulation** : Joystick claim pendant rotation/distance d'objet
2. **UI radial menu** : Joystick pour naviguer dans un menu
3. **Tool mode** : Joystick pour ajuster un paramètre d'outil
4. **Inventory browsing** : Joystick pour scroller dans l'inventaire

## Classes principales

### InputDefinition (Classe abstraite)

Classe de base pour les définitions d'input typées.

| Propriété | Description |
|-----------|-------------|
| `InputName` | Nom de l'action (dropdown dans Inspector) |
| `InputType` | Type de valeur (Bool, Float, Vector2) |
| `Priority` | Priorité pour la résolution des conflits |
| `ContextMask` | Masque de bits des contextes où l'input est actif |

| Méthode | Description |
|---------|-------------|
| `CanReadInput(channel)` | Vérifie contexte + priorité avant lecture |
| `GetSource()` | Trouve l'IInputSource actif |

### FloatInputDefinition

Input pour valeurs analogiques (Trigger, Grip).

| Méthode | Description |
|---------|-------------|
| `GetValue(channel)` | Lit la valeur float (0-1) |

| Event | Description |
|-------|-------------|
| `OnValueChanged` | Quand la valeur change |
| `OnPressed` | Quand la valeur dépasse le seuil |
| `OnReleased` | Quand la valeur redescend sous le seuil |

### Vector2InputDefinition

Input pour valeurs 2D (Thumbstick, Touchpad).

| Méthode | Description |
|---------|-------------|
| `GetValue(channel)` | Lit la valeur Vector2 |

| Event | Description |
|-------|-------------|
| `OnValueChanged` | Quand la valeur change |

### BoolInputDefinition

Input pour boutons (Primary, Secondary, Menu).

| Méthode | Description |
|---------|-------------|
| `GetValue(channel)` | Lit l'état booléen |

| Event | Description |
|-------|-------------|
| `OnPressed` | Quand le bouton est pressé |
| `OnReleased` | Quand le bouton est relâché |

### InputPriority (Enum)

```csharp
public enum InputPriority
{
    Low = 0,      // Systèmes de fond (ambiance, analytics)
    Normal = 1,   // Locomotion, interactions standard
    High = 2,     // Grab actif, manipulation d'objets
    System = 3    // UI système, menus critiques
}
```

### InputContextSettings (ScriptableObject)

Configuration globale des contextes disponibles, similaire aux Layers Unity.

**Contextes par défaut :** Default, Locomotion, Interaction, UI, Grab, Tool

**Menu de création :** `Create > Core/Input/Input Context Settings`

| Méthode | Description |
|---------|-------------|
| `GetContextIndex(name)` | Récupère l'index d'un contexte par nom |
| `GetContextName(index)` | Récupère le nom d'un contexte par index |
| `IsContextInMask(mask, index)` | Vérifie si un contexte est dans un masque |

### IInputSource (Interface)

Interface pour les sources d'input (XRInputRouter, MockInputSource pour tests).

| Propriété | Description |
|-----------|-------------|
| `SourceName` | Nom de la source |
| `IsActive` | Si la source est active |

| Méthode | Description |
|---------|-------------|
| `ReadFloat(inputName, channel)` | Lit une valeur float |
| `ReadVector2(inputName, channel)` | Lit une valeur Vector2 |
| `ReadBool(inputName, channel)` | Lit un état booléen |

### InputConflictResolver

Accesseur statique pour la résolution des conflits. Gestion du claiming d'inputs par priorité - permet à un seul système de "posséder" un input à un moment donné.

## Exemple d'utilisation

```csharp
using Louis.Core.Input;
using UnityEngine;

public class GrabManipulation : MonoBehaviour
{
    // Configuré dans l'Inspector avec dropdown
    [SerializeField] private Vector2InputDefinition joystickInput;
    [SerializeField] private BoolInputDefinition rotateButton;
    
    void Update()
    {
        // channel 0 = Left, 1 = Right
        int channel = 1; // Main droite
        
        // La lecture respecte automatiquement contextes et priorités
        Vector2 joystick = joystickInput.GetValue(channel);
        bool rotate = rotateButton.GetValue(channel);
        
        if (rotate)
        {
            // Utiliser joystick.x/y pour la rotation
            transform.Rotate(Vector3.up, joystick.x * 100f * Time.deltaTime);
        }
    }
}
```

## Intégration avec XR

Le package `com.louis.xr.interactions` fournit `XRInputRouter` qui implémente `IInputSource` et ajoute :
- Context Stack (`PushContext`/`PopContext`)
- Lecture des inputs XR (Trigger, Grip, Thumbstick, etc.)
- Support multi-mains (Left/Right)

Voir [XRInputRouter Documentation](../../com.louis.xr.interactions/Documentation/Input.md) pour plus de détails.

## Fichiers sources

- `Runtime/Input/InputDefinition.cs`
- `Runtime/Input/InputPriority.cs`
- `Runtime/Input/InputContextSettings.cs`
- `Runtime/Input/InputContextMaskAttribute.cs`
- `Runtime/Input/IInputSource.cs`
- `Runtime/Input/IInputConflictResolver.cs`
- `Runtime/Input/InputConflictResolver.cs`
- `Runtime/Input/InputBinding.cs`
