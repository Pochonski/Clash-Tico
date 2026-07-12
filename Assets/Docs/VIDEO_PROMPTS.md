# VIDEO PROMPTS — La Llorona (para Luma / Runway / Pika)

> Documento de **prompts de animación** para validar visualmente cómo
> se vería La Llorona en movimiento antes de invertir tiempo en
> frame-by-frame manual.
>
> **No son para producción final** — la animación real del juego se
> hace en Aseprite para mantener outline gruesa, estilo consistente y
> pixel-perfect (ver [`ART_BIBLE.md §12.7`](./ART_BIBLE.md)).
>
> Estos prompts son para **validación rápida** (1-2 horas, ~$5-15 USD)
> de cómo se siente el personaje en movimiento.

---

## Cómo usarlos

### Workflow

```
1. Sprite individual de La Llorona (256x256 PNG transparente)
        ↓
2. Subir a Luma Dream Machine / Runway Gen-3 / Pika
        ↓
3. Pegar uno de los 5 prompts de abajo
        ↓
4. Generar clip 4 segundos
        ↓
5. Repetir para los 5 estados
        ↓
6. Concatenar clips en DaVinci Resolve / CapCut / Premiere
        ↓
7. Video final: 5 clips × 4s = 20-25 segundos con todas las poses
```

### Configuración recomendada en cada herramienta

| Parámetro | Valor |
|-----------|-------|
| Duración del clip | 4 segundos |
| Aspect ratio | 1:1 (cuadrado, para sprite) |
| FPS | 24 (estándar video) o 30 (juego) |
| Resolución | 1024×1024 (mínimo) o 2048×2048 (recomendado) |
| Motion strength | Medium (no demasiado para no destruir outline) |
| Cámara fija | **Sí** (la cámara NO se mueve — el personaje es el que anima) |

---

## ⚠️ Lecciones aprendidas (errores reales encontrados)

### Error 1 — "Starts from ground, then floats up"

**Síntoma**: la IA interpreta "floating gently up and down" como "el
character está parado en el suelo y luego sube".

**Causa**: el prompt no dejaba claro que el personaje **ya está
flotando desde el inicio**.

**Fix**: especificar **"who is ALREADY floating slightly above the
ground at the start of the video"** + **"There is NO ground plane
visible underneath her"** + **"she does NOT start standing on the
ground"**.

### Error 2 — "Starts still, then moves"

**Síntoma**: la IA interpreta "moving forward" como "starts still and
starts walking".

**Fix**: especificar **"who is ALREADY walking (subtle bobbing motion
continuing throughout)"** + **"she does NOT start standing on the
ground — she starts mid-air, mid-stride"**.

### Cómo evitar nuevos errores similares

Reglas generales al construir cualquier prompt de animación:

1. **Anclar el estado inicial explícitamente**: "ALREADY floating",
   "ALREADY casting", "ALREADY dying"
2. **Nunca decir qué hace el personaje a lo largo del video** sin
   decir qué hace al **inicio**
3. **Negar lo que NO quieres** explícitamente: "there is NO ground
   plane", "she does NOT start standing"
4. **Si la pose es específica** (ATTACK T-pose, DEATH translucent),
   decirla como estado inicial antes de la animación

### ⚠️ Reglas críticas para AI video

- La **cámara debe estar fija** (top-down sin moverse)
- **NO agregar zoom / pan / dolly** (destruye coherencia top-down)
- El **outline debe mantenerse** (si se pierde, el video no sirve para el juego)
- **Pedir motion strength bajo** al principio; si no se ve, subir

---

## 5 Prompts de animación

### 🎬 Prompt 1 — IDLE (idle floating / hovering)

**Uso**: estado idle, válido para preview de "ella está quieta flotando"

⚠️ **Lección aprendida**: la primera versión decía "floating gently 
up and down in place" pero el modelo interpretaba "starts standing, 
then rises up". El fix: dejar explícito que la Llorona **arranca 
flotando** (no desde el suelo).

```
A single female ghost spirit character who is ALREADY floating 
slightly above the ground at the start of the video (she does NOT 
start standing on the ground — she starts in the air), viewed from 
directly above (top-down camera, fixed camera that does NOT move). 
She is wearing a tattered ghostly white dress with ragged hem, long 
flowing black hair with blue-tinted tips, pale white-cyan skin, 
hands relaxed at her sides. A glowing cyan/blue mist aura swirls 
gently and continuously around her feet (always present, NOT 
expanding outward — she is idle). Her hair and dress drift gently 
as if underwater. Subtle floating motion continues throughout: she 
oscillates gently in place — moving up a few pixels then down a few 
pixels in a slow continuous loop, ALWAYS in the air, NEVER touching 
the ground. The cyan/blue mist at her feet breathes brighter then 
dimmer in sync with her floating motion but does NOT expand or 
contract horizontally. Camera is locked in top-down view. Style: 
hand-painted game art, painted digital, limited palette (white 
dress, black hair, cyan/blue mist), bold black outline preserved. 
Maintain the artwork style without dramatic changes to the 
character. There is NO ground plane visible underneath her — she is 
in the air, surrounded only by her mist aura.
```

### 🎬 Prompt 2 — WALK (gentle forward bobbing)

**Uso**: estado walk, simulando avance sutil desde top-down

⚠️ **Misma lección aprendida**: reforzar que el character **ya está**
flotando + caminando desde el inicio. No aparece de nuevo, no se
eleva desde el suelo.

```
A single female ghost spirit character who is ALREADY floating 
slightly above the ground and ALREADY walking (subtle bobbing 
motion continuing throughout), viewed from directly above (top-down 
camera, fixed camera that does NOT move). She does NOT start 
standing on the ground — she starts mid-air, mid-stride. She is 
wearing a tattered ghostly white dress with ragged hem, long flowing 
black hair with blue-tinted tips, pale white-cyan skin, hands 
slightly in walking pose (open palms). The character sways gently 
side-to-side (small lateral movement suggesting walking) and her 
body bobs up and down a few pixels in walking rhythm. The camera 
does NOT follow her — she stays near the center of the frame while 
swaying, and the background is static. Hair and dress drift gently 
backward (away from camera direction, showing motion trail). The 
cyan/blue mist at her feet kicks up slightly behind her feet, 
pulsing stronger on each step. Subtle bobbing motion only — no big 
displacement, no zoom, no rotation. Style: hand-painted game art, 
painted digital, limited palette, bold black outline preserved. 
Maintain the artwork style. Camera is locked in top-down view. 
There is NO ground plane visible underneath her — she is in the air.
```

### 🎬 Prompt 3 — ATTACK (aura expanding outward)

**Uso**: estado attack, el "Llanto Fantasmal" emitiendo una aura

```
A single female ghost spirit character casting an ability, viewed 
from directly above (top-down camera, fixed camera that does NOT 
move). She is wearing a tattered ghostly white dress with ragged 
hem, long flowing black hair with blue-tinted tips, pale white-cyan 
skin. She has both arms outstretched HORIZONTALLY to both sides at 
shoulder height (T-pose variation). An EXPANDING CIRCULAR cyan/blue 
mist aura radiates outward away from her hands and feet in all 
directions, then contracts back, then expands again — pulsing breath 
of energy. The expanding aura visibly fills more of the frame with 
each pulse. Her hair and dress flow outward away from her body 
during the expansion, then settle during contraction. Her eyes are 
OPEN looking directly at the camera (which is above her). The 
animation shows 2 clear pulses of the expanding aura. Style: 
hand-painted game art, painted digital, limited palette, bold black 
outline preserved. Camera is locked in top-down view.
```

### 🎬 Prompt 4 — HIT (impact shake + mist disturbance)

**Uso**: estado hit, momento de recibir daño

```
A single female ghost spirit character reacting to impact, viewed 
from directly above (top-down camera, fixed camera that does NOT 
move). She is wearing a tattered ghostly white dress with ragged 
hem, long flowing black hair with blue-tinted tips, pale white-cyan 
skin, body slightly recoiling, eyes squeezed shut, mouth open in 
discomfort. She receives an impact: the entire character shimmers 
and shakes subtly for a moment, with brief white/cyan sparkles 
appearing around her silhouette. The cyan/blue mist at her feet 
gets disturbed/dispersed for a moment then returns to baseline. 
Her hair and dress compress inward then return. After the impact, 
she slightly staggers (subtle left-right motion) before recovering 
to her idle pose. Style: hand-painted game art, painted digital, 
limited palette, bold black outline preserved. Camera is locked in 
top-down view.
```

### 🎬 Prompt 5 — DEATH (ethereal dissolve upward)

**Uso**: estado death, momento de desaparecer / elevarse

```
A single female ghost spirit character dissolving away / ascending 
to the spirit world, viewed from directly above (top-down camera, 
fixed camera that does NOT move). She is wearing a tattered ghostly 
white dress with ragged hem, long flowing black hair with blue-tinted 
tips, pale white-cyan skin. Her body is becoming increasingly 
TRANSLUCENT, FADING from her feet UPWARD. Her dress and hair LIFT 
upward away from her body as if being pulled by an invisible force 
into the camera direction. Cyan/blue mist spiral particles float 
upward from her body throughout the animation. Her expression is 
SERENE and ACCEPTING (eyes still downcast but mouth slightly soft 
and peaceful, no pain). The animation shows the character becoming 
more and more translucent from the bottom up, with cyan particles 
floating up, until her silhouette is barely visible — then she has 
dissolved. This is the moment of death/despawn/return-to-spirit-
world. Dignified, not violent. Style: hand-painted game art, painted 
digital, limited palette, bold black outline preserved (slowly 
fading the outline too as she dissolves). Camera is locked in 
top-down view.
```

---

## 📋 Checklist de validación por clip

Antes de aceptar un clip de AI video, validar:

- [ ] ¿El character sigue siendo **La Llorona** o cambió el diseño?
- [ ] ¿La cámara se mantuvo **fija en top-down** o se movió?
- [ ] ¿Se **mantuvo el outline** negro grueso?
- [ ] ¿La **paleta cyan/white** se mantuvo?
- [ ] ¿La pose específica (idle/attack/hit/etc.) se lee claramente?
- [ ] ¿El movimiento es **suave y consistente** durante 4s?

Si falla algún punto, **regenerar el clip** ajustando el prompt
específico del issue (sin tocar el character design).

---

## 💡 Tips para mejores resultados

### Top-down video es raro para AI

La mayoría de AI video generators asumen vista lateral. Tips:

1. **Empezá con prompts cortos** (los de arriba son largos para máximo detalle, pero podés probar versiones cortas primero)
2. **Usá "top-down camera, fixed, looking directly down"** al principio
3. **Si top-down no funciona**, prueba vista frontal directa — la mayoría de personajes frontales se animan mejor
4. **Luma Dream Machine** suele ser más estable con sprites planos que Runway

### Si el modelo cambia el character design

Probá agregar al final del prompt:

```
Maintain the EXACT character: same dress, same hair, same skin tone, 
same expression, same colors. DO NOT add, remove, or change ANY 
character feature. Same hand-painted style, same outline.
```

### Backup plan: usar solo 1 imagen estática

Si el video no funciona con ninguna configuración, siempre podés:

1. Renderizar los 5 frames estáticos en secuencia con un editor
2. Agregar transiciones de fade / zoom suave entre frames
3. Exportar como video con música o SFX

Esto sigue siendo valioso como preview, incluso sin animación real.

---

## 📚 Documentos relacionados

- [`ART_BIBLE.md`](./ART_BIBLE.md) — Estilo visual, character design, paleta
- [`ART_BIBLE.md §12.6`](./ART_BIBLE.md) — Prompts de sprite-sheet y 5 key-pose individuales
- [`02-CARDS-CATALOG.md`](./02-CARDS-CATALOG.md) — Detalle mecánico de La Llorona
- Pipeline de producción real (Aseprite → Unity) → se documentará cuando lleguemos a Fase 3+

---

**Última actualización**: setup inicial del proyecto (Fase 0)
