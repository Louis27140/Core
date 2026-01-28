# 🐛 Utilitaires de Debug (Utils/Debug)

[← Retour au README principal](../README.md)

Système de logging visuel pour le débogage en VR.

## Architecture

```mermaid
classDiagram
    class IDebuggerLogger {
        <<interface>>
        +ToggleDebugger(enabled) void
    }
    
    class DebugLoggerController {
        <<MonoBehaviour>>
        +Transform root
        +DebugLogItem prefab
        +int maxEntries
        +GameObject debuggerRoot
        -List~DebugLogItem~ entries
        -int currentIndex
        +ToggleDebugger(enabled) void
        -OnLogReceived(condition, stackTrace, type) void
    }
    
    class DebugLogItem {
        <<MonoBehaviour>>
        +TMP_Text messageText
        +Image background
        +SetLog(message, type, stackTrace) void
    }
    
    IDebuggerLogger <|.. DebugLoggerController : implements
    DebugLoggerController *-- DebugLogItem : contains many
```

## Classes principales

### IDebuggerLogger (Interface)

Interface pour les systèmes de logging personnalisés.

| Méthode | Description |
|---------|-------------|
| `ToggleDebugger(bool)` | Active/désactive le debugger |

### DebugLoggerController (MonoBehaviour)

Affichage des logs Unity dans un canvas 3D visible en VR.

| Propriété | Description |
|-----------|-------------|
| `root` | Transform conteneur des logs |
| `prefab` | Prefab pour chaque entrée de log |
| `maxEntries` | Nombre maximum d'entrées (défaut: 25) |
| `debuggerRoot` | GameObject racine à activer/désactiver |

**Fonctionnalités :**
- Pré-instanciation des entrées de log pour éviter les allocations runtime
- Système circulaire (réutilisation des entrées anciennes)
- Capture automatique des logs Unity (`Debug.Log`, `Debug.LogWarning`, `Debug.LogError`)
- Affichage coloré selon le type de log

### DebugLogItem (MonoBehaviour)

Représente une entrée de log visuelle.

| Propriété | Description |
|-----------|-------------|
| `messageText` | Texte du message (TextMeshPro) |
| `background` | Image de fond (colorée selon le type) |

| Méthode | Description |
|---------|-------------|
| `SetLog(message, type, stackTrace)` | Configure l'affichage du log |

**Couleurs par type :**
- **Info** : Blanc/Gris
- **Warning** : Jaune
- **Error** : Rouge

## Configuration

1. Créer un Canvas en World Space dans votre scène
2. Ajouter le composant `DebugLoggerController`
3. Configurer le prefab `DebugLogItem`
4. Définir le nombre maximum d'entrées

## Activation en VR

Pour activer/désactiver le debugger en VR, utilisez `XRDebugLogger` du package `com.louis.xr.interactions` qui permet le toggle via une combinaison de boutons (Primary + Secondary).

## Exemple d'utilisation

```csharp
using Louis.Core.Utils.Debug;
using UnityEngine;

public class DebugExample : MonoBehaviour
{
    [SerializeField] private DebugLoggerController debugger;
    
    void Start()
    {
        // Le debugger capture automatiquement tous les Debug.Log
        Debug.Log("Application démarrée");
        Debug.LogWarning("Attention : mode debug actif");
    }
    
    void Update()
    {
        // Toggle manuel si nécessaire
        if (Input.GetKeyDown(KeyCode.D))
        {
            debugger.ToggleDebugger(!debugger.gameObject.activeSelf);
        }
    }
}
```

## Fichiers sources

- `Runtime/Utils/Debug/IDebuggerLogger.cs`
- `Runtime/Utils/Debug/DebugLoggerController.cs`
- `Runtime/Utils/Debug/DebugLogItem.cs`
