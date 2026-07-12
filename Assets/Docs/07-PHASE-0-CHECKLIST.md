# 07 — Checklist de Fase 0 (Setup Inmediato)

> **Esta es la primera tarea al desactivar plan mode.**

Ejecutar en este orden estricto:

## 📦 Paquetes (manifest.json)

- [ ] Agregar `"com.unity.netcode.gameobjects": "2.x.x"`
- [ ] Agregar `"com.unity.cinemachine": "3.x.x"`
- [ ] Agregar `"com.unity.collections": "1.x.x"`
- [ ] Confirmar que Unity carga sin errores

## 📂 Estructura de carpetas

- [ ] `Assets/Scripts/Domain/`
- [ ] `Assets/Scripts/Application/`
- [ ] `Assets/Scripts/Infrastructure/`
- [ ] `Assets/Scripts/Presentation/Wireup/`
- [ ] `Assets/Scripts/Presentation/UI/`
- [ ] `Assets/Scripts/Editor/`
- [ ] `Assets/Docs/` ← esta carpeta ya existe con los .md
- [ ] `Assets/Scenes/`
- [ ] `Assets/ScriptableObjects/Cards/`
- [ ] `Assets/Prefabs/Units/`
- [ ] `Assets/Prefabs/Structures/`
- [ ] `Assets/Prefabs/Towers/`
- [ ] `Assets/Prefabs/UI/`
- [ ] `Assets/Prefabs/VFX/`
- [ ] `Assets/Sprites/`
- [ ] `Assets/Animations/`
- [ ] `Assets/Audio/`

## ⚙️ Assembly Definitions (.asmdef)

- [ ] `Assets/Scripts/Domain/ClashTico.Domain.asmdef`
  - Sin referencias externas
- [ ] `Assets/Scripts/Application/ClashTico.Application.asmdef`
  - Referencia: ClashTico.Domain
- [ ] `Assets/Scripts/Infrastructure/ClashTico.Infrastructure.asmdef`
  - Referencias: ClashTico.Domain, ClashTico.Application
  - Tambien paquetes: NGO, Collections
- [ ] `Assets/Scripts/Presentation/ClashTico.Presentation.asmdef`
  - Referencias: todas las anteriores
  - También paquetes: NGO, Cinemachine, InputSystem
- [ ] `Assets/Scripts/Editor/ClashTico.Editor.asmdef`
  - Incluye solo en plataforma Editor
  - Referencia: todas las anteriores
  - Define editor

## 📝 Scripts base en Domain

- [ ] `Assets/Scripts/Domain/Entities/Card.cs`
- [ ] `Assets/Scripts/Domain/Entities/Unit.cs`
- [ ] `Assets/Scripts/Domain/Entities/Tower.cs`
- [ ] `Assets/Scripts/Domain/Entities/Player.cs`
- [ ] `Assets/Scripts/Domain/ValueObjects/ElixirAmount.cs`
- [ ] `Assets/Scripts/Domain/ValueObjects/TilePosition.cs`
- [ ] `Assets/Scripts/Domain/ValueObjects/Damage.cs`
- [ ] `Assets/Scripts/Domain/Enums/CardType.cs`
- [ ] `Assets/Scripts/Domain/Enums/PlayerSide.cs`
- [ ] `Assets/Scripts/Domain/Enums/GamePhase.cs`
- [ ] `Assets/Scripts/Domain/DomainServices/CardLookupService.cs`
- [ ] `Assets/Scripts/Domain/DomainServices/DeckValidationService.cs`
- [ ] `Assets/Scripts/Domain/DomainEvents/UnitSpawnedEvent.cs`
- [ ] `Assets/Scripts/Domain/DomainEvents/UnitDiedEvent.cs`
- [ ] `Assets/Scripts/Domain/DomainEvents/TowerDestroyedEvent.cs`
- [ ] `Assets/Scripts/Domain/Repositories/ICardRepository.cs`
- [ ] `Assets/Scripts/Domain/Repositories/IDeckRepository.cs`

## 📝 Scripts base en Application

- [ ] `Assets/Scripts/Application/UseCases/DeployCardUseCase.cs`
- [ ] `Assets/Scripts/Application/UseCases/ResolveAttackUseCase.cs`
- [ ] `Assets/Scripts/Application/UseCases/TickMatchStateUseCase.cs`
- [ ] `Assets/Scripts/Application/UseCases/BuildDeckUseCase.cs`
- [ ] `Assets/Scripts/Application/UseCases/ValidateDeckUseCase.cs`
- [ ] `Assets/Scripts/Application/Services/INetworkSession.cs`
- [ ] `Assets/Scripts/Application/Services/IInputService.cs`
- [ ] `Assets/Scripts/Application/Services/ITimeProvider.cs`
- [ ] `Assets/Scripts/Application/Services/IUINavigationService.cs`
- [ ] `Assets/Scripts/Application/Services/IPlayerProgressRepository.cs`

## 📝 CardSO en Infrastructure (que referencia Domain)

- [ ] `Assets/Scripts/Infrastructure/CardSO/CardSO.cs`
- [ ] `Assets/Scripts/Infrastructure/CardSO/UnitCardSO.cs`
- [ ] `Assets/Scripts/Infrastructure/CardSO/StructureCardSO.cs`
- [ ] `Assets/Scripts/Infrastructure/CardSO/SpellCardSO.cs`

## 📝 Persistence en Infrastructure

- [ ] `Assets/Scripts/Infrastructure/Persistence/JsonFileDeckRepository.cs`
- [ ] `Assets/Scripts/Infrastructure/Persistence/JsonFilePlayerProgressRepository.cs`

## 📝 Composition Root en Presentation

- [ ] `Assets/Scripts/Presentation/Wireup/GameCompositionRoot.cs`
- [ ] `Assets/Scripts/Presentation/Wireup/GameContext.cs`

## 📝 Editor helpers

- [ ] `Assets/Scripts/Editor/CardCreatorWindow.cs` (Create menu)

## 🖼️ 12 Card .asset files

Crear en `Assets/ScriptableObjects/Cards/`:

- [ ] `01_LaLlorona.asset` (UnitCardSO)
- [ ] `02_LaCegua.asset` (UnitCardSO)
- [ ] `03_ElCadejo.asset` (UnitCardSO)
- [ ] `04_ElPisiuicas.asset` (UnitCardSO)
- [ ] `05_ElDuende.asset` (UnitCardSO)
- [ ] `06_LaMona.asset` (UnitCardSO)
- [ ] `07_LaMuerte.asset` (UnitCardSO)
- [ ] `08_LaCarreta.asset` (StructureCardSO)
- [ ] `09_LaTulevieja.asset` (UnitCardSO)
- [ ] `10_ElJinete.asset` (UnitCardSO)
- [ ] `11_ElMalacrianza.asset` (UnitCardSO)
- [ ] `12_LaBruja.asset` (UnitCardSO)

Cada uno con stats **placeholders tentativos** (se ajustan en Fase 3).

## 🎬 Escenas

- [ ] `Assets/Scenes/Bootstrap.unity`
- [ ] `Assets/Scenes/MainShell.unity`
- [ ] `Assets/Scenes/Arena_01.unity`

## ⚙️ Configuración

- [ ] `Assets/Settings/InputSystem_Actions.inputactions`
  - Acciones: Click, Drag, PanCamera, ZoomCamera
- [ ] `ProjectSettings/`
  - Confirmar URP activo
  - Input System activo
- [ ] Agregar Bootstrap.unity a Build Settings (scene 0)

## 🪝 Git

- [ ] `git init` en `/home/pocho/Projects/Clash Tico`
- [ ] Copiar `.gitignore` Unity estándar
- [ ] Primer commit:
  ```bash
  git add .
  git commit -m "chore: initial project setup with clean architecture"
  ```

## ✅ Verificación final Fase 0

- [ ] Proyecto compila sin errores ni warnings
- [ ] Tests vacíos pasan (placeholder)
- [ ] Assets 12 cartas visibles en Project window
- [ ] Escena Bootstrap se puede abrir sin errores
- [ ] git log muestra el commit inicial

---

## 🚦 Listo para Fase 1

Cuando todo lo de arriba esté ✅, puedes empezar Fase 1
(La Llorona que se mueve y ataca).
