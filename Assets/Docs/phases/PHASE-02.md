# PHASE 02 — Batalla Mínima (3 cartas, mazo, elixir)

⏱️ **Tiempo estimado**: 2 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 01
➡️ **Habilita**: Phase 03

---

## 🎯 Goal

Validar el **gameplay loop completo**: mazo barajado de 8 cartas,
mano de 4 con rotación, regeneración de elixir automática, e
invocación funcional de 3 cartas diferentes (Llorona, Duende,
Muerte). Confirmar que el loop completo es **divertido** y vale la
pena seguir construyendo todo el catálogo.

---

## ✅ Acceptance Criteria

- [ ] **AC1**: El mazo tiene 8 cartas (3 Llorona, 3 Duende, 2 Muerte)
- [ ] **AC2**: Al iniciar partida, las 8 cartas se barajan
- [ ] **AC3**: Mano visible con 4 cartas en todo momento
- [ ] **AC4**: Al usar una carta, entra la siguiente del mazo a la
  mano (rotación automática, sin input del jugador)
- [ ] **AC5**: Barra de elixir visible 0/10 que regenera +1 cada
  2.5s (configurable)
- [ ] **AC6**: Si elixir actual < costo de la carta, esa carta en la
  mano se ve atenuada (color gris) y NO spawnea
- [ ] **AC7**: La Llorona (4e) es invocable
- [ ] **AC8**: El Duende (2e) es invocable y genera 1 duendecito
  cada 4s como spawner
- [ ] **AC9**: La Muerte (5e) es invocable
- [ ] **AC10**: Cancelar invocación con click derecho o ESC
- [ ] **AC11**: Las torres tienen 2 estados visuales: calm (idle)
  y atacando (animación de ataque)
- [ ] **AC12**: Game state transitions: Setup (5s) → Playing →
  Victory | Defeat
- [ ] **AC13**: Game feel validado subjetivamente: el jugador
  puede estar jugando 5+ min sin aburrirse (autoevaluación)
- [ ] **AC14**: Loop server-side: la lógica de invocación pasa por
  Domain/Application, NO por MonoBehaviour
- [ ] **AC15**: Tests unitarios pasan para: barajado, rotación de
  mano, regeneración de elixir, validación de costo

---

## 📦 Scope (In)

- 3 cartas funcionales (Llorona duplicada, Duende, Muerte)
- Sistema de mazo: barajado, mano, rotación
- Sistema de elixir: regeneración automática con tope 10
- Validación de costo en el InputService
- Cancelación de invocación
- Estado visual de torres
- Game state machine completo
- HUD evolucionado (muestra costo, color de carta según costo)

## 🚫 Out of Scope

- ❌ Las otras 9 cartas del catálogo (Llorona duplicada para 8 slots)
- ❌ Deck Builder (mazo hardcoded)
- ❌ Multijugador — Fase 5
- ❌ Pantallas UI (HUD solo en escena Arena)
- ❌ Sprites finales
- ❌ Sonido
- ❌ Animaciones complejas

---

## 📝 Tasks

1. [ ] Crear entidades de Domain: `Deck`, `Hand`, `ElixirManager`
2. [ ] Use Case `BuildDeckUseCase` (recibe Card IDs, devuelve Deck
   barajado)
3. [ ] Use Case `ValidateDeckUseCase` (mínimo 1 carta, tamaño 8)
4. [ ] Use Case `RefillHandUseCase` (roba carta si mano < 4 y mazo
   no vacío)
5. [ ] Use Case `RegenerateElixirUseCase` (ticked, +1 cada 2.5s)
6. [ ] Use Case `ValidateCardCostUseCase` (puede pagar?)
7. [ ] Use Case `DeployCardUseCase` (orquesta validación + spawn)
8. [ ] Implementar `HandView` (UI que muestra cartas)
9. [ ] Implementar `ElixirView` (UI de barra)
10. [ ] Implementar `CardView` (carta con sprite y costo)
11. [ ] Attenuar carta si elixir < costo
12. [ ] ECS / bandera de "spell enabled" en input
13. [ ] Click derecho cancela invocación
14. [ ] Estados visuales de torres (animación idle vs ataque)
15. [ ] Game state machine: Setup → Playing → Result
16. [ ] Transición entre estados (UI muestra estado actual)
17. [ ] Botón Reset sigue funcionando
18. [ ] Playtesting propio: 1 sesión de 5+ minutos sin aburrirse

---

## 🧪 Tests / Validation

### Tests unitarios

```csharp
public class BuildDeckUseCaseTests
{
    [Fact]
    public void Deck_Shuffled_Has8Cards()
    {
        var cards = GenerateTestCards(8);
        var useCase = new BuildDeckUseCase();
        var deck = useCase.Build(cards, seed: 42);

        Assert.Equal(8, deck.Cards.Count);
    }

    [Fact]
    public void Deck_Shuffled_OrderIsRandomButDeterministic()
    {
        var cards = GenerateTestCards(8);
        var useCase = new BuildDeckUseCase();
        var deck1 = useCase.Build(cards, seed: 42);
        var deck2 = useCase.Build(cards, seed: 42);

        Assert.Equal(deck1.Cards, deck2.Cards);
    }
}

public class RegenerateElixirUseCaseTests
{
    [Fact]
    public void Elixir_Tick_IncreasesByOne()
    {
        var elixir = new ElixirManager(initial: 0, max: 10);
        var useCase = new RegenerateElixirUseCase();

        useCase.Tick(elixir, deltaTime: 2.5f);

        Assert.Equal(1, elixir.Current);
    }

    [Fact]
    public void Elixir_AtMax_DoesNotExceedCap()
    {
        var elixir = new ElixirManager(initial: 10, max: 10);
        var useCase = new RegenerateElixirUseCase();

        useCase.Tick(elixir, deltaTime: 5f);

        Assert.Equal(10, elixir.Current);
    }
}
```

### Validación manual

- [ ] Iniciar partida → cartas barajadas
- [ ] Ver 4 cartas en mano
- [ ] Usar 1 carta → entra una nueva
- [ ] Esperar 25s → elixir se llena de 0 a 10
- [ ] Elixir no pasa de 10
- [ ] Carta de 5 elixir con menos elixir → atenuada, click no hace
  nada
- [ ] Carta de 2 elixir con mucho elixir → click spawnea
- [ ] Click derecho o ESC durante invocación → cancela
- [ ] Invocar Llorona + Muerte + Duende → 3 unidades distintas
- [ ] Duende genera duendecitos cada 4s
- [ ] Torres cambian visual al disparar
- [ ] Después de 3 min → pantalla Derrota
- [ ] Botón Reset → reinicia todo correctamente

---

## 📋 Validation Checklist

- [ ] AC1-AC15 ✅
- [ ] Al menos 5 tests unitarios pasan
- [ ] Playtesting subjetivo: "esto es divertido" después de 5+ min
- [ ] Sin bugs críticos en 3 sesiones de prueba consecutivas
- [ ] Sin TODOs sin resolver
- [ ] Sin `Debug.Log` olvidados
- [ ] Commits siguen convención
- [ ] Documentación actualizada a "Completado"

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Loop no es divertido | Alto | Pause y revisar qué falla; iteración rápida; consultar a 1 amigo externo |
| Elixir balance mal | Medio | Hacer prueba: con Llorona pura cuesta 32 elixir total; comparar tiempos |
| Mazo duplicado de Llorona es aburrido | Bajo | En esta fase aceptable; en Fase 4 el jugador elige |
| Game state machine tiene condiciones de carrera | Medio | Tests concurrentes; debug visual en eventos |
| 3 cartas diferentes requieren animación distinta | Bajo | Placeholders: sprite cambia color por carta |

---

## 💾 Commits esperados

```bash
feat(domain): add Deck, Hand, ElixirManager entities
feat(application): add BuildDeck, RefillHand, RegenerateElixir, ValidateCost use cases
feat(application): add DeployCardUseCase orchestrating validation+spawn
feat(infrastructure): add HandView, ElixirView, CardView
feat(cards): add 3 cards (Llorona x3, Duende x3, Muerte x2) as assets
feat(ui): implement hand layout and elixir bar
feat(input): add right-click cancel
feat(gameplay): add game state machine Setup → Playing → Result
feat(towers): add visual state for towers (idle vs attacking)
test(application): add 5+ tests for deck, hand, elixir, cost
docs(phase-02): mark phase as completed
```

---

## 📤 Deliverable

> "Puedo jugar partidas reales con 3 cartas invocables, mazo que se
> rota automáticamente, elixir que regenera, sistema de victoria y
> derrota. Es divertido durante al menos 5 minutos sin cambios. Es
> la primera versión 'real' del juego (todavía local, 1v0)."

---

## 🔗 Next Phase

➡️ **PHASE 03**: 12 cartas jugables en local

---
