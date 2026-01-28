# ⌨️ Système de Clavier (Keyboard)

[← Retour au README principal](../README.md)

Système de clavier virtuel interactif pour saisie de texte en VR.

## Architecture

```mermaid
classDiagram
    class KeyboardController {
        <<MonoBehaviour>>
        +string CurrentText
        +KeyboardLayout layout
        +TMP_Text displayText
        +OnTextChanged event
        +OnSubmit event
        +PressKey(key) void
        +Backspace() void
        +Submit() void
    }
    
    class KeyboardLayout {
        <<ScriptableObject>>
        +List~KeyboardRow~ rows
    }
    
    class KeyboardRow {
        <<Serializable>>
        +List~KeyDefinition~ keys
    }
    
    class KeyDefinition {
        <<Serializable>>
        +string label
        +string value
        +float width
    }
    
    KeyboardController --> KeyboardLayout : uses
    KeyboardLayout *-- KeyboardRow : contains
    KeyboardRow *-- KeyDefinition : contains
```

## Classes principales

### KeyboardController (MonoBehaviour)

Contrôleur principal du clavier virtuel.

| Propriété | Description |
|-----------|-------------|
| `CurrentText` | Texte actuel saisi |
| `layout` | Layout du clavier (ScriptableObject) |
| `displayText` | Affichage TextMeshPro du texte |

| Event | Description |
|-------|-------------|
| `OnTextChanged` | Déclenché à chaque modification du texte |
| `OnSubmit` | Déclenché lors de la validation |

| Méthode | Description |
|---------|-------------|
| `PressKey(string)` | Simule l'appui sur une touche |
| `Backspace()` | Supprime le dernier caractère |
| `Submit()` | Valide la saisie |

### KeyboardLayout (ScriptableObject)

Gestion de différentes dispositions de clavier avec support multilingue.

| Propriété | Description |
|-----------|-------------|
| `rows` | Liste des rangées de touches |

### KeyboardRow (Serializable)

Représente une rangée de touches.

| Propriété | Description |
|-----------|-------------|
| `keys` | Liste des définitions de touches |

### KeyDefinition (Serializable)

Définition d'une touche individuelle.

| Propriété | Description |
|-----------|-------------|
| `label` | Texte affiché sur la touche |
| `value` | Valeur envoyée lors de l'appui |
| `width` | Largeur relative de la touche |

## Exemple d'utilisation

```csharp
using Louis.Core.Keyboard;

public class KeyboardExample : MonoBehaviour
{
    [SerializeField] private KeyboardController keyboard;
    
    void Start()
    {
        keyboard.OnTextChanged += OnTextChanged;
        keyboard.OnSubmit += OnSubmit;
    }
    
    void OnTextChanged(string text)
    {
        Debug.Log($"Texte actuel: {text}");
    }
    
    void OnSubmit()
    {
        Debug.Log($"Texte validé: {keyboard.CurrentText}");
    }
}
```

## Fichiers sources

- `Runtime/Keyboard/KeyboardController.cs`
- `Runtime/Keyboard/KeyboardLayout.cs`
