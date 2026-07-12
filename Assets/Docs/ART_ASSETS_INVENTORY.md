# 🎨 Art Assets Inventory

> **Inventario completo de todos los assets visuales generados por AI**
> para Clash Tico. Esta es la **fuente única de verdad** de qué assets
> existen físicamente, dónde están, y cuál es su estado de integración.

---

## 📍 Ubicación física de los archivos

**Path local (Downloads del usuario)**:
```
/home/pocho/Downloads/
├── arena/                      ← imágenes del arena + torres
│   ├── Arena.jpg
│   ├── ChozaLeftTeam.jpg
│   ├── ChozaLeftTeamSprite.jpg
│   ├── ChozaRightTeam.jpg
│   ├── ChozaRightTeamSprite.jpg.jpg   ← ⚠️ doble extensión
│   ├── VolcanLeftTeam.jpg
│   ├── VolcanLeftTeamSprite.jpg
│   ├── VolcanRightTeam.jpg
│   └── VolcanRightTeamSprite.jpg
└── personajes/                 ← imágenes de las cartas (unidades)
    ├── LaLloronaFlotando.mp4
    ├── LaLloronaPersonaje.jpg
    ├── LaLloronaSprite.jpg
    └── LaLloronaSprite2.jpg
```

**Path destino en Unity**:
```
Assets/
├── Sprites/
│   ├── Environment/
│   │   └── arena.jpg                       ← va acá
│   └── Cards/                              ← sprites de unidades
│       ├── la_llorona.jpg
│       ├── la_cegua.jpg
│       └── ... (12 cartas en total)
└── Prefabs/
    └── Towers/
        ├── Volcano_Left.prefab            ← generar desde código
        ├── Volcano_Right.prefab
        ├── ArcherTower_Left.prefab
        └── ArcherTower_Right.prefab
```

---

## ✅ Estado por categoría

### 1. Arena (1 imagen)

| Estado | Archivo | Formato | Dimensiones |
|---|---|---|---|
| ✅ **Listo** | `Arena.jpg` | JPG con magenta de fondo | ~1536×2048 (verificar) |

**Notas**:
- Generado con prompt 3:4 portrait, estilo CR con río horizontal + 2 puentes
- Tiene los 2 carriles, río horizontal en el medio, plataformas decorativas en cada extremo
- **Falta**: confirmar dimensiones exactas + quitar el fondo magenta en Unity import

---

### 2. Torres — sprites estáticas (4 imágenes + 2 alts)

| # | Estado | Archivo | Equipo | Tipo | Dimensiones | Vista |
|---|---|---|---|---|---|---|
| 1 | ✅ | `VolcanLeftTeam.jpg` | Left | Volcán Rey (dormido) | 512×512 | 3/4 frontal |
| 2 | ✅ | `VolcanRightTeam.jpg` | Right | Volcán Rey (dormido) | 512×512 | 3/4 frontal |
| 3 | ✅ | `ChozaLeftTeam.jpg` (nueva) | Left | Princesa (indio+arco) | 1024×1024 | 3/4 nueva vista |
| 4 | ✅ | `ChozaRightTeam.jpg` (nueva) | Right | Princesa (indio+arco) | 1024×1024 | 3/4 frontal (enemigo) |
| 4-alt | ✅ | `archer_tower_right_alt.png` | Right alt | Princesa desde atrás | 1024×1024 | Skin alternativa |
| 3-alt | ✅ | `archer_tower_left_alt.png` | Left alt | Princesa desde atrás | 1024×1024 | Skin alternativa |

**Notas**:
- 4 prompts separados con team color específico (azul vs rojo/naranja)
- Aura distinta por equipo (azul/cyan místico vs rojo/naranja feroz)
- Mismo concepto (volcán / choza con indio) por lado
- **Lógica de vistas CR**: Left (player) vista desde atrás, Right
  (enemy) vista desde el frente — como en Clash Royale donde el
  jugador ve su propio bando de espaldas y al enemigo de cara
- **Sistema de skins**: cada choza tiene `*_alt.png` como skin
  alternativo (commits `8f4aa37` y `561dea3`)

---

### 3. Torres — sprite sheets de animación (4 imágenes)

| # | Estado | Archivo | Frames | Layout | Tamaño total |
|---|---|---|---|---|---|
| 1 | ✅ | `VolcanLeftTeamSprite.jpg` | 8 frames (erupción) | 4 cols × 2 filas | 1024×512 |
| 2 | ✅ | `VolcanRightTeamSprite.jpg` | 8 frames (erupción) | 4 cols × 2 filas | 1024×512 |
| 3 | ✅ | `ChozaLeftTeamSprite.jpg` | 6 frames (disparo) | 3 cols × 2 filas | 768×512 |
| 4 | ⚠️ | `ChozaRightTeamSprite.jpg.jpg` | 6 frames (disparo) | 3 cols × 2 filas | 768×512 |

**⚠️ Problema**: `ChozaRightTeamSprite.jpg.jpg` tiene **doble extensión `.jpg.jpg`**. Antes de integrar hay que renombrar a `.jpg`.

**Notas**:
- Se usan DESPUÉS de las estáticas (Fase 5 del plan de integración)
- Para usarlas en Unity: Sprite Editor → Slice tipo Grid 256×256
- `TowerView.cs` se extiende para cambiar sprite según frame actual cuando la torre ataca

---

### 4. Sprites de unidades / cartas (12 imágenes)

| # | Carta | Estado | Archivo |
|---|---|---|---|
| 1 | La Llorona | ✅ | `Resources/Sprites/Cards/la_llorona.png` (3 variantes en Downloads) |
| 2 | La Cegua | ❌ | NO GENERADO |
| 3 | El Cadejo | ❌ | NO GENERADO |
| 4 | El Pisiuicas | ❌ | NO GENERADO |
| 5 | El Duende | ❌ | NO GENERADO |
| 6 | La Mona | ❌ | NO GENERADO |
| 7 | La Muerte | ❌ | NO GENERADO |
| 8 | La Carreta | ❌ | NO GENERADO |
| 9 | La Tulevieja | ❌ | NO GENERADO |
| 10 | El Jinete Sin Cabeza | ❌ | NO GENERADO |
| 11 | El Malacrianza | ❌ | NO GENERADO |
| 12 | La Bruja | ❌ | NO GENERADO |

**⚠️ Realidad**: solo La Llorona tiene sprite. Las otras 11 cartas siguen con cuadrados de color placeholder hasta que se generen sus sprites.

**Para Phase 2 MVP**: el deck default usa 8 copias de `la_llorona` (modificable en el Inspector de `PlayerMatchController._deckCardIds`). Cuando se generen sprites de las otras cartas, agregar variedad cambiando el array.

**Variaciones disponibles de La Llorona** (en `/personajes/`):
- `LaLloronaPersonaje.jpg` — portrait de personaje completo
- `LaLloronaSprite.jpg` — sprite 1
- `LaLloronaSprite2.jpg` — sprite 2
- `LaLloronaFlotando.mp4` — video de validación (no se usa en juego)

---

## 📊 Progreso general

```
Arena:              ██████████ 100% (1/1)
Torres estáticas:   ██████████ 100% (4/4 + 2 alts)
Torres animación:   ██████████ 100% (4/4) [Fase 5 - opcional, no integradas]
Sprites unidades:   █░░░░░░░░░  8% (1/12, La Llorona)
```

**Bloqueante para Phase 2**: solo 1 de 12 sprites de unidades (La Llorona).
Las otras 11 cartas quedan con cuadrados de color placeholder en Phase 2.

---

## 🎯 Plan de integración (resumen)

### Orden recomendado

| Fase | Acción | Quién | Tiempo |
|---|---|---|---|
| 0 | Renombrar `ChozaRightTeamSprite.jpg.jpg` → `.jpg` | usuario | 10 seg |
| 1 | Crear carpetas `Sprites/Environment` y `Sprites/Cards` | Unity auto | 0 |
| 2 | Copiar archivos .jpg desde Downloads a Unity | usuario | 5 min |
| 3 | Configurar import settings (Texture Type, PPU, etc.) | usuario | 5 min |
| 4 | Renombrar sprites a convención (snake_case) | usuario | 2 min |
| 5 | Integrar arena + torres en código (TowerFactory, TowerView, ArenaController) | código (yo) | 30 min |
| 6 | Wirear sprites al `CardSO._artwork` de La Llorona | usuario en Inspector | 2 min |
| 7 | Test integración Fase 1-5 (arena + torres + Llorona vs Cegua con sprites reales) | juntos | 15 min |
| 8 | Generar los 11 sprites restantes | usuario en AI | variable |
| 9 | Wirear sprites de las otras 11 cartas | usuario en Inspector | 10 min |
| 10 | Integrar sprite sheets de animación (Fase 5 opcional) | código (yo) | 20 min |

---

## 📝 Convenciones de naming

Una vez en Unity, los archivos se renombran a **snake_case**:

```
Arena.jpg            → arena.jpg
VolcanLeftTeam.jpg   → volcano_left.jpg
VolcanRightTeam.jpg  → volcano_right.jpg
ChozaLeftTeam.jpg    → archer_tower_left.jpg
ChozaRightTeam.jpg   → archer_tower_right.jpg

LaLloronaPersonaje.jpg   → la_llorona.jpg
LaLloronaSprite.jpg      → la_llorona_alt.jpg   (alternativa)
LaLloronaSprite2.jpg     → la_llorona_alt2.jpg  (alternativa 2)
```

Los sprite sheets siguen el mismo patrón con sufijo `_sheet`:

```
VolcanLeftTeamSprite.jpg       → volcano_left_sheet.jpg
VolcanRightTeamSprite.jpg      → volcano_right_sheet.jpg
ChozaLeftTeamSprite.jpg        → archer_tower_left_sheet.jpg
ChozaRightTeamSprite.jpg.jpg   → archer_tower_right_sheet.jpg (renombrar primero)
```

---

## ⚠️ Issues conocidos

| # | Issue | Workaround |
|---|---|---|
| 1 | `ChozaRightTeamSprite.jpg.jpg` tiene doble extensión | Renombrar manualmente |
| 2 | Formato JPG (no PNG) — no soporta transparencia nativa | Configurar Alpha is Transparency en import settings o usar como JPG opaco con fondo magenta |
| 3 | Solo 1 de 12 sprites de unidades generados | Bloqueante para integración completa; opciones: (a) generar los 11 restantes con prompts ya escritos, (b) integrar solo La Llorona primero como piloto |
| 4 | Dimensiones reales de los JPGs no verificadas (asumimos las del prompt) | Verificar después de copiar a Unity |

---

## 🔄 Última actualización

2026-07-12 — inventario inicial creado tras la generación de las imágenes
del arena y las torres. Falta generar los 11 sprites restantes de las
cartas.