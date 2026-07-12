# PHASE 07 — Arte Final con IA Generativa

⏱️ **Tiempo estimado**: 2 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 06
➡️ **Habilita**: Phase 08

---

## 🎯 Goal

Las 12 cartas y las estructuras ambientales (torres, ambiente)
tienen **sprites finales generados con IA generativa**, normalizados
a 256x256 px con fondo transparente, en una **paleta unificada
nocturna**. Las animaciones básicas (idle, walk, attack, death) están
integradas. Visualmente, el juego se ve **coherente y atmosférico**.

---

## ✅ Acceptance Criteria

### Sprites generados

- [ ] **AC1**: Cada una de las 12 cartas tiene 3-5 variantes
  generadas con IA (DALL-E / Midjourney / Stable Diffusion)
- [ ] **AC2**: Cada variante fue curada: solo la mejor entra al juego
- [ ] **AC3**: Los 12 sprites finales están en `Assets/Sprites/Cards/`
- [ ] **AC4**: Todos los sprites son 256x256 px (tolerancia ±10px)
- [ ] **AC5**: Todos los sprites tienen fondo transparente (PNG con
  alpha)
- [ ] **AC6**: Todos los sprites se importan en Unity con pivot center
  y single sprite mode
- [ ] **AC7**: Pack-sprite de texturas PPU (pixels per unit) = 64

### Paleta unificada

- [ ] **AC8**: Paleta nocturna definida: violetas, azules, negros,
  acentos dorados/cálidos
- [ ] **AC9**: Todas las cartas usan esta paleta
- [ ] **AC10**: Las 4 estructuras ambientales (2 torres corona, 2
  torres aldea, plataforma central) tienen sprites consistentes
- [ ] **AC11**: Validación visual: las 12 cartas juntas se ven
  "del mismo juego", no 12 estilos diferentes

### Animaciones básicas

- [ ] **AC12**: Cada unidad tiene al menos 4 estados: idle, walk,
  attack, death (frames mínimos)
- [ ] **AC13**: Animaciones implementadas con Animation Clips
  configurados vía Animator Controller
- [ ] **AC14**: Las animaciones se reproducen según el estado
  interno (IDLE, MOVING, ATTACKING, DYING)
- [ ] **AC15**: Visual smoothing (transición suave entre estados)

### Integración

- [ ] **AC16**: Las Card `.asset` referencian los sprites finales
  (no placeholders)
- [ ] **AC17**: Los Prefabs de unidades tienen SpriteRenderer +
  Animator configurados
- [ ] **AC18**: Las torres tienen sprites finales
- [ ] **AC19**: Background/Tilemap tiene tilemap decorado
  (no es solo un color plano)

### Consistencia técnica

- [ ] **AC20**: Sin warnings de Texture Importer en consola
- [ ] **AC21**: Sin sobre-dimensionado de atlas (sprites siguen
  individuales)
- [ ] **AC22**: Tiempo de carga razonable (< 5s al abrir juego)

---

## 📦 Scope (In)

- 12 sprites de cartas (256x256, transparente)
- 4 sprites estructurales (torres, ambiente)
- Tilemap decorativo para arena
- Animaciones básicas (idle, walk, attack, death) para cada unidad
- Paleta unificada y validación visual
- Integración con los assets CardSO

## 🚫 Out of Scope

- ❌ Animaciones de mecánica especial (transformación Llorona etc.)
  en calidad alta — solo placeholders funcionan
- ❌ Efectos de partículas artísticos (gotas de agua, bruma detallada) —
  placeholders básicos
- ❌ Múltiples poses/expresiones por carta
- ❌ Animación facial
- ❌ Cinemáticas
- ❌ VFX avanzados
- ❌ Animaciones de UI (botones, transiciones) — Fase 9

---

## 📝 Tasks

### Generación

> **IMPORTANTE**: las decisiones de estilo visual ya están documentadas
> en [`Assets/Docs/ART_BIBLE.md`](../ART_BIBLE.md). No redefinir paleta,
> proporciones, contorno, ni siluetas aquí — usar ese documento como
> fuente única.

1. [ ] Leer [`Assets/Docs/ART_BIBLE.md`](../ART_BIBLE.md) completamente
2. [ ] Para cada carta, usar el **prompt maestro** definido en §12
   del ART_BIBLE + la información específica de la carta (silueta,
   color, elemento icónico) de la tabla §7
3. [ ] Generar 3-5 variantes por carta con DALL-E / Midjourney /
   Stable Diffusion
4. [ ] Guardar variantes en `Assets/Sprites/Raw/CardName_V{n}.png`
5. [ ] Aplicar el **Checklist §15** del ART_BIBLE para cada sprite
6. [ ] Validar el **Test de identidad** de §13 (silueta única +
   color dominante + elemento icónico en <0.5s)
7. [ ] Elegir mejor variante por carta
8. [ ] Generar 3-5 variantes para cada estructura ambiental (4
   estructuras)

### Post-procesado

7. [ ] Normalizar a 256x256 px (Photoshop o GIMP scriptable)
8. [ ] Quitar fondo (background remover o mage.ai)
9. [ ] Exportar PNG con alpha
10. [ ] Importar en Unity con configuración correcta
11. [ ] Ajustar pivot a center

### Animaciones

12. [ ] Identificar frames clave por estado (idle, walk, attack,
    death) para cada carta
13. [ ] Crear Animation Clips por estado (4 clips mínimo por unidad)
14. [ ] Configurar Animator Controller con transiciones
15. [ ] Asignar Animation Clips a cada Prefab

### Integración

16. [ ] Asignar sprite a CardSO via Inspector
17. [ ] Verificar visualmente en escena
18. [ ] Validar consistencia de paleta (todas las cartas juntas
    en una sola imagen)
19. [ ] Tilemap decorativo: 3-5 tiles únicos (pasto, agua, sendero,
    tierra, piedra)
20. [ ] Background ambiental (cielo nocturno con luna)

---

## 🧪 Tests / Validation

### Validation automática (scripts Unity Editor)

```csharp
// AssetPostprocessor que verifica:
// - Cada sprite en 256x256
// - Alpha correcto
// - Formato sin compression artefacts
[InitializeOnLoad]
public class SpriteValidator
{
    static SpriteValidator()
    {
        EditorApplication.delayCall += ValidateAllCards;
    }

    static void ValidateAllCards()
    {
        var paths = AssetDatabase.FindAssets("t:Sprite",
            new[] { "Assets/Sprites/Cards" });
        foreach (var path in paths)
        {
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(
                AssetDatabase.GUIDToAssetPath(path));
            if (tex.width != 256 || tex.height != 256)
                Debug.LogWarning($"Invalid sprite size: {path}");
        }
    }
}
```

### Validación manual

- [ ] Las 12 cartas se ven visualmente consistentes (mismo "estilo")
- [ ] Paleta nocturna dominada (no colores cálidos fuera de acentos)
- [ ] Cada carta es identificable (no se confunden entre sí)
- [ ] Las animaciones funcionan (cada estado visible al jugarla)
- [ ] Las torres tienen sprites creíbles (aldea + corona)
- [ ] El fondo (arena) tiene textura, no es plano
- [ ] No hay sprite que se vea "mal renderizado" (recortes mal,
  bordes sucios)
- [ ] Sin warnings en Console al cargar juego

---

## 📋 Validation Checklist

- [ ] AC1-AC22 ✅
- [ ] Las 12 cartas visualmente validadas en una grilla
- [ ] Al menos 1 amigo externo opina "el estilo está chévere"
- [ ] Animaciones suaves al jugar 5 min
- [ ] Sin crashes por assets faltantes
- [ ] Performance OK con todos los sprites cargados

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| IA genera resultados muy variables | Alto | Múltiples variantes; curación estricta |
| Licencias IA (DALL-E, MJ) para uso comercial | Medio | Documentar licencia; si comercial, validar términos |
| Diferencia visual entre cartas (estilo inconsistente) | Alto | Plantillas de prompt consistentes (mismo prefijo de estilo) |
| Tiempo de generación alto | Bajo | Generar en paralelo; no esperar todas a la vez |
| Post-procesar manualmente muchas imágenes es lento | Medio | Scripts PSD/GIMP o mage.ai batch |
| Arte no se ve "tico" sino genérico | Alto | Prompt específico: "Costa Rican folklore", "tropical night", etc. |
| Background remover deja bordes sucios | Bajo | Manual touch con Photoshop si crítico |
| 256x256 muy pequeño para detalle | Bajo | Si necesita más detalle, 512x512 OK |

---

## 💾 Commits esperados

```bash
chore: define visual style palette and prompts
feat(sprites): add 12 card sprites (256x256, transparent)
feat(sprites): add 4 environment sprites (towers, platform)
feat(sprites): add tilemap decoration sprites
feat(animation): add 4 AnimationClips per unit (idle, walk, attack, death)
feat(animation): add Animator Controller with state transitions
feat(cards): link final sprites to Card .asset files
feat(prefabs): update prefabs with final sprites and animators
feat(editor): add SpriteValidator postprocessor
test(validation): manual visual check by 2+ reviewers
docs(phase-07): mark phase as completed
```

---

## 📤 Deliverable

> "Visualmente, el juego está pulido. Las 12 cartas tienen sprites
> nocturnos atmosféricos generados con IA, en una paleta
> unificada. Las torres y el ambiente tienen tilemaps decorativos.
> Las unidades tienen animaciones funcionales. Un observador
> externo diría 'esto parece un juego indie pulido, no un
> prototipo'."

---

## 🔗 Next Phase

➡️ **PHASE 08**: Audio (música ambiental, SFX, sliders)

---
