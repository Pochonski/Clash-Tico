# 03 — Arquitectura (Clean Architecture + UI)

## Stack

| Capa | Lenguaje | Dependencias |
|------|----------|--------------|
| Domain | C# puro | (ninguna) |
| Application | C# puro | Domain |
| Infrastructure | C# (Unity) | Domain, Application |
| Presentation | C# (Unity) | Domain, Application, Infrastructure |
| Editor | C# (Unity Editor) | Todas |
| Tests | C# xUnit/NUnit | Domain, Application |

## Dependencias (reglas duras, configuradas en .asmdef)

```
Domain            → (nada)
Application       → Domain
Infrastructure    → Domain, Application
Presentation      → Domain, Application, Infrastructure
Tests.Domain      → Domain
Tests.Application → Application
Editor            → todas (solo en Editor)
```

⚠️ Unity falla la compilación si violas esta regla. Es la protección.

## Estructura de carpetas

```
Assets/
├── Scripts/
│   ├── Domain/                  ← asmdef Domain
│   ├── Application/             ← asmdef Application
│   ├── Infrastructure/          ← asmdef Infrastructure
│   ├── Presentation/
│   │   ├── Wireup/              ← Composition Root
│   │   ├── UI/                  ← Pantallas + navegación
│   │   └── Scenes/              ← Bootstrap, MainMenu, ...
│   └── Editor/                  ← asmdef Editor
├── Docs/                        ← este directorio
├── Scenes/
│   ├── Bootstrap.unity          ← Única escena en BuildSettings
│   ├── MainMenu.unity           ← Pantalla inicio
│   ├── Collection.unity         ← Galería de cartas (escena opcional, se carga aditiva)
│   ├── DeckBuilder.unity        ← Editor de mazos (escena opcional)
│   └── Arena_01.unity           ← Escenario de batalla
├── ScriptableObjects/
│   ├── Cards/                   ← 12 .asset CardSO
│   └── Decks/                   ← (no, los mazos se persisten en JSON)
├── Prefabs/
│   ├── Units/
│   ├── Structures/
│   ├── Towers/
│   ├── UI/                      ← Prefabs de pantallas
│   └── VFX/
├── Sprites/
├── Animations/
├── Audio/
└── Settings/                    ← URP, Input System, etc.
```

## Capas explicadas

### Domain (C# puro)
- **Entities**: `Card`, `Unit`, `Tower`, `Player`, `GameState`, `Match`, `Elixir`, `Deck`
- **Value Objects**: `ElixirAmount`, `Damage`, `Range`, `TilePosition`
- **Enums**: `CardType`, `PlayerSide`, `GamePhase`, `TowerType`
- **DomainServices**: `CardLookupService`, `DeckValidationService`, `MatchSetupService`
- **DomainEvents**: `UnitSpawned`, `UnitDied`, `TowerDestroyed`, `CardDeployed`, `DeckBuilt`
- **Repositories (interfaces)**: `ICardRepository`, `IDeckRepository`, `IPlayerRepository`
- Cero referencias a UnityEngine, Netcode, etc.

### Application (C# puro)
- **UseCases**:
  - `BuildDeckUseCase`
  - `ValidateDeckUseCase`
  - `DeployCardUseCase`
  - `ResolveAttackUseCase`
  - `TickMatchStateUseCase` (regenera elixir)
  - `EndMatchUseCase`
  - `StartMultiplayerMatchUseCase`
  - `JoinMultiplayerMatchUseCase`
- **Services (interfaces, no implementaciones)**:
  - `INetworkSession`
  - `IInputService`
  - `ITimeProvider`
  - `IUnitSpawner`
  - `IProjectileLauncher`
  - `IPlayerProgressRepository`

### Infrastructure (Unity-aware)
- **Persistence**: `JsonFileDeckRepository`, `PlayerPrefsPlayerProgressRepository`
- **Networking**: `NetcodeNetworkSession`, RPC adapters
- **Input**: `UnityInputService` (adapta New Input System)
- **Time**: `UnityTimeProvider`
- **MonoBehaviours**:
  - `UnitController : NetworkBehaviour` — delgado, lee NetworkVariables
  - `StructureController : NetworkBehaviour` — para La Carreta
  - `TowerController : NetworkBehaviour`
  - `CardHandController : MonoBehaviour` — UI controller
- **Factories**: instancian prefabs y los conectan al Domain

### Presentation (UI y composición)
- **Composition Root** (`GameCompositionRoot.cs`):
  - Único lugar donde se ensambla el grafo de dependencias
  - Se llama desde Bootstrap
- **UI**: pantallas, navegación, NavBar
- **Scenes**: configuración de las escenas

### Editor
- Custom Inspectors para `CardSO`, `DeckData`
- Generador: "Crear 12 .asset CardSO desde CardDefinition"
- Validador de mazos
- Solo se compila en Editor, no en runtime

## 🖥️ Arquitectura de pantallas (UI Flow)

Inspirada en Clash Royale. Patrón **navbar inferior persistente** con tabs.

### Modelo de navegación

```
[App]
  ├─ PantallaDeCarga (logo + barra)
  │     ↓ (auto al cargar todo)
  └─ PantallaPrincipal (Single Scene + UI overlay)
       ├─ Inicio (default)
       ├─ Mazos
       ├─ Tienda
       ├─ Batalla
       └─ Configuración
```

### Reglas de arquitectura UI

1. **Una sola escena "UI Shell" persistente** (`MainShell.unity`)
2. **Pantallas cargan aditivamente** (no destruidas, solo ocultas)
3. **NavBar inferior** siempre visible excepto en:
   - PantallaDeCarga
   - PantallaDeBatalla (la barra desaparece durante partida)
4. **Transición** entre pantallas usa patrón `ShowScreen(screenName)` con animación
5. **Cada pantalla** es un prefab dentro de `Assets/Prefabs/UI/`

### Pantallas a implementar (Fase 6)

#### 1. `LoadingScreen`
- Logo del juego
- Spinner
- Mensaje "Cargando folklore tico..."
- Tips rotativos (cada 3s cambia tip)
- Auto-transición a `MainShell` cuando arranca

#### 2. `MainShell` (escena persistente)
- Contiene el NavBar y el `ScreenContainer`
- Carga la primera pantalla (`HomeScreen`)

#### 3. `HomeScreen` (Inicio)
- Avatar del jugador
- Botón grande "¡BATALLA!"
- Estadísticas rápidas (victorias, derrotas, mazo principal)
- Accesos directos: "Editar mazo", "Ver colección"
- Event ticker (noticias)

#### 4. `DeckBuilderScreen` (Mazos)
- Lista de mazos guardados (cards 1-N)
- Cada card muestra: nombre del mazo, 8 cartas visualmente
- Botón "+ Crear nuevo mazo"
- Click en un mazo → edita ese mazo

#### 5. `DeckEditScreen` (Editor de mazo)
- 12 cartas disponibles a la izquierda
- 8 slots del mazo a la derecha
- Drag & drop entre ambas
- Validación visual (mínimo 1 win cond, etc.)
- Botón "Guardar mazo"

#### 6. `CollectionScreen`
- Galería de las 12 cartas
- Cada carta con: arte, lore corto, stats, costo
- Filtros: por elixir, por rol

#### 7. `BattleLobbyScreen` (Tienda de Batalla)
- Elegir mazo
- Botón "Buscar partida" (NGO match)
- Botón "Crear partida (Host)"
- Estado: "Buscando..." / "Encontrado"
- IP del Host si invita a amigo

#### 8. `BattleScreen` (Partida en sí)
- HUD de batalla
- Oculta el navbar
- Al terminar: muestra `MatchResultModal`

#### 9. `MatchResultModal` (modal sobre BattleScreen)
- Victoria / Derrota / Empate
- Recompensas obtenidas
- Botón "Salir al inicio"

#### 10. `ShopScreen` (Tienda)
- Por ahora: vacía o "Próximamente"
- Estructura lista para futuras expansiones
- (NO decidimos monetización aún)

#### 11. `SettingsScreen` (Configuración)
- Volumen: música / SFX
- Idioma (es por defecto)
- Logout
- Créditos

### Implementación técnica de navegación

```csharp
// Interfaz en Application/Services
public interface IUINavigationService
{
    void ShowScreen(string screenName);
    void ShowModal(string modalName);
    void HideModal();
}

// Implementación en Infrastructure/UI
public class UIService : IUINavigationService
{
    private Dictionary<string, GameObject> screens = new();
    // implementación con ScreenController
}
```

### Eventos de UI

- `OnScreenShown(screenName)`: para analytics o lógica
- `OnScreenHidden(screenName)`
- `OnModalRequested`

## 🧪 Tests

- **Domain.Tests**: tests unitarios de reglas sin Unity
- **Application.Tests**: tests de Use Cases con mocks de interfaces
- **NO** tests de Presentation o Infrastructure (UI es Unity-coupled)

## 📐 Patrones aplicados

- **Strategy**: cada unidad tiene su comportamiento de combate (interface `ICombatBehavior`)
- **State**: flujo de partida (Setup → Torment → Playing → Overtime → Result)
- **Factory**: spawns de unidades
- **Observer**: DomainEvents para reacciones desacopladas
- **Command**: para acciones del jugador (DeployCardCommand, etc.)
- **Repository**: persistencia abstracta

## ⚙️ Composition Root (manual)

```csharp
public static class GameCompositionRoot
{
    public static GameContext Build()
    {
        // Adaptadores Unity
        ITimeProvider time = new UnityTimeProvider();
        IInputService input = new UnityInputService();
        INetworkSession net = new NetcodeNetworkSession();
        IDeckRepository deckRepo = new JsonFileDeckRepository();

        // Servicios de dominio
        var cardLookup = new CardLookupService(cardRepo);
        var deckValidator = new DeckValidationService();

        // Use cases
        var deployCard = new DeployCardUseCase(cardLookup, deckRepo);
        var resolveAttack = new ResolveAttackUseCase();
        // ...

        return new GameContext(deployCard, resolveAttack, /* ... */);
    }
}
```

> Si más adelante quieres VContainer o Zenject, se integra sin tocar
> Domain/Application.
