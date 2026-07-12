# 05 — Roadmap del Proyecto (10 Fases)

Visión general: **17-19 semanas part-time flexible** (4-5 meses).

Cada fase tiene un entregable **visible y jugable**.

---

## Fase 0 — Setup (1.5 semanas) [SIGUIENTE]

**Objetivo**: proyecto base funcional con arquitectura.

### Tareas

1. Editar `Packages/manifest.json`:
   - Agregar `com.unity.netcode.gameobjects`
   - Agregar `com.unity.cinemachine`
   - Agregar `com.unity.collections`

2. Crear estructura de carpetas bajo `Assets/`

3. Crear **5 archivos `.asmdef`**:
   - `ClashTico.Domain.asmdef`
   - `ClashTico.Application.asmdef`
   - `ClashTico.Infrastructure.asmdef`
   - `ClashTico.Presentation.asmdef`
   - `ClashTico.Editor.asmdef`
   - Configurar dependencias entre ellos

4. Inicializar git + `.gitignore` Unity

5. Configurar Input Actions (Click, Drag, Pan, Zoom)

6. Crear escena `Bootstrap.unity` con Cinemachine camera 2D

7. Crear scripts base:
   - `CardSO`, `UnitCardSO`, `StructureCardSO`, `SpellCardSO`
   - `DeckData`, `DeckManager`, `DeckPersistence`
   - `GameCompositionRoot`

8. Crear **12 .asset files** CardSO con stats placeholder (sin sprites)

9. Primer commit: `chore: initial project setup with clean architecture`

### Entregable
- Proyecto compila sin errores
- Las 12 cartas existen como .asset vacíos
- Estructura lista para empezar a programar

---

## Fase 1 — Core Local (1 semana)

**Objetivo**: una carta se invoca, mueve y ataca.

### Tareas

- Escena `Arena_01.unity` con Tilemap isométrico
- 1 torre aliada + 1 torre enemiga
- 1 carta jugable: **La Llorona** (la más completa)
- Click en mano → preview de posición → click confirma spawn
- Unidad se mueve con A* o NavMesh
- Unidad ataca torre o tropia enemiga automáticamente
- HUD mínimo: elixir, mano

### Entregable
- Puedes invocar 1 unidad que camina y ataca
- Pierdes si pasa el tiempo sin destruir torre

---

## Fase 2 — Batalla Mínima (2 semanas)

**Objetivo**: 3 cartas, sistema de mazo y elixir completo.

### Tareas

- 3 cartas funcionales: La Llorona, El Duende, La Muerte
- Sistema de elixir con regeneración
- Sistema de mano (4 cartas visibles, rotación automática)
- Mazo barajado
- Click cancel: anular invocación
- Torres tienen 2 estados (calm / atacando)
- Game state: Setup → Playing → Result

### Entregable
- Partida local 1v0 completa (sin rival todavía)
- Validar game feel: ¿es divertido?

---

## Fase 3 — 12 cartas en local (2.5 semanas)

**Objetivo**: las 12 cartas implementadas, jugables en local.

### Tareas

- Implementar las 11 cartas restantes con sus mecánicas especiales
- Validar comportamientos especiales:
  - La Cegua: transformación humano/monstruo
  - La Carreta: spawn de bueyes fantasma invisibles
  - La Muerte: resurrección
  - La Tulevieja: raíces enraizantes
  - etc.
- Ajuste inicial de stats (HP, daño, costo)
- Mock de ambos lados en pantalla (1P vs 2P lado a lado local)

### Entregable
- Las 12 cartas funcionan y son distinguibles entre sí
- Puedes probar combinaciones local

---

## Fase 4 — Collection + Deck Builder UI (1.5 semanas)

**Objetivo**: galería de cartas y editor de mazos funcionales.

### Tareas

- Pantalla `CollectionScreen` (galería de las 12 cartas)
- Pantalla `DeckBuilderScreen` (lista de mazos guardados)
- Pantalla `DeckEditScreen` (drag & drop de cartas)
- `DeckData` con serialización JSON
- Persistencia en disco: `Application.persistentDataPath/decks.json`
- Validación de mazo (mínimo 1 win cond?)
- Botón "Guardar mazo" / "Borrar mazo"

### Entregable
- Puedes crear, editar y guardar mazos
- Mazo persiste entre sesiones

---

## Fase 5 — Networking (3 semanas)

**Objetivo**: Host + Join por IP, partida online funcional.

### Tareas

- Implementar `INetworkSession` con NGO
- Pantalla `BattleLobbyScreen` (elegir mazo, host/join)
- Sincronización de:
  - Elixir de ambos jugadores
  - Invocación de cartas (RPCs validados)
  - Movimiento y ataque de unidades
  - HP de torres
- Detección de victoria/derrota sincronizada
- Manejo de desconexión

### Entregable
- Dos instancias del juego pueden jugar entre sí
- Partida online completa

---

## Fase 6 — UI/UX + Pantallas + HUD (1.5 semanas)

**Objetivo**: pantallas completas con navbar inferior.

### Tareas

- Pantalla de carga `LoadingScreen`
- `MainShell` con navbar persistente
- `HomeScreen`, `ShopScreen`, `SettingsScreen`
- HUD de batalla: barra elixir, mano, tiempo, coronas
- Feedback visual: damage numbers, hit flashes, particles
- Cinemachine con seguimiento de acción

### Entregable
- Todas las pantallas funcionales
- El navbar siempre visible excepto en batalla

---

## Fase 7 — Arte Final (2 semanas)

**Objetivo**: sprites generados con IA listos para las 12 cartas.

### Tareas

- Generar 3-5 variantes por carta con IA
- Seleccionar mejor variante
- Post-procesar:
  - Normalizar a 256x256 px
  - Fondo transparente
  - Recorte limpio
- Asignar a los .asset CardSO
- Generar torres y prefabs environment
- Validar visual consistencia (paleta nocturna)

### Entregable
- Las 12 cartas tienen sprites finales integrados
- Paleta unificada

---

## Fase 8 — Audio (1 semana)

**Objetivo**: música y SFX integrados.

### Tareas

- Música ambiental folclórica (marimba, brisa)
- SFX de invocar cartas (cristal mágico)
- SFX de combate (variaciones por unidad)
- SFX ambiente (grillos, viento)
- Mezcla de audio global con sliders

### Entregable
- Audio completo, con sliders de volumen

---

## Fase 9 — Polish + Build (1 semana)

**Objetivo**: build distribuible.

### Tareas

- Build para Windows (.exe)
- Build para macOS (.app)
- Build para Linux (.AppImage)
- Testing en cada plataforma
- Polish: fix bugs, balance final
- Página de itch.io o Steam (opcional)

### Entregable
- Build funcional multiplataforma
- Juego completo y jugable

---

## Resumen de tiempos

| Fase | Semanas |
|------|---------|
| 0 | 1.5 |
| 1 | 1 |
| 2 | 2 |
| 3 | 2.5 |
| 4 | 1.5 |
| 5 | 3 |
| 6 | 1.5 |
| 7 | 2 |
| 8 | 1 |
| 9 | 1 |
| **TOTAL** | **17** |

---

## Hitos clave (Milestones)

- 🎯 **M1** (post-Fase 0): proyecto compila, arquitectura limpia
- 🎯 **M2** (post-Fase 3): 12 cartas funcionan en local
- 🎯 **M3** (post-Fase 4): mazos persistentes, primera versión "completa local"
- 🎯 **M4** (post-Fase 5): primera partida online
- 🎯 **M5** (post-Fase 9): build distribuible
