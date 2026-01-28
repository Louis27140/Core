# 📦 Système d'Inventaire (Inventory)

[← Retour au README principal](../README.md)

Système complet de gestion d'inventaire avec support pour les ScriptableObjects.

## Architecture

```mermaid
classDiagram
    class IInventory {
        <<interface>>
        +TryAdd(item, count) bool
        +TryRemove(item, count) bool
        +GetCount(item) int
        +GetAll() Dictionary
        +OnChanged event
    }
    
    class InventoryContainer {
        -Dictionary~InventoryItemDefinition, int~ items
        +TryAdd(item, count) bool
        +TryRemove(item, count) bool
        +GetCount(item) int
        +GetAll() Dictionary
        +OnChanged event
    }
    
    class InventoryBehaviour {
        <<MonoBehaviour>>
        -InventoryContainer container
        +IInventory Inventory
    }
    
    class InventoryItemDefinition {
        <<ScriptableObject>>
        +string id
        +string displayName
        +Sprite icon
        +int maxStackSize
        +GameObject prefab
    }
    
    class InventoryItem {
        <<MonoBehaviour>>
        +InventoryItemDefinition definition
    }
    
    IInventory <|.. InventoryContainer : implements
    InventoryBehaviour *-- InventoryContainer : contains
    InventoryContainer o-- InventoryItemDefinition : stores
    InventoryItem --> InventoryItemDefinition : references
```

## Classes principales

### InventoryContainer

Implémente `IInventory` - Gestion des items avec compteurs.

| Méthode | Description |
|---------|-------------|
| `TryAdd(InventoryItemDefinition, int)` | Ajoute des items à l'inventaire |
| `TryRemove(InventoryItemDefinition, int)` | Retire des items de l'inventaire |
| `GetCount(InventoryItemDefinition)` | Récupère le nombre d'items |
| `GetAll()` | Retourne tous les items de l'inventaire |

**Event :** `OnChanged` - Déclenché lors de modifications

### InventoryItemDefinition (ScriptableObject)

Définition d'un item d'inventaire.

| Propriété | Description |
|-----------|-------------|
| `id` | Identifiant unique (GUID) |
| `displayName` | Nom affiché |
| `icon` | Icône de l'item |
| `maxStackSize` | Taille maximale de pile |
| `prefab` | Prefab GameObject associé |

**Menu de création :** `Create > Core > Inventory > Item Definition`

### InventoryBehaviour (MonoBehaviour)

Composant attachable aux GameObjects. Fournit une instance de `IInventory` avec initialisation automatique d'un `InventoryContainer`.

### InventoryItem (MonoBehaviour)

Représente un item physique dans la scène. Référence une `InventoryItemDefinition`.

### IInventory (Interface)

Interface pour les systèmes d'inventaire personnalisés.

## Éditeur

**InventoryItemDefinitionEditor** - Éditeur custom pour les InventoryItemDefinition permettant la régénération des IDs.

## Exemple d'utilisation

```csharp
using Louis.Core.Inventory;

// 1. Créer une InventoryItemDefinition via le menu
//    Create > Core > Inventory > Item Definition

// 2. Attacher InventoryBehaviour à un GameObject
public class InventoryExample : MonoBehaviour
{
    [SerializeField] private InventoryBehaviour inventoryBehaviour;
    [SerializeField] private InventoryItemDefinition itemDef;
    
    void Start()
    {
        var inventory = inventoryBehaviour.Inventory;
        inventory.OnChanged += OnInventoryChanged;
        
        // Ajouter un item
        inventory.TryAdd(itemDef, 1);
    }
    
    void OnInventoryChanged()
    {
        Debug.Log("Inventaire modifié!");
    }
}
```

## Fichiers sources

- `Runtime/Inventory/IInventory.cs`
- `Runtime/Inventory/InventoryContainer.cs`
- `Runtime/Inventory/InventoryBehaviour.cs`
- `Runtime/Inventory/InventoryItemDefinition.cs`
- `Runtime/Inventory/InventoryItem.cs`
- `Editor/Inventory/InventoryItemDefinitionEditor.cs`
