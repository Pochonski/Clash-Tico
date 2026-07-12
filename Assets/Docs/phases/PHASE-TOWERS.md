# PHASE-TOWERS — Integración de Torres + Arena Visual

> 🏰 **Fase**: integración de las 6 torres (3 por jugador: 1
> Volcán Rey + 2 Chozas Princesa) y reemplazo del arena verde runtime
> por la imagen AI.
>
> 🎯 **Estado**: ✅ **Completada**
>
> 📦 **Estado actual de assets**: ver
> [`../ART_ASSETS_INVENTORY.md`](../ART_ASSETS_INVENTORY.md)

---

## 🎯 Goal

Reemplazar los cuadrados de color placeholder de Phase 1 con los
sprites AI reales del arena y las 6 torres. Las torres tienen
comportamiento defensivo (atacan unidades enemigas en rango). El
Volcán Rey solo se activa cuando una Princesa cae (mecánica tipo CR).

### ✅ Resultado final

- Arena visual AI renderizado (sustituye el verde runtime)
- 6 torres con sprites AI: 1 Volcán + 2 Chozas por lado
- Torres atacan unidades enemigas en rango (cooldown por torre)
- Unidades atacan la cosa más cercana (torre o unidad enemiga)
- **King Level system**: stats escalan 5% por nivel (1-14)
- **Activación del Volcán**: dormido al inicio, se activa cuando
  ambas princesas del mismo lado caen
- **Win condition**: Volcán enemigo destruido = derrota
- **HUD expandido**: King Lvl, HP de Volcanes y Princesas (con
  indicador 💤 si está dormido)
- **Sistema de skins**: cada choza tiene `*_alt.png` como skin
  alternativo (patrón `la_llorona / la_llorona_alt`)

### Commits clave

- `566737d` — Phase 1 base (arena con 2 unidades)
- `be4d448` — Phase-Towers code integration (TowerFactory, TowerView,
  KingLevel system)
- `a3e27d4` — Sprites movidos a `Resources/` + auto-load
- `daf1b99` — Fix dynamic floor scale
- `8f4aa37` — Right choza swap (front view) + alt skin
- `561dea3` — Left choza swap + alt skin

---

## ✅ Acceptance Criteria

### Esenciales (deben estar para considerar la fase completa)

- [ ] **AC1**: Arena renderizado con la imagen AI (no más verde runtime)
- [ ] **AC2**: 6 torres spawneadas al inicio del match (3 por lado)
  - 1 Volcán Rey por lado (centro)
  - 2 Chozas Princesa por lado (flancos izquierdo y derecho)
- [ ] **AC3**: Las torres tienen sprites correctos por equipo (Left = azul, Right = rojo)
- [ ] **AC4**: Las torres atacan a unidades enemigas dentro de su rango
- [ ] **AC5**: Las unidades atacan a las torres enemigas cuando no hay unidades cerca
- [ ] **AC6**: Las torres se destruyen cuando HP llega a 0 (desaparecen)
- [ ] **AC7**: Las torres tienen HP visibles (barra o número)

### Activación del Volcán (mecánica especial)

- [ ] **AC8**: El Volcán Rey está **dormido** al inicio (no ataca)
- [ ] **AC9**: Cuando una Princesa del mismo equipo cae, el Volcán Rey se **activa**
- [ ] **AC10**: El Volcán activo lanza "lava" periódicamente al enemigo más cercano en rango
- [ ] **AC11**: El Volcán activado sigue activo el resto del partido

### Win Condition

- [ ] **AC12**: Cuando el Volcán Rey de un equipo cae, ese equipo pierde
- [ ] **AC13**: Si ambos Volcanes caen casi simultáneamente → DRAW

### Pulido visual (opcional, recomendado)

- [ ] **AC14**: Sprite sheets de animación integrados (volcán erupta, indio dispara) — *Fase 5 del plan de integración*
- [ ] **AC15**: Health bars sobre cada torre

---

## 🗂️ Layout del Arena (18×24 tiles, río horizontal en filas 11-12)

```
         col 0           col 8-9          col 17
           │                │                │
row 0      ┌────────────────────────────────┐
          │   TOP PLAYER AREA (enemigo)    │
          │                                │
row 4-5   │     [P_L]      [King_L]        │  ← Princesa Left + Rey Left
          │                                │
row 11-12 ├──┐~~~~~~~~~~~~~~~~~~~┌──┤         ← RÍO horizontal
          │BR│                   │BR │         ← 2 puentes
row 13    ├──┘~~~~~~~~~~~~~~~~~~~└──┤
          │                                │
row 18-19 │     [P_R]      [King_R]        │  ← Princesa Right + Rey Right
          │                                │
row 23    └────────────────────────────────┘
           │                │                │
                    col 3-4         col 13-14
                  (puente left)    (puente right)
```

**Coordenadas exactas** (top-left = 0,0):

| Torre | Lado | Columna | Fila | Tamaño |
|---|---|---|---|---|
| Princesa Top Left | Left | 3 | 4 | 1×1 tile |
| Rey Left (volcán) | Left | 8-9 | 3 | 2×2 tiles |
| Princesa Bottom Left | Left | 3 | 19 | 1×1 tile |
| Princesa Top Right | Right | 13 | 4 | 1×1 tile |
| Rey Right (volcán) | Right | 8-9 | 20 | 2×2 tiles |
| Princesa Bottom Right | Right | 13 | 19 | 1×1 tile |

---

## 📦 Scope (In)

- Image-based arena (1 sprite)
- 6 torres con sprites estáticos (4 imágenes AI)
- IA simple de torres (atacan unidad enemiga más cercana en rango)
- Win condition: Volcán destruido = derrota
- Activación del Volcán al caer una Princesa
- Health bars sobre las torres

## 🚫 Out of Scope (Fases futuras)

- ❌ Animación de torres (sprite sheets) → opcional Fase 5
- ❌ Mecánicas especiales de cada torre (más allá del ataque básico)
- ❌ Sprites de las 11 unidades restantes (solo La Llorona disponible)
- ❌ Daño especial del Volcán (lava AoE) en esta fase; primero implementación básica de ataque
- ❌ Torres spawneables por carta (esta fase: hardcoded)

---

## 📝 Tasks (orden de ejecución)

### Paso 1 — Setup de archivos (usuario)

- [ ] Crear carpetas en Unity:
  - `Assets/Sprites/Environment/`
  - `Assets/Sprites/Cards/`
  - `Assets/Sprites/Towers/`
  - `Assets/Sprites/Towers/Sheets/`
- [ ] Renombrar `ChozaRightTeamSprite.jpg.jpg` → `ChozaRightTeamSprite.jpg`
- [ ] Copiar las imágenes desde `/home/pocho/Downloads/arena/` a las carpetas Unity
- [ ] Renombrar siguiendo convención snake_case (ver ART_ASSETS_INVENTORY.md)
- [ ] Configurar import settings:
  - `arena.jpg` → PPU 64, Sprite (2D and UI), Point filter
  - `volcano_left.jpg`, `volcano_right.jpg`, `archer_tower_left.jpg`, `archer_tower_right.jpg` → PPU 256, Sprite, Point filter

### Paso 2 — Integración de código (yo)

- [ ] Crear `Assets/Scripts/Presentation/Towers/TowerFactory.cs`
- [ ] Crear `Assets/Scripts/Presentation/Towers/TowerView.cs`
- [ ] Actualizar `ArenaController.cs`:
  - Reemplazar `UnitFactory.CreateFloor` por carga del sprite `arena.jpg`
  - Spawnea 6 torres al inicio del match (hardcoded)
  - Update combat loop: unidades target = nearest enemy (unit OR tower)
  - Tower AI: torres target = nearest enemy unit in range, attack with cooldown
  - Win condition check: si Volcán de un lado cae → winner = other side
  - Activación del Volcán: si una Princesa del lado Left cae → Left.Volcan.Activate()
- [ ] Update `Tower.cs` (domain) si necesita más campos (Range, AttackSpeed, OwnerSide)
- [ ] Update `ResolveAttackUseCase.cs` si necesita más overloads

### Paso 3 — Test inicial (juntos)

- [ ] Compilar sin errores
- [ ] Abrir `Arena.unity` y Play
- [ ] Verificar arena renderizado + 6 torres en posición
- [ ] Spawnear 2 unidades (La Llorona + La Cegua con sprites reales o cuadrados)
- [ ] Verificar combate: unidades atacan torres + torres atacan unidades
- [ ] Destruir todas las torres de un lado → verificar winner

---

## ⚙️ Stats tentativos de las torres

Estos valores son placeholders. Se ajustan en playtesting:

| Torre | HP | Damage | Attack Speed | Range | Notas |
|---|---|---|---|---|---|
| **Volcán Rey** | 4000 | 100 | 1 cada 1.5s | 5 tiles | DORMIDO al inicio |
| **Princesa** | 2500 | 60 | 1 cada 1.0s | 4 tiles | Activa desde el inicio |

**Activación del Volcán**: cuando una Princesa del mismo lado cae, el Volcán:
- Cambia sprite al frame "activo" (sprite sheet Fase 5)
- Empieza a atacar con su IA normal
- Daño de lava: en esta fase MVP = ataque single-target (sin AoE todavía)

---

## 🔄 Relación con otras fases

| Fase | Estado | Relación |
|---|---|---|
| Phase 0 (Bootstrap) | ✅ Completa | Pre-requisito |
| Phase 1 (Combat MVP con 2 unidades) | ✅ Completa | Base sobre la que construimos |
| **Phase Towers (esta)** | 🔄 **En curso** | Agrega infraestructura visual + objetivo |
| Phase 2 (Mano + spawn desde cartas) | ⏳ Pendiente | Después de esta fase |
| Phase 3 (12 cartas jugables) | ⏳ Pendiente | Después de Phase 2 |
| Phase 7 (Arte final) | ⏳ Pendiente | Reemplaza placeholders con arte final |

---

## 💾 Commits esperados

```bash
docs(inventory): create ART_ASSETS_INVENTORY with all generated images
chore(assets): copy arena and tower images from Downloads to Assets/Sprites/
chore(assets): configure sprite import settings (PPU, type, filter)
feat(towers): add TowerFactory + TowerView for runtime tower instantiation
feat(arena): load arena sprite from Assets/Sprites/Environment/arena.jpg
feat(arena): spawn 6 towers at match start (1 king + 2 princesses per side)
feat(combat): units target nearest enemy (unit OR tower)
feat(combat): towers attack enemy units within range
feat(towers): volcano activates when a princess tower falls
feat(towers): win condition = enemy volcano destroyed
```

---

## 🔗 Documentos relacionados

- [`../ART_ASSETS_INVENTORY.md`](../ART_ASSETS_INVENTORY.md) — Qué assets existen físicamente
- [`../02-CARDS-CATALOG.md`](../02-CARDS-CATALOG.md) — Stats y mecánicas de las 12 cartas (no se modifica esta fase)
- [`../ART_BIBLE.md`](../ART_BIBLE.md) — Estilo visual y convenciones de sprites
- [`../03-ARCHITECTURE.md`](../03-ARCHITECTURE.md) — Dónde van los nuevos archivos (reglas de capas)

---

## 🔄 Última actualización

2026-07-12 — Fase creada para integración de arena + torres con
sprites AI. Imágenes ya generadas, pendiente integración de código.