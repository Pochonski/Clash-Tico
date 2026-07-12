# PHASE 04 — Collection + Deck Builder UI + Persistencia

⏱️ **Tiempo estimado**: 1.5 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 03
➡️ **Habilita**: Phase 05

---

## 🎯 Goal

Construir las pantallas de **Colección** (galería de las 12 cartas)
y **Deck Builder** (crear y editar mazos de 8 cartas propias).
Implementar **persistencia en disco** para que los mazos sobrevivan
entre sesiones. Al terminar esta fase, el jugador tiene control
total sobre sus mazos.

---

## ✅ Acceptance Criteria

### Pantalla Collection

- [ ] **AC1**: Existe pantalla `CollectionScreen` con galería de las
  12 cartas
- [ ] **AC2**: Cada carta muestra: arte placeholder, lore corto,
  stats (HP, daño, costo), rol
- [ ] **AC3**: Filtros funcionales: por elixir (1-6), por rol
  (Tanque, Rush, Ranged, Volador, etc.)
- [ ] **AC4**: Click en carta abre detalle expandido
- [ ] **AC5**: Botón "Volver" regresa a pantalla anterior

### Pantalla Deck Builder

- [ ] **AC6**: Pantalla `DeckBuilderScreen` lista mazos guardados
- [ ] **AC7**: Botón `+ Nuevo mazo` abre editor
- [ ] **AC8**: Pantalla `DeckEditScreen` muestra 12 cartas a la
  izquierda y 8 slots a la derecha
- [ ] **AC9**: Drag & drop entre cartas y slots funcional
- [ ] **AC10**: Click en carta agregada → la quita del mazo
- [ ] **AC11**: Validación visual: slots vacíos se ven rojos
- [ ] **AC12**: Botón "Guardar" persiste el mazo
- [ ] **AC13**: Botón "Limpiar" resetea el editor
- [ ] **AC14**: Botón "Volver" sin guardar muestra confirmación

### Persistencia

- [ ] **AC15**: Mazos se serializan a JSON
- [ ] **AC16**: Archivo guardado en
  `Application.persistentDataPath/decks.json`
- [ ] **AC17**: Cargar juego lee el archivo y restaura mazos
- [ ] **AC18**: Mazo por defecto se crea si no hay archivo
- [ ] **AC19**: CRUD funcional: crear, leer, actualizar, eliminar
- [ ] **AC20**: Borrar archivo y reiniciar juego no causa crash

### Integración

- [ ] **AC21**: Mazo seleccionado en Deck Edit se guarda y se usa en
  partida (Phase 2 esperará este mazo)
- [ ] **AC22**: Test end-to-end: crear mazo → cerrar juego → reabrir
  → mazo persiste

---

## 📦 Scope (In)

- 3 pantallas nuevas (Collection, DeckBuilder list, DeckEdit)
- Servicio de navegación entre pantallas
- Serialización JSON de mazos
- Repositorio de mazos (`JsonFileDeckRepository`)
- Validación de mazo al guardar (1 win cond recomendado)
- CRUD de mazos

## 🚫 Out of Scope

- ❌ HUD de batalla (solo pantalla UI, no afecta gameplay)
- ❌ Multijugador (aun local)
- ❌ Aspectos visuales finales de cartas
- ❌ Animaciones de drag & drop complejas (instant está bien)
- ❌ Catálogo de mazos online
- ❌ Sistema de recompensas o progresión (las 12 cartas ya están
  desbloqueadas desde el inicio)
- ❌ Sincronización con backend (no hay backend)

---

## 📝 Tasks

### Domain

1. [ ] Entidad `Deck` con `List<CardReference>` y metadata (id,
   nombre, fecha de creación)
2. [ ] Entidad `DeckRepositoryData` (lista de mazos persistidos)
3. [ ] Use Case `BuildDeckUseCase` (recibe Card IDs, devuelve Deck
   barajado)
4. [ ] Use Case `ValidateDeckUseCase` (mínimo 1 carta, tamaño 8,
   recomendaciones como "incluir 1 win cond")
5. [ ] Use Case `SaveDeckUseCase`, `LoadDecksUseCase`,
   `DeleteDeckUseCase`

### Application

6. [ ] Interfaz `IDeckRepository`
7. [ ] Interfaz `IUINavigationService` con `ShowScreen(name)`,
   `ShowModal(name)`, `HideModal()`

### Infrastructure

8. [ ] `JsonFileDeckRepository` implementa `IDeckRepository`
9. [ ] `SceneUINavigationService` implementa `IUINavigationService`
10. [ ] Screen Prefabs: `CollectionScreen`, `DeckBuilderScreen`,
    `DeckEditScreen`

### Presentation

11. [ ] Layout Collection (GridLayout 12 cartas)
12. [ ] Filtros Collection (Dropdown elixir, dropdown rol)
13. [ ] Drag & drop desde Collection a mazo (componente custom o
    Unity UI)
14. [ ] Drag & drop desde mazo de vuelta a Collection
15. [ ] Editor slot visual (8 slots)
16. [ ] Botones "Guardar", "Limpiar", "Volver"
17. [ ] Validación visual (slots vacíos rojos)
18. [ ] Modal de confirmación al descartar cambios
19. [ ] Integración con `JsonFileDeckRepository`
20. [ ] Crear mazo por defecto si no existe

---

## 🧪 Tests / Validation

### Tests unitarios

```csharp
public class BuildDeckUseCaseTests
{
    [Fact]
    public void Build_FromValidCardList_ReturnsDeck()
    {
        var cardIds = GenerateTestCardIds(8);
        var useCase = new BuildDeckUseCase();

        var deck = useCase.Build(cardIds, name: "Mazo 1");

        Assert.Equal("Mazo 1", deck.Name);
        Assert.Equal(8, deck.Cards.Count);
    }
}

public class ValidateDeckUseCaseTests
{
    [Fact]
    public void Validate_EmptyDeck_ReturnsError()
    {
        var deck = new Deck(cards: new List<CardReference>());
        var useCase = new ValidateDeckUseCase();

        var result = useCase.Validate(deck);

        Assert.False(result.IsValid);
        Assert.Contains("vacío", result.Message);
    }

    [Fact]
    public void Validate_DeckWithoutWinCondition_ReturnsWarning()
    {
        var deck = new Deck(cards: GenerateCards(8, noWinCond: true));
        var useCase = new ValidateDeckUseCase();

        var result = useCase.Validate(deck);

        Assert.True(result.IsValid);
        Assert.Contains("Win Condition", result.Warnings);
    }
}

public class JsonFileDeckRepositoryTests
{
    [Fact]
    public void Save_AndLoad_PersistsData()
    {
        // Arrange
        var tempFile = Path.GetTempFileName();
        var repo = new JsonFileDeckRepository(tempFile);
        var decks = new List<Deck>
        {
            new Deck { Id = "1", Name = "TestDeck", Cards = ... }
        };

        // Act
        repo.Save(decks);
        var loaded = repo.Load();

        // Assert
        Assert.Single(loaded);
        Assert.Equal("TestDeck", loaded[0].Name);

        File.Delete(tempFile);
    }
}
```

### Validación manual

- [ ] Abre Collection → ve las 12 cartas
- [ ] Filtra por elixir 4 → ve solo cartas de costo 4
- [ ] Filtra por rol Tanque → ve Llorona, Cadejo, Muerte
- [ ] Abre Deck Builder → ve lista de mazos (vacía al inicio)
- [ ] Crea nuevo mazo "Mazo Furious"
- [ ] Arrastra 8 cartas al mazo
- [ ] Guarda
- [ ] Sale al menú principal
- [ ] Cierra y reabre el juego
- [ ] El mazo "Mazo Furious" sigue ahí con sus 8 cartas
- [ ] Edita "Mazo Furious", cambia 1 carta, guarda
- [ ] Verifica persistencia
- [ ] Borra archivo JSON manualmente, reabre juego → no crashea,
  se crea mazo por defecto
- [ ] Intenta guardar mazo vacío → mensaje de error claro

---

## 📋 Validation Checklist

- [ ] AC1-AC22 ✅
- [ ] Tests unitarios pasan (al menos 8 tests)
- [ ] Sin bugs de UI (slots fantasma, drag que no responde)
- [ ] JSON legible por inspección manual
- [ ] App no crashea si archivo se corrompe (catch + default)
- [ ] Performance OK con 12 cartas en pantalla
- [ ] Drag & drop responsive (no lag visible)

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Drag & drop Unity UI se siente raro | Medio | Usar EventSystems + IDropHandler; tuning de UI |
| JSON se corrompe | Alto | Try-catch + fallback a mazo default + log error |
| Usuario crea 50 mazos → JSON gigante | Bajo | Tope opcional de 20 mazos en esta fase |
| Conflicto entre decks al guardar | Medio | Id único (Guid) por mazo |
| Slot vacío no se ve claramente | Bajo | Color rojo + icono de "+" obvio |
| Cross-platform path | Medio | `Application.persistentDataPath` (compatible con todos los OS) |
| UX de drag & drop no es claro | Medio | Tooltip en primera vez |

---

## 💾 Commits esperados

```bash
feat(domain): add Deck entity and DeckRepositoryData
feat(application): add BuildDeck, ValidateDeck use cases
feat(application): add SaveDeck, LoadDecks, DeleteDeck use cases
feat(application): add IDeckRepository interface
feat(application): add IUINavigationService interface
feat(infrastructure): add JsonFileDeckRepository
feat(infrastructure): add SceneUINavigationService
feat(ui): add CollectionScreen with grid layout and filters
feat(ui): add DeckBuilderScreen with list and create button
feat(ui): add DeckEditScreen with drag and drop
feat(ui): add modal for unsaved changes confirmation
feat(ui): integrate JsonFileDeckRepository
test(application): add 8+ tests for deck operations
docs(phase-04): mark phase as completed
```

---

## 📤 Deliverable

> "Como jugador, puedo ver mi colección completa de 12 cartas del
> folklore costarricense, filtrarlas por tipo, crear mazos propios
> con drag & drop, guardarlos y recuperarlos entre sesiones. Los
> mazos persisten correctamente en disco en formato JSON. La base
> está lista para que en Fase 5 estos mazos viajen por la red."

---

## 🔗 Next Phase

➡️ **PHASE 05**: Networking (NGO, host/join, partida online)

---
