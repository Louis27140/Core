# Louis - XR Core

Package Unity fournissant les fonctionnalités de base pour des expériences XR. Ce package contient des systèmes réutilisables et indépendants.

## Version

**0.1.0**

## Prérequis

- Unity 2022.3 ou supérieur
- Aucune dépendance externe

## Installation

1. Ouvrir le Package Manager dans Unity
2. Sélectionner "Add package from disk..."
3. Naviguer vers le fichier `package.json` de ce package

## 📚 Systèmes disponibles

| Système | Description | Documentation |
|---------|-------------|---------------|
| 📦 **Inventory** | Gestion d'items avec ScriptableObjects, compteurs et events | [📖 Documentation](Documentation/Inventory.md) |
| ⌨️ **Keyboard** | Clavier virtuel interactif avec layouts personnalisables | [📖 Documentation](Documentation/Keyboard.md) |
| 🚪 **Openable** | Portes et tiroirs avec physique réaliste (HingeJoint, ConfigurableJoint) | [📖 Documentation](Documentation/Openable.md) |
| 🔧 **Tools** | Interface `ITriggerTool` pour outils VR (lampe, appareil photo) | [📖 Documentation](Documentation/Tools.md) |
| 🐛 **Debug** | Logging visuel in-VR pour le débogage | [📖 Documentation](Documentation/Debug.md) |
| 🎮 **Input** | Abstraction d'input avec priorités et contextes | [📖 Documentation](Documentation/Input.md) |


## 🏗️ Structure du Package

```
com.louis.xr.core/
├── Runtime/
│   ├── Inventory/         # Système d'inventaire
│   ├── Keyboard/          # Clavier virtuel
│   ├── Openable/          # Objets ouvrables
│   ├── Tools/             # Outils interactifs
│   ├── Input/             # Abstraction d'input
│   └── Utils/
│       └── Debug/         # Utilitaires de débogage
├── Editor/
│   └── Inventory/         # Éditeurs custom
├── Documentation/         # Documentation détaillée
│   ├── Inventory.md
│   ├── Keyboard.md
│   ├── Openable.md
│   ├── Tools.md
│   ├── Debug.md
│   └── Input.md
└── Samples~/              # Exemples d'utilisation
```

## 📦 Samples

| Sample | Contenu |
|--------|---------|
| **Tools** | Prefabs FlashLight et Camera prêts à l'emploi |

**Pour importer :** Package Manager → Louis - XR Core → Samples → Import

## 🔗 Intégration avec XR

Ce package est conçu pour être **standalone** mais s'intègre parfaitement avec le package **[com.louis.xr.interactions](../com.louis.xr.interactions/README.md)** qui fournit :
- `XRTriggerToolHandler` pour connecter les `ITriggerTool` aux contrôleurs VR
- `InventoryShelfSlot` pour l'inventaire en VR avec sockets XR
- `XRKeyboardManager` pour le clavier virtuel positionné en VR
- `XRDebugLogger` pour activer le debugger via boutons VR
- `XRInputRouter` qui implémente `IInputSource`

## 📖 Namespaces

| Namespace | Contenu |
|-----------|---------|
| `Louis.Core.Inventory` | Système d'inventaire |
| `Louis.Core.Keyboard` | Clavier virtuel |
| `Louis.Core.Openable` | Objets ouvrables |
| `Louis.Core.Tools` | Interface ITriggerTool et implémentations |
| `Louis.Core.Input` | Abstraction d'input |
| `Louis.Core.Utils.Debug` | Utilitaires de debug |

## License

MIT

## Auteur

Louis

## Changelog

Voir [CHANGELOG.md](CHANGELOG.md)