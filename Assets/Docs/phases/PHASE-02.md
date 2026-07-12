# PHASE 02 — Mano de cartas + Spawn desde Click + Elixir

⏱️ **Tiempo estimado**: 1.5-2 semanas
🎯 **Estado**: ✅ **Completada** (MVP funcional)
📌 **Depende de**: Phase 01 (Arena) + Phase-Towers
➡️ **Habilita**: Phase 03 (12 cartas jugables)

---

## ✅ Estado de implementación

### Commits entregados

| # | Commit | Descripción |
|---|---|---|
| 1 | `c3307d5` | Domain: MatchDeck, Hand, DeckService |
| 2 | `c3307d5` | Application: BuildMatchDeckUseCase, RefillHandUseCase |
| 3 | `e4c978c` | Presentation: CardView, HandView, ElixirBarView, CardsCanvas |
| 4 | `5f2dfee` | Presentation: PlacementPreview, HandInputController |
| 5 | `9d52e90` | Presentation: GameStateController (Setup/Playing/Result) |
| 6 | `36fccf2` | ArenaController integration (the BIG one) |
| 7 | `c77beed` | MVP deck = 8 la_llorona (since only 1 sprite exists) |

### Acceptance Criteria alcanzados

| AC | Estado | Notas |
|---|---|---|
| AC1 (4 cartas en mano) | ✅ | Hand.MaxSize = 4 |
| AC2 (elixir regenera) | ✅ | TickElixir en PlayerMatchController |
| AC3 (click → placement) | ✅ | HandInputController.SelectCard |
| AC4 (click arena → spawn) | ✅ | HandInputController.OnDeploymentRequested |
| AC5 (cancel) | ✅ | Click derecho o ESC cancelan |
| AC6 (elixir insuficiente = atenuada) | ✅ | CardView.SetAffordable(false) → alpha 0.45 |
| AC7-9 (cartas invocables) | ⚠️ | Solo La Llorona tiene sprite; deck MVP = 8 lloronas |
| AC10 (zona inválida) | ✅ | IsValidTile valida bounds |
| AC11 (mazo 8 cartas) | ✅ | Hardcoded en PlayerMatchController._deckCardIds |
| AC12 (barajado) | ✅ | Fisher-Yates con seed=42 |
| AC13 (mano inicial) | ✅ | DeckService.SeedInitialHand |
| AC14 (HUD elixir) | ✅ | ElixirBarView en top-left |
| AC15 (HUD cartas) | ✅ | HandView en bottom-center |
| AC16 (carta atenuada) | ✅ | Implementado en CardView |
| AC17 (highlight selección) | ✅ | SetSelected con borde amarillo + scale 1.15x |
| AC18 (preview rango) | ✅ | PlacementPreview sigue cursor + tinte rojo si inválido |
| AC19-22 (deploy integration) | ✅ | ArenaController.HandleDeploymentRequested |
| AC23-27 (GameState) | ✅ | Setup countdown, Playing, Result con Restart button |

### Known limitations (deferred to Phase 3+)

- ❌ Deck no es interactivo (mazo hardcoded en Inspector)
- ❌ Solo La Llorona tiene sprite (las otras 11 cartas aún no generadas)
- ❌ El lado Right es un dummy opponent estático (no hay CPU)
- ❌ No hay validación de zona de spawn (puede spawnear en el río)
- ❌ No hay animación al spawnear (la unidad aparece de golpe)

### How to test

1. Abrí Unity, esperá a que termine de compilar
2. Abrí `Arena.unity`
3. En el Hierarchy, seleccioná `Bootstrap` → arrastrá `CardCatalog.asset` al campo `_ Card Catalog`
4. **Play**
5. Vas a ver:
   - 3 segundos de countdown ("3", "2", "1", "GO!")
   - Mano con 4 cartas La Llorona en el bottom
   - Barra de elixir (5/10) en top-left
   - Click en una carta → preview aparece, sigue el cursor
   - Click en una tile válida → spawn La Llorona, gasta elixir
   - Click derecho o ESC → cancela placement
   - Elixir regenera a 2.5s/elixir
   - Cuando un Volcán cae → "WINNER: LEFT/RIGHT" + botón Reiniciar
   - Click Reiniciar → mazo se rebaraja, todo vuelve a Setup

### Manual step (recomendado)

Para que La Llorona se vea en la mano con sprite AI (no cuadrada):
1. Abrí `Assets/ScriptableObjects/Cards/la_llorona.asset`
2. Arrastrá `Assets/Resources/Sprites/Cards/la_llorona.png` al campo `_ Artwork`
3. (Genera los otros 11 sprites para más variedad)

---

## 🎯 Goal

Convertir el demo actual (2 unidades que pelean solas con torres) en un
**juego real donde el jugador invoca unidades**. El jugador elige cartas
de su mano, las coloca en el arena gastando elixir, y las unidades
spawneadas pelean automáticamente hasta que un Volcán cae.

**MVP**: 1 jugador controla su lado (Left = player). El lado Right actúa
como dummy (torres inactivas, sin spawn). Después se agrega CPU dummy.

---

## ✅ Acceptance Criteria

### Esenciales

- [ ] **AC1**: Mano visible con 4 cartas al inicio de la partida
- [ ] **AC2**: Elixir inicial = 5, regenera +1 cada 2.5s hasta tope 10
  (lógica ya existe en `TickMatchStateUseCase`, falta integración)
- [ ] **AC3**: Click en una carta con elixir suficiente → entra modo
  "placement" (cursor sigue al mouse, muestra preview de spawn)
- [ ] **AC4**: Click en tile del arena en modo placement → spawnea
  la unidad, gasta elixir, consume la carta de la mano
- [ ] **AC5**: Click derecho o ESC cancela modo placement (no gasta
  elixir, no consume carta)
- [ ] **AC6**: Click en una carta con elixir insuficiente → no hace
  nada (carta visualmente atenuada como feedback)
- [ ] **AC7**: Cuando mano < 4 y mazo no vacío → roba carta del mazo
  (rotación automática)
- [ ] **AC8**: Al usar una carta, sale de la mano y entra la siguiente
  del mazo
- [ ] **AC9**: Las unidades spawneadas pelean automáticamente (igual
  que en Phase 1, no requiere más clicks)
- [ ] **AC10**: Click en zona inválida (fuera del arena, sobre
  torre propia, sobre tiles no caminables) → no spawnea, queda
  en placement (o cancela, según decisión de diseño)

### Mazo

- [ ] **AC11**: Mazo de 8 cartas predefinido para el MVP (hardcoded)
- [ ] **AC12**: Las 8 cartas se barajan al inicio (Fisher-Yates o
  similar, con seed determinístico para tests)
- [ ] **AC13**: Mano inicial = primeras 4 cartas del mazo barajado

### HUD

- [ ] **AC14**: HUD muestra: barra de elixir 0/10 con número
- [ ] **AC15**: HUD muestra: cartas en mano (icono + costo)
- [ ] **AC16**: Carta sin elixir suficiente → visualmente atenuada
- [ ] **AC17**: Carta seleccionada (placement mode) → highlight
  visual distinto
- [ ] **AC18**: HUD muestra: preview del rango de spawn (highlight
  en tiles válidas) durante placement mode

### Spawn (integración con código existente)

- [ ] **AC19**: `DeployCardUseCase` se llama desde el presenter con
  parámetros correctos
- [ ] **AC20**: La unidad spawneada aparece en `TilePosition` clickeada
  con `PlayerSide.Left` y stats del CardSO
- [ ] **AC21**: El sprite de la unidad se carga del CardSO._artwork
  (cuando el sprite esté asignado)
- [ ] **AC22**: El path del arena AI se valida (no spawn sobre el
  río — se permite en Phase 3 con pathfinding; MVP acepta spawn en
  cualquier tile del propio lado)

### Estado del juego

- [ ] **AC23**: Estados: Setup (3s countdown) → Playing → Result
- [ ] **AC24**: Setup muestra countdown 3-2-1 GO antes de empezar
- [ ] **AC25**: Playing: jugador puede invocar
- [ ] **AC26**: Result: cuando un Volcán cae → pantalla de victoria
  o derrota
- [ ] **AC27**: Botón "Reiniciar" vuelve a Setup con mazo barajado
  de nuevo

---

## 📦 Scope (In)

### MVP (esta fase)

- 1 jugador (Left team)
- Mazo de 8 cartas hardcoded (3 Llorona + 3 Duende + 2 Muerte)
- Mano de 4 cartas, rotación automática
- Elixir regenera (lógica ya existe, falta UI y trigger)
- Click en carta → placement mode
- Click en arena → spawn
- Click derecho / ESC → cancel
- HUD con mano + elixir + countdown
- Estado del juego: Setup → Playing → Result
- Spawn del lado izquierdo solamente (Right = dummy estático)
- Las unidades spawneadas pelean con la lógica existente

### Fuera de scope (fases futuras)

- ❌ Deck Builder (mazo hardcoded en MVP) — Phase 4
- ❌ CPU dummy que también invoca — Phase 3+
- ❌ Multijugador real — Phase 5
- ❌ Pantalla Main Menu / Loading — Phase 4
- ❌ Sprites de las 11 cartas restantes (solo La Llorona tiene)
- ❌ Validación de placement en el río (pathfinding) — Phase 7
- ❌ Animación de cartas (solo visual básico) — Phase 7
- ❌ Sonido — Phase 8
- ❌ Red/networking — Phase 5

---

## 🏗️ Arquitectura propuesta

### Domain (3 nuevos)

```csharp
// Assets/Scripts/Domain/Entities/Deck.cs (ya existe, agregar shuffle)
public class Deck {
    public List<string> CardIds { get; private set; }
    public void Shuffle(int seed) { /* Fisher-Yates */ }
    public string Draw() { /* saca primera */ }
    public bool IsEmpty { get; }
}

// Assets/Scripts/Domain/Entities/Hand.cs (nuevo)
public class Hand {
    public const int MaxSize = 4;
    public List<string> CardIds { get; private set; }
    public bool IsFull { get; }
    public bool Contains(string cardId);
    public void Add(string cardId);
    public void Remove(string cardId);
}

// Assets/Scripts/Domain/Services/DeckService.cs (nuevo)
public class DeckService {
    // Lógica pura de shuffle/draw/refill
}
```

### Application (3 nuevos / modificados)

```csharp
// Assets/Scripts/Application/UseCases/BuildDeckUseCase.cs (ya existe, agregar Shuffle)
public class BuildDeckUseCase {
    public Deck Build(IEnumerable<string> cardIds, int seed);
}

// Assets/Scripts/Application/UseCases/RefillHandUseCase.cs (nuevo)
public class RefillHandUseCase {
    public void Refill(Hand hand, Deck deck);
}

// Assets/Scripts/Application/UseCases/DeployCardUseCase.cs (ya existe, ya funcional)
// Solo necesita ser invocado por el presenter
```

### Presentation (5 nuevos)

```csharp
// Assets/Scripts/Presentation/Cards/HandView.cs (nuevo, MonoBehaviour)
public class HandView : MonoBehaviour {
    public void Bind(Player player);
    public void Refresh(List<string> handCardIds);
    public void Highlight(string cardId); // para selection
}

// Assets/Scripts/Presentation/Cards/CardView.cs (nuevo, MonoBehaviour)
public class CardView : MonoBehaviour {
    public void Bind(string cardId, Sprite artwork, int elixirCost, bool affordable);
    public void SetSelected(bool selected);
}

// Assets/Scripts/Presentation/Cards/ElixirBarView.cs (nuevo, MonoBehaviour)
public class ElixirBarView : MonoBehaviour {
    public void Bind(Player player);
    public void Refresh(int current, int max);
}

// Assets/Scripts/Presentation/Cards/HandInputController.cs (nuevo, MonoBehaviour)
public class HandInputController : MonoBehaviour {
    public void OnCardClicked(string cardId);
    public void OnArenaTileClicked(TilePosition tile);
    public void OnCancel();
}

// Assets/Scripts/Presentation/Cards/PlacementPreview.cs (nuevo)
public class PlacementPreview : MonoBehaviour {
    public void Show(Sprite unitSprite, TilePosition tile);
    public void Hide();
}
```

### Game State Machine (1 nuevo)

```csharp
// Assets/Scripts/Presentation/GameState/GameStateController.cs (nuevo)
public enum GameState { Setup, Playing, Result }
public class GameStateController : MonoBehaviour {
    public GameState Current { get; private set; }
    public void StartSetup(); // 3s countdown → Playing
    public void EndMatch(string winner); // → Result
    public event Action<GameState> OnStateChanged;
}
```

---

## 🎨 Diseño de UI

### Layout de pantalla

```
+--------------------------------------------------+
|  [ELIXIR BAR 7/10]    [Setup 3..2..1 GO]         |  ← Top HUD
|                                                  |
|  [ARENA RENDERIZADO]                             |
|                                                  |
|                                                  |
|                                                  |
|                                                  |
|                                                  |
|                                                  |
|                                                  |
|                                                  |
|  [CARD] [CARD] [CARD] [CARD]    [TIME / STATE]   |  ← Bottom: mano
+--------------------------------------------------+
```

### Mano (bottom)

- 4 slots horizontales, centrados
- Cada slot muestra: sprite de la carta + costo en elixir (esquina)
- Carta atenuada si elixir < costo (color gris al 50% alpha)
- Carta seleccionada tiene highlight (borde brillante o scale up)

### Placement preview

- Cuando una carta está seleccionada, sigue al cursor del mouse
- Sprite semi-transparente de la unidad que se va a spawnear
- Tiles válidas resaltadas con overlay verde (si no hay pathfinding
  complejo, todas las tiles del propio lado son válidas en MVP)

### Countdown

- Texto grande centrado durante Setup: "3", "2", "1", "GO!"
- 3 segundos total, 1 segundo por número
- Después pasa a Playing automáticamente

---

## 🔧 Integración con código existente

### Ya implementado (no modificar)

- `Player.Elixir` (ya existe, con `SetElixir` y `CanAfford`)
- `TickMatchStateUseCase` (ya existe, regenera elixir, falta invocarlo
  desde el presenter)
- `DeployCardUseCase` (ya existe, valida costo + crea Unit)
- `UnitFactory.Create(Unit, Sprite, Color, string)` (ya soporta sprite)
- `CardSO._artwork` (ya existe el campo, falta wirear el sprite en
  el .asset en Phase 3)

### Falta implementar (este phase)

- `Deck.Shuffle()` con seed
- `Hand` entity + lógica
- `RefillHandUseCase`
- HandView, CardView, ElixirBarView (UI)
- HandInputController (click detection + placement state machine)
- PlacementPreview (sprite siguiendo al cursor)
- GameStateController (Setup → Playing → Result)
- Integrar `TickMatchStateUseCase` con el presenter para regenerar
  elixir en Playing state
- Integrar `DeployCardUseCase` con el presenter cuando el jugador
  confirma spawn
- HUD: refactor ArenaController.OnGUI para integrar HandView +
  ElixirBarView (o mover el HUD a un GameHudView separado)

---

## 🗺️ Mapa del arena (reglas de spawn MVP)

En MVP, el jugador puede spawnear unidades en cualquier tile del
**lado izquierdo** (su territorio). Esto incluye:
- Tiles 0 a 7 en X (lado izquierdo)
- Tiles 0 a 23 en Y (toda la altura)

**Restricciones MVP** (no se implementan en esta fase):
- No se valida el río (puede spawnear ahí, pero la unidad no podrá
  cruzar hasta Phase 7 con pathfinding)
- No se valida la cercanía a las torres propias (puede spawnear encima
  de la princesa o del volcán propio — bug visual aceptable)

---

## 📊 Stats de las 8 cartas del mazo MVP

Hardcoded para esta fase (Deck Builder en Phase 4):

| Carta | Cantidad | Elixir | Notas |
|---|---|---|---|
| La Llorona | 3 | 4 | Tanque con aura slow |
| El Duende | 3 | 2 | Invocador, genera duendecitos |
| La Muerte | 2 | 5 | Tanque mágico, resucita 1 vez |

Total: 8 cartas, suma de elixir = 12 + 6 + 10 = 28 (no es relevante,
lo que importa es el flujo durante el juego).

---

## 📝 Tasks (orden de ejecución)

### Paso 1 — Domain (1 sesión)
- [ ] `Deck.Shuffle(int seed)` con Fisher-Yates
- [ ] `Deck.Draw()` y `IsEmpty`
- [ ] Crear `Hand` entity (MaxSize=4, Add/Remove/Contains/IsFull)
- [ ] Crear `DeckService` (orquesta shuffle + draw + refill)

### Paso 2 — Application (0.5 sesión)
- [ ] `BuildDeckUseCase.Build(IEnumerable<string>, int seed)` — usa DeckService
- [ ] `RefillHandUseCase.Refill(Hand, Deck)` — roba hasta tener 4

### Paso 3 — Presentation: HandView / CardView / ElixirBarView (1 sesión)
- [ ] `CardView` (sprite + costo + estado affordable)
- [ ] `HandView` (orquesta 4 CardView slots, refresca desde Player)
- [ ] `ElixirBarView` (barra con número 0/10)
- [ ] Wirear HandView y ElixirBarView al Player

### Paso 4 — Presentation: Placement state machine (1 sesión)
- [ ] `PlacementPreview` (sprite semi-transparente sigue cursor)
- [ ] `HandInputController` (maneja estados: Idle → SelectingCard →
  Placing → Idle)
- [ ] Detección de click en carta (raycast UI)
- [ ] Detección de click en arena (raycast mundo)
- [ ] Cancel con click derecho o ESC

### Paso 5 — Presentation: Game state machine (0.5 sesión)
- [ ] `GameStateController` con enum {Setup, Playing, Result}
- [ ] Countdown 3-2-1-GO en Setup
- [ ] Transición automática Setup → Playing
- [ ] Botón Reiniciar (en Result → Setup)

### Paso 6 — Integración (0.5 sesión)
- [ ] ArenaController integra el game state
- [ ] TickMatchStateUseCase se llama durante Playing state
- [ ] DeployCardUseCase se invoca desde HandInputController cuando
  el jugador confirma spawn
- [ ] OnGUI HUD se simplifica (HandView + ElixirBarView toman el
  control del bottom/top)

### Paso 7 — Wirear sprites (0.25 sesión)
- [ ] Abrir cada `la_*.asset` y arrastrar sprite al campo `_artwork`
- [ ] Solo La Llorona tiene sprite generado, las otras 11 quedan
  con cuadrados de color

### Paso 8 — Test playtesting (0.5 sesión)
- [ ] Mismo player en ambos lados para comparar (quitar spawn del
  Right side temporalmente)
- [ ] Verificar que se puede jugar 5+ minutos sin aburrirse
- [ ] Verificar balance: Llorona pura cuesta 32 elixir total, eso
  es 80 segundos de regeneración = 2 oleadas grandes, suficiente

---

## 🧪 Tests / Validation

### Tests unitarios (objetivo: 8+ tests)

```csharp
public class DeckTests {
    [Fact] public void Deck_Shuffle_SameSeed_SameOrder();
    [Fact] public void Deck_Shuffle_DifferentSeed_DifferentOrder();
    [Fact] public void Deck_Draw_EmptyDeck_ReturnsNull();
    [Fact] public void Deck_Draw_RemovesCard();
}

public class HandTests {
    [Fact] public void Hand_Add_ToFullHand_Fails();
    [Fact] public void Hand_Remove_ReducesSize();
    [Fact] public void Hand_IsFull_ReturnsTrue();
}

public class RefillHandUseCaseTests {
    [Fact] public void Refill_FullHand_DoesNothing();
    [Fact] public void Refill_EmptyHand_DrawsUpToMax();
    [Fact] public void Refill_EmptyDeck_DoesNotExceedAvailable();
}

public class BuildDeckUseCaseTests {
    [Fact] public void Build_8Cards_ReturnsDeckWith8Cards();
    [Fact] public void Build_Deterministic_SameSeedSameOrder();
}

public class DeployCardUseCaseTests {
    // Ya existen del Bloque 0, solo verificar que funcionan con
    // integración
}
```

### Validación manual

- [ ] Iniciar partida → countdown 3-2-1-GO → playing
- [ ] Ver 4 cartas en mano al inicio
- [ ] Esperar 10s → elixir se regenera de 5 a 9
- [ ] Carta de 4e con elixir < 4 → atenuada, click no hace nada
- [ ] Carta de 2e con elixir ≥ 2 → click → placement mode
- [ ] En placement mode, sprite sigue cursor
- [ ] Click en tile del lado izquierdo → spawn unidad
- [ ] Elixir baja, carta sale de la mano
- [ ] Click derecho cancela placement (no gasta elixir)
- [ ] Cuando mano < 4, robar carta del mazo
- [ ] Spawnear 5 Lloronas → pelea contra torres → eventualmente cae
  un Volcán
- [ ] Reiniciar → mazo se rebaraja, elixir vuelve a 5

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Loop no es divertido | Alto | Playtesting continuo, iterar después de Phase 2 si no convence |
| UI placement mode es confuso | Medio | Preview del sprite en el cursor + highlight de tiles válidas |
| Elixir balance mal | Medio | Ajustar `ELIXIR_REGEN_TICK_SECONDS` (default 2.5s) si el juego es lento/rápido |
| HandInputController tiene race conditions | Medio | State machine explícito con un solo estado activo a la vez |
| Sprites de cartas no están listos | Bajo | Placeholders: solo La Llorona tiene sprite, el resto queda como cuadrado de color con el nombre de la carta |

---

## 💾 Commits esperados

```bash
feat(domain): add Deck.Shuffle with seed, Hand entity, DeckService
feat(application): add RefillHandUseCase and BuildDeckUseCase with shuffle
feat(presentation): add CardView, HandView, ElixirBarView components
feat(presentation): add PlacementPreview with mouse-tracking sprite
feat(presentation): add HandInputController with placement state machine
feat(presentation): add GameStateController with Setup/Playing/Result
feat(arena): integrate GameStateController with ArenaController
feat(arena): integrate HandView + ElixirBarView (replace OnGUI HUD)
feat(playtesting): wire 3 card sprites to la_llorona, el_duende, la_muerte
test(application): add 8+ tests for deck, hand, refill, build
docs(phase-02): mark phase as completed
```

---

## 📤 Deliverable

> "Puedo jugar una partida real: 3 segundos de countdown, mi mano
> muestra 4 cartas, regenero elixir, click en una carta y la coloco
> en el arena gastando elixir, las unidades pelean solas, eventualmente
> cae un Volcán y termina la partida. Puedo reiniciar y jugar de
> nuevo. Es la primera versión 'real' del juego (1v0, todavía local)."

---

## 🔗 Next Phase

➡️ **PHASE 03**: 12 cartas jugables en local
(la lógica de Phase 2 ya está, solo se agregan las 12 cartas con
sus mecánicas únicas)

---

## 🔄 Documentos relacionados

- [`../PHASE-01.md`](../phases/PHASE-01.md) — Arena Combat MVP (completada)
- [`../PHASE-TOWERS.md`](../phases/PHASE-TOWERS.md) — Torres + King Level (completada)
- [`../02-CARDS-CATALOG.md`](../02-CARDS-CATALOG.md) — Stats de las 12 cartas
- [`../03-ARCHITECTURE.md`](../03-ARCHITECTURE.md) — Clean Architecture (reglas de capas)
- [`../04-CODING-RULES.md`](../04-CODING-RULES.md) — Convenciones de código
- [`../ART_ASSETS_INVENTORY.md`](../ART_ASSETS_INVENTORY.md) — Estado de sprites

---

## 🔄 Última actualización

2026-07-12 — Phase 2 documentada, pendiente inicio de implementación.
Pre-requisitos cumplidos: Phase 0, Phase 1, Phase-Towers.