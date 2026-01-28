# 🚪 Système d'Objets Ouvrables (Openable)

[← Retour au README principal](../README.md)

Système physique pour portes, tiroirs et autres objets ouvrables.

## Architecture

```mermaid
classDiagram
    class OpenableBase {
        <<abstract MonoBehaviour>>
        +OpenableState CurrentState
        +float Progress
        #Rigidbody rb
        #UpdateDriver(progress) void
        +Lock() void
        +Unlock() void
    }
    
    class OpenableState {
        <<enum>>
        Closed
        HalfOpened
        Opened
        Locked
    }
    
    class HingeOpenable {
        <<MonoBehaviour>>
        +bool autoOpen
        +bool isLocked
        -HingeJoint hinge
        -CalculateProgress() float
    }
    
    class SlideOpenable {
        <<MonoBehaviour>>
        +bool isLocked
        -ConfigurableJoint joint
        -CalculateProgress() float
    }
    
    OpenableBase <|-- HingeOpenable : extends
    OpenableBase <|-- SlideOpenable : extends
    OpenableBase --> OpenableState : uses
```

## Classes principales

### OpenableBase (Classe abstraite)

Classe de base pour tous les objets ouvrables.

#### États possibles (OpenableState)

| État | Description |
|------|-------------|
| `Closed` | Fermé |
| `HalfOpened` | Partiellement ouvert |
| `Opened` | Complètement ouvert |
| `Locked` | Verrouillé |

#### Propriétés

| Propriété | Description |
|-----------|-------------|
| `CurrentState` | État actuel de l'objet |
| `Progress` | Progression d'ouverture (0-1) |
| `rb` | Rigidbody pour la physique |

#### Méthodes

| Méthode | Description |
|---------|-------------|
| `UpdateDriver(float)` | Mise à jour de la progression (protégée) |
| `Lock()` | Verrouille l'objet |
| `Unlock()` | Déverrouille l'objet |

### HingeOpenable

Objet s'ouvrant avec rotation (portes, trappes). Utilise un `HingeJoint`.

| Propriété | Description |
|-----------|-------------|
| `autoOpen` | Ouverture automatique |
| `isLocked` | État de verrouillage |

Calcul automatique de la progression basé sur l'angle du joint.

### SlideOpenable

Objet s'ouvrant par glissement (tiroirs). Utilise un `ConfigurableJoint`.

| Propriété | Description |
|-----------|-------------|
| `isLocked` | État de verrouillage |

Calcul automatique de la progression basé sur la position Z.

## Exemple d'utilisation

### Porte avec HingeJoint

1. Créer un GameObject pour la porte
2. Ajouter un `Rigidbody`
3. Ajouter un `HingeJoint` configuré
4. Ajouter le composant `HingeOpenable`

### Tiroir avec ConfigurableJoint

1. Créer un GameObject pour le tiroir
2. Ajouter un `Rigidbody`
3. Ajouter un `ConfigurableJoint` avec limites sur l'axe Z
4. Ajouter le composant `SlideOpenable`

```csharp
using Louis.Core.Openable;

public class DoorController : MonoBehaviour
{
    [SerializeField] private HingeOpenable door;
    
    void Update()
    {
        // Vérifier l'état
        if (door.CurrentState == OpenableState.Opened)
        {
            Debug.Log("La porte est ouverte!");
        }
        
        // Verrouiller/déverrouiller
        if (Input.GetKeyDown(KeyCode.L))
        {
            if (door.CurrentState == OpenableState.Locked)
                door.Unlock();
            else
                door.Lock();
        }
    }
}
```

## Fichiers sources

- `Runtime/Openable/OpenableBase.cs`
- `Runtime/Openable/HingeOpenable.cs`
- `Runtime/Openable/SlideOpenable.cs`
