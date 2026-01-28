# 🔧 Système d'Outils (Tools)

[← Retour au README principal](../README.md)

Outils interactifs activables par gâchette.

## Architecture

```mermaid
classDiagram
    class ITriggerTool {
        <<interface>>
        +OnTriggerValue(value) void
        +OnTriggerPressed() void
        +OnTriggerReleased() void
    }
    
    class FlashLightTool {
        <<MonoBehaviour>>
        +Material glassMaterial
        +bool isToggle
        -Light light
        -bool isOn
        +OnTriggerPressed() void
        +OnTriggerReleased() void
        +OnTriggerValue(value) void
    }
    
    class CameraTool {
        <<MonoBehaviour>>
        +RenderTexture renderTexture
        +Transform pictureOut
        +GameObject picturePrefab
        +float ejectionDistance
        +float ejectionDuration
        +OnTriggerPressed() void
        +OnTriggerReleased() void
        +OnTriggerValue(value) void
        -CapturePhoto() IEnumerator
    }
    
    ITriggerTool <|.. FlashLightTool : implements
    ITriggerTool <|.. CameraTool : implements
```

## Interface ITriggerTool

Interface pour les outils activables par gâchette.

| Méthode | Description |
|---------|-------------|
| `OnTriggerValue(float)` | Appelé avec la valeur analogique de la gâchette (0-1) |
| `OnTriggerPressed()` | Appelé quand la gâchette dépasse le seuil |
| `OnTriggerReleased()` | Appelé quand la gâchette redescend sous le seuil |

## Implémentations

### FlashLightTool

Lampe torche interactive avec deux modes de fonctionnement.

| Propriété | Description |
|-----------|-------------|
| `glassMaterial` | Matériau du verre (avec émission) |
| `isToggle` | Mode toggle activé (sinon mode Hold) |

**Modes :**
- **Toggle** : Allumage/extinction au clic
- **Hold** : Allumé tant que la gâchette est pressée

Gestion automatique de l'émission du matériau.

### CameraTool

Appareil photo virtuel avec génération de photos physiques.

| Propriété | Description |
|-----------|-------------|
| `renderTexture` | Texture de rendu de la caméra |
| `pictureOut` | Point de sortie des photos |
| `picturePrefab` | Prefab de la photo générée |
| `ejectionDistance` | Distance d'éjection |
| `ejectionDuration` | Durée de l'animation d'éjection |

**Fonctionnalités :**
- Capture de screenshots via RenderTexture
- Génération de photos physiques (prefabs)
- Animation d'éjection des photos
- Désactivation temporaire du grab pendant l'éjection

## Exemple : Créer un outil personnalisé

```csharp
using Louis.Core.Tools;
using UnityEngine;

public class LaserPointerTool : MonoBehaviour, ITriggerTool
{
    [SerializeField] private LineRenderer laser;
    [SerializeField] private float maxDistance = 10f;
    
    private bool isActive = false;
    
    public void OnTriggerPressed()
    {
        isActive = true;
        laser.enabled = true;
    }
    
    public void OnTriggerReleased()
    {
        isActive = false;
        laser.enabled = false;
    }
    
    public void OnTriggerValue(float value)
    {
        // Optionnel : ajuster l'intensité selon la pression
        if (isActive)
        {
            laser.startColor = new Color(1, 0, 0, value);
        }
    }
    
    void Update()
    {
        if (isActive)
        {
            laser.SetPosition(0, transform.position);
            laser.SetPosition(1, transform.position + transform.forward * maxDistance);
        }
    }
}
```

## Intégration VR

Pour utiliser ces outils en VR, connectez-les avec `XRTriggerToolHandler` disponible dans le package `com.louis.xr.interactions`.

## Samples

Des prefabs prêts à l'emploi sont disponibles dans les Samples du package :
- **FlashLight.prefab** : Lampe torche configurée
- **Camera.prefab** : Appareil photo avec éjection

## Fichiers sources

- `Runtime/Tools/ITriggerTool.cs`
- `Runtime/Tools/FlashLightTool.cs`
- `Runtime/Tools/CameraTool.cs`
