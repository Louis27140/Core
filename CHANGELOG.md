# Changelog
All notable changes to this package will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/).

## [Unreleased]

### Fixed
- Suppression du warning lors de la non-sélection du contexte "Default" dans InputContextMaskDrawer

## [0.0.1] - 2026-01-XX

### Added
- **Input System**: Nouveau système d'input complet avec gestion de contextes et priorités
  - `InputDefinition` (Float, Vector2, Bool)
  - `InputContextSettings` pour la configuration des contextes
  - `InputPriority` pour la gestion des conflits
  - Editor: `InputDefinitionDrawer` avec dropdown de sélection d'inputs
  - Editor: `InputContextMaskDrawer` pour la sélection de contextes
  - Editor: `InputContextDebugWindow` pour le debug des contextes
- **Inventory System**: Système de gestion d'inventaire
- **Core Package**: Structure de base pour le package XR core
- **Core Functionalities**: 
  - Interactions XR
  - Gestion des inputs
  - Outils de débogage
  - Scripts utilitaires
- **Keyboard Support**: Outils pour le clavier
- **Openable System**: Système d'objets ouvrants
- **Camera Tools**: Outils pour la gestion de caméra
- **Documentation**: Ajout de documentation complète
  - Input.md - Guide du système d'input
  - Debug.md - Outils de débogage
  - Inventory.md - Système d'inventaire
  - Keyboard.md - Support clavier
  - Openable.md - Objets ouvrants
  - Tools.md - Système d'outils

### Changed
- Mise à jour du README.md
