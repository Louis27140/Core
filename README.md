# Louis - XR Core

## Description

Package Unity fournissant les fonctionnalités de base pour des expériences XR. Ce package contient des systèmes réutilisables pour la gestion d'inventaire, des claviers virtuels, des objets ouvrables, des outils interactifs et des utilitaires de débogage.

## Version

**0.1.0**

## Prérequis

- Unity 2022.3 ou supérieur
- MIT License

## Installation

1. Ouvrir le Package Manager dans Unity
2. Sélectionner "Add package from disk..."
3. Naviguer vers le fichier `package.json` de ce package

## ⚡ Démarrage Rapide

Ce package fournit des **systèmes fondamentaux réutilisables** pour vos projets XR :

- 📦 **Inventory** : Système complet de gestion d'items avec ScriptableObjects
- ⌨️ **Keyboard** : Clavier virtuel interactif pour saisie de texte
- 🚪 **Openable** : Portes et tiroirs avec physique réaliste
- 🔧 **Tools** : Outils activables par gâchette (lampe, appareil photo)
- 🐛 **Debug** : Logging visuel in-VR pour le débogage

### Exemple Rapide : Créer un inventaire

```csharp
using Louis.Core.Inventory;

// 1. Créer une ItemDefinition (Create > Core > Inventory > Item Definition)
// 2. Attacher InventoryBehaviour à un GameObject
public class QuickStart : MonoBehaviour
{
    [SerializeField] private InventoryBehaviour inventoryBehaviour;
    [SerializeField] private InventoryItemDefinition item;

    void Start()
    {
        // Ajouter un item à l'inventaire
        inventoryBehaviour.Inventory.TryAdd(item, 1);
    }
}
```

➡️ **Voir les sections détaillées ci-dessous pour en savoir plus sur chaque système.**

## Fonctionnalités

Ce package fournit 5 systèmes fondamentaux organisés de manière modulaire :

- 📦 **Inventory** : Gestion d'items avec compteurs et events
- ⌨️ **Keyboard** : Clavier virtuel avec layouts personnalisables
- 🚪 **Openable** : Objets physiques interactifs (rotation/translation)
- 🔧 **Tools** : Interface ITriggerTool pour outils VR
- 🐛 **Debug** : Visualisation des logs Unity en VR

### 📦 Système d'Inventaire (Inventory)

Système complet de gestion d'inventaire avec support pour les ScriptableObjects.

#### Classes principales

**InventoryContainer**
- Implémente `IInventory`
- Gestion des items avec compteurs
- Méthodes :
  - `TryAdd(InventoryItemDefinition, int)` : Ajoute des items à l'inventaire
  - `TryRemove(InventoryItemDefinition, int)` : Retire des items de l'inventaire
  - `GetCount(InventoryItemDefinition)` : Récupère le nombre d'items
  - `GetAll()` : Retourne tous les items de l'inventaire
- Event `OnChanged` : Déclenché lors de modifications

**InventoryItemDefinition** (ScriptableObject)
- Définition d'un item d'inventaire
- Propriétés :
  - `id` : Identifiant unique (GUID)
  - `displayName` : Nom affiché
  - `icon` : Icône de l'item
  - `maxStackSize` : Taille maximale de pile
  - `prefab` : Prefab GameObject associé
- Menu de création : `Core/Inventory/Item Definition`

**InventoryBehaviour** (MonoBehaviour)
- Composant attachable aux GameObjects
- Fournit une instance de `IInventory`
- Initialisation automatique d'un `InventoryContainer`

**InventoryItem** (MonoBehaviour)
- Représente un item physique dans la scène
- Référence une `InventoryItemDefinition`

**IInventory** (Interface)
- Interface pour les systèmes d'inventaire personnalisés

#### Éditeur

**InventoryItemDefinitionEditor**
- Éditeur custom pour les InventoryItemDefinition
- Permet la régénération des IDs

---

### ⌨️ Système de Clavier (Keyboard)

Système de clavier virtuel interactif pour saisie de texte en VR.

#### Classes principales

**KeyboardController**
- Contrôleur principal du clavier virtuel
- Propriétés :
  - `CurrentText` : Texte actuel saisi
- Events :
  - `OnTextChanged` : Déclenché à chaque modification du texte
  - `OnSubmit` : Déclenché lors de la validation
- Méthodes :
  - `PressKey(string)` : Simule l'appui sur une touche
  - `Backspace()` : Supprime le dernier caractère
  - `Submit()` : Valide la saisie

**KeyboardLayout**
- Gestion de différentes dispositions de clavier
- Support multilingue

**KeyboardRenderer**
- Rendu visuel du clavier
- Mise à jour de l'affichage des touches

---

### 🚪 Système d'Objets Ouvrables (Openable)

Système physique pour portes, tiroirs et autres objets ouvrables.

#### Classes principales

**OpenableBase** (Classe abstraite)
- Classe de base pour tous les objets ouvrables
- États possibles :
  - `Closed` : Fermé
  - `HalfOpened` : Partiellement ouvert
  - `Opened` : Complètement ouvert
  - `Locked` : Verrouillé
- Propriétés :
  - `CurrentState` : État actuel
  - `Progress` : Progression d'ouverture (0-1)
  - `rb` : Rigidbody pour la physique
- Méthodes protégées :
  - `UpdateDriver(float)` : Mise à jour de la progression
  - `Lock()` : Verrouille l'objet
  - `Unlock()` : Déverrouille l'objet

**HingeOpenable**
- Objet s'ouvrant avec rotation (portes, trappes)
- Utilise un `HingeJoint`
- Propriétés :
  - `autoOpen` : Ouverture automatique
  - `isLocked` : État de verrouillage
- Calcul automatique de la progression basé sur l'angle

**SlideOpenable**
- Objet s'ouvrant par glissement (tiroirs)
- Utilise un `ConfigurableJoint`
- Propriétés :
  - `isLocked` : État de verrouillage
- Calcul automatique de la progression basé sur la position Z

---

### 🔧 Système d'Outils (Tools)

Outils interactifs activables par gâchette.

#### Interface

**ITriggerTool**
- Interface pour les outils activables
- Méthodes :
  - `OnTriggerValue(float)` : Valeur analogique de la gâchette
  - `OnTriggerPressed()` : Gâchette pressée
  - `OnTriggerReleased()` : Gâchette relâchée

#### Implémentations

**FlashLightTool**
- Lampe torche interactive
- Modes :
  - Toggle : Allumage/extinction au clic
  - Hold : Allumé tant que pressé
- Propriétés :
  - `glassMaterial` : Matériau du verre (avec émission)
  - `isToggle` : Mode toggle activé
- Gestion automatique de l'émission du matériau

**CameraTool**
- Appareil photo virtuel
- Fonctionnalités :
  - Capture de screenshots via RenderTexture
  - Génération de photos physiques (prefabs)
  - Animation d'éjection des photos
  - Désactivation temporaire du grab pendant l'éjection
- Propriétés :
  - `renderTexture` : Texture de rendu de la caméra
  - `pictureOut` : Point de sortie des photos
  - `picturePrefab` : Prefab de la photo
  - `_ejectionDistance` : Distance d'éjection
  - `_ejectionDuration` : Durée de l'animation

---

### 🐛 Utilitaires de Debug (Utils/Debug)

Système de logging visuel pour le débogage en VR.

#### Classes principales

**DebugLoggerController**
- Affichage des logs Unity dans un canvas 3D
- Propriétés :
  - `root` : Transform conteneur des logs
  - `prefab` : Prefab pour chaque entrée de log
  - `maxEntries` : Nombre maximum d'entrées (défaut: 25)
- Fonctionnalités :
  - Pré-instanciation des entrées de log
  - Système circulaire (réutilisation des entrées)
  - Capture automatique des logs Unity
  - Affichage coloré selon le type (Info, Warning, Error)

**DebugLogItem**
- Représente une entrée de log visuelle
- Affichage du message, type et stacktrace

**IDebuggerLogger** (Interface)
- Interface pour les systèmes de logging personnalisés
- Méthode :
  - `ToggleDebugger(bool)` : Active/désactive le debugger

---

## 📦 Samples

Ce package inclut des exemples prêts à l'emploi pour démarrer rapidement.

### Tool Sample

**Contenu :** Prefabs d'outils interactifs configurés et prêts à utiliser

**Comment importer :**
1. Ouvrir le Package Manager
2. Sélectionner "Louis - XR Core"
3. Développer la section "Samples"
4. Cliquer sur "Import" pour le sample "Tool"

**Prefabs inclus :**
- **FlashLight.prefab** : Lampe torche interactive
  - Mode Toggle ou Hold
  - Émission de matériau automatique
  - Lumière configurable

- **Camera.prefab** : Appareil photo virtuel
  - Capture via RenderTexture
  - Génération de photos physiques
  - Animation d'éjection

**Utilisation :**
1. Glisser un prefab dans votre scène
2. Pour fonctionner en VR, connecter avec `XRTriggerToolHandler` (disponible dans `com.louis.xr.interactions`)
3. Les outils implémentent l'interface `ITriggerTool`

---

## Structure du Package

```
com.louis.xr.core/
├── Runtime/
│   ├── Inventory/         # Système d'inventaire
│   ├── Keyboard/          # Clavier virtuel
│   ├── Openable/          # Objets ouvrables
│   ├── Tools/             # Outils interactifs
│   └── Utils/
│       └── Debug/         # Utilitaires de débogage
├── Editor/
│   └── Inventory/         # Éditeurs custom
├── Documentation/
└── Sample/                # Exemples d'utilisation
```

## Dépendances

Aucune dépendance externe requise.

## Utilisation

### Exemple : Créer un système d'inventaire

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

### Exemple : Utiliser un outil

```csharp
using Louis.Core.Tools;

public class ToolExample : MonoBehaviour, ITriggerTool
{
    public void OnTriggerPressed()
    {
        Debug.Log("Outil activé!");
    }
    
    public void OnTriggerReleased()
    {
        Debug.Log("Outil désactivé!");
    }
    
    public void OnTriggerValue(float value)
    {
        // Valeur analogique entre 0 et 1
    }
}
```

## License

MIT

## Auteur

Louis

## Changelog

Voir [CHANGELOG.md](CHANGELOG.md)