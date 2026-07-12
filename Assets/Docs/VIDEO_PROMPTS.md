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

### Error 3 — "Background added even when you said not to"

**Síntoma**: la IA agrega fondo estático aunque el prompt dice "no
background". Especialmente cuando el prompt tiene la palabra
"background" en él (incluso en negativo).

**Causa raíz**: la palabra **"background"** dispara al modelo a
generar uno. Decir "no background" aún así lo activa (modelos leen
mejor positividad que negación de palabras visuales).

**Fix**:
1. **Eliminar TODA mención de "background"** del prompt (incluso
   "the background is static" lo genera). Sustituir por frases
   como "isolated character", "only thing in the frame",
   "surrounded by uniform color".
2. Usar una **lista larga de exclusiones**: NO background, NO scenery,
   NO environment, NO ground plane, NO landscape, NO sky, NO floor,
   NO walls, NO horizon, NO objects, NO foliage, NO atmosphere.
3. Reforzar **"the character is the ONLY thing in the frame"** que
   es una prohibición visual explícita.

### Error 4 — "Stays in place instead of walking"

**Síntoma**: la IA deja al personaje en el centro del frame sin
desplazarse, o solo con movimiento sutil de bobbing.

**Causa**: "stays near center of the frame" o "bobs up and down" no es
una caminata, es un idle con bobbing.

**Fix**:
- Ser explícito: **"she continuously moves across the frame from
  one side toward the other side in a CLEAR walking direction"**
- Indicar la dirección: **"from left to right, or from top to
  bottom"**
- Aclarar **"NOT just bobbing in place, NOT just standing still,
  NOT just swaying"** (negaciones específicas)

### Error 5 — "Back view (we see her back)"

**Síntoma**: la IA muestra al personaje caminando de ESPALDAS (la
cara NO es visible). El usuario ve "la espalda del personaje".

**Causa raíz**: convención estándar de AI video es "persona caminando
por una escena lateral — la cámara sigue al personaje desde atrás".
También: si especificás solo "walking from upper to lower", el modelo
interpreta que la cámara está adelante del personaje (mirándolo desde
atrás) en lugar de arriba.

**Fix**:
1. **Caminar HACIA la cámara** en lugar de "across the frame":
   **"walking TOWARD THE VIEWER (from the upper portion of the frame
   toward the lower portion, getting closer to the camera position
   which is OVER her in top-down view)"**
2. **Reforzar MUCHAS VECES que vemos su FRENTE**:
   "The character is FACING THE CAMERA the entire time — we see
   her FACE looking up at us, her FRONT (chest, hands open palms
   forward toward us)"
3. **Negar explícitamente**: "NEVER her back. NEVER from behind.
   NEVER from profile / side view. NEVER 3/4 angle."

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
5. **🚫 NO uses la palabra "background"** en ningún prompt. Usa
   "isolated", "only thing", "surrounded by uniform color"
6. **Hacé que la dirección del movimiento sea clara**: "left to
   right", "top to bottom". "Moving forward" es ambiguo
7. **Anclar la cámara al inicio y al final** del prompt ("Camera
   is locked in top-down view, never moves, never zooms")
8. **Diferenciar "stays in place" de movimiento**: si querés que se
   mueva, decí "across the frame", "from one side to the other"
9. **Diferenciar "bobbing" de "walking"**: si querés avanzar,
   especificá desplazamiento de la posición
10. **Para que el personaje SE VEA DE FRENTE**: caminá HACIA la
    cámara (no "across the frame"). Decí **"we see her FACE, her
    FRONT, her open palms toward us"** múltiples veces. Negá
    explícitamente: "NEVER her back, NEVER from behind, NEVER 3/4"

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

### 🎬 Prompt 2 — WALK (walking toward camera, front-facing)

**Uso**: estado walk, simulando avance claro desde top-down

⚠️ **Triple lección aprendida** (errores reales del usuario):
1. "She stays near the center of the frame while swaying" — la IA
   interpretó como "stays in place", no caminó hacia adelante. Fix:
   decir **explícitamente que se mueve a través del frame**.
2. "The background is static" — la IA agregó un background fijo
   en lugar de ignorarlo. Fix: **eliminar TODA referencia a
   "background"**.
3. "Walking left to right" — la IA generó vista de ESPALDAS
   (la convención de video es caminando alejándose, de espaldas).
   Fix: **caminar HACIA la cámara (de frente)**, especificando que
   siempre vemos su CARA / FRENTE / palmas abiertas hacia nosotros,
   NUNCA su espalda.

```
A single female ghost spirit character who is walking TOWARD THE 
VIEWER throughout the entire video (she continuously moves from 
the upper portion of the frame toward the lower portion, getting 
closer to the camera position which is OVER her in top-down view), 
viewed from DIRECTLY ABOVE in a TOP-DOWN / BIRD'S EYE camera view 
(camera pointing straight down at her). FIXED camera that does NOT 
move. The character is FACING THE CAMERA the entire time — we see 
her FACE looking up at us, her FRONT (chest, hands open palms 
forward toward us), her eyes visible, her expression visible. 
NEVER her back. NEVER from behind. NEVER from profile / side view. 
NEVER 3/4 angle. STRICTLY front view from above, like a Clash Royale 
character sprite. She is wearing a tattered ghostly white dress 
with ragged hem, long flowing black hair with blue-tinted tips, 
pale white-cyan skin, hands with palms open and slightly forward 
(reaching toward camera/upward), arms swinging slightly with each 
step in a walking rhythm. Her legs visibly alternate forward and 
back as she walks toward us (visible from above as alternating 
left/right leg positions, not side-view stride). Her hair and 
dress flow gently DOWNWARD (toward camera, away from upper portion, 
showing motion trail of someone coming toward us). The cyan/blue 
mist at her feet gets slightly denser as she gets closer. Throughout 
the entire 4 seconds the walking motion is steady and continuous — 
she is clearly walking TOWARD US, NOT standing still, NOT just 
bobbing. The character is the ONLY thing in the frame, isolated, 
surrounded only by a uniform plain solid color (the same color 
throughout, no movement, no scenery shifting). There is NO scenery, 
NO environment, NO ground plane visible underneath her, NO sky, NO 
floor, NO walls, NO horizon, NO objects, NO foliage, NO atmosphere, 
NO scenery at all. Style: hand-painted game art, painted digital, 
limited palette (white dress, black hair, cyan/blue mist), bold 
black outline preserved. Camera is locked in top-down view, never 
moves, never zooms, never rotates, never pans.
```

### 🎬 Prompt 3 — ATTACK (aura expanding outward)

**Uso**: estado attack, el "Llanto Fantasmal" emitiendo una aura

```
A single female ghost spirit character who is ALREADY casting an 
ability (she starts in the casting pose, NOT standing idle, NOT 
floating idle), viewed from directly above (top-down camera, fixed 
camera that does NOT move). She is wearing a tattered ghostly white 
dress with ragged hem, long flowing black hair with blue-tinted tips, 
pale white-cyan skin. She has both arms outstretched HORIZONTALLY 
to both sides at shoulder height (T-pose variation, this is her 
casting pose throughout). An EXPANDING CIRCULAR cyan/blue mist aura 
radiates outward away from her hands and feet in all directions, 
then contracts back, then expands again — pulsing breath of energy. 
The expanding aura visibly fills more of the frame with each pulse. 
Her hair and dress flow outward away from her body during the 
expansion, then settle during contraction. Her eyes are OPEN looking 
directly at the camera (which is above her). The animation shows 
2 clear pulses of the expanding aura. Style: hand-painted game art, 
painted digital, limited palette, bold black outline preserved. The 
character is the ONLY thing in the frame — isolated, surrounded 
only by a uniform plain solid color. There is NO scenery, NO 
environment, NO objects, NO ground plane visible. Camera is locked 
in top-down view, never moves, never zooms.
```

### 🎬 Prompt 4 — HIT (impact shake + mist disturbance)

**Uso**: estado hit, momento de recibir daño

```
A single female ghost spirit character who is ALREADY being hit 
(she starts in the hit-reaction pose, NOT standing idle), viewed 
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
to her idle pose. The character is the ONLY thing in the frame — 
isolated, surrounded only by a uniform plain solid color. There 
is NO scenery, NO environment, NO objects, NO ground plane visible. 
Camera is locked in top-down view, never moves, never zooms.
```

### 🎬 Prompt 5 — DEATH (ethereal dissolve upward)

**Uso**: estado death, momento de desaparecer / elevarse

```
A single female ghost spirit character who is ALREADY dying / 
dissolving (she starts in mid-fade, NOT standing solid), viewed 
from directly above (top-down camera, fixed camera that does NOT 
move). She is wearing a tattered ghostly white dress with ragged 
hem, long flowing black hair with blue-tinted tips, pale white-cyan 
skin. Her body is becoming increasingly TRANSLUCENT, FADING from 
her feet UPWARD. Her dress and hair LIFT upward away from her body 
as if being pulled by an invisible force into the camera direction 
(upward, toward the viewer). Cyan/blue mist spiral particles float 
upward from her body throughout the animation. Her expression is 
SERENE and ACCEPTING (eyes still downcast but mouth slightly soft 
and peaceful, no pain). The animation shows the character becoming 
more and more translucent from the bottom up, with cyan particles 
floating up, until her silhouette is barely visible — then she has 
dissolved. This is the moment of death/despawn/return-to-spirit-
world. Dignified, not violent. The character is the ONLY thing in 
the frame — isolated, surrounded only by a uniform plain solid 
color. There is NO scenery, NO environment, NO objects, NO ground 
plane visible. The outline slowly fades as she dissolves. Camera 
is locked in top-down view, never moves, never zooms.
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
