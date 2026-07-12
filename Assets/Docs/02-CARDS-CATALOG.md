# 02 — Catálogo de Cartas (12 Leyendas del Folklore CR)

> **Importante**: este documento es la **fuente única de verdad** del
> comportamiento de cada carta. Si en el código algo no coincide con lo
> que dice aquí, hay un BUG.
>
> **Regla de oro**: cada carta tiene **1 habilidad principal** + como
> mucho **1 pasiva simple**. Si necesitamos más adelante, lo agregamos.
> Ver [`08-CLASSES.md`](./08-CLASSES.md) para la clasificación.

## Información general

- **Total de cartas**: 12
- **Mazo por jugador**: 8 cartas (puedes repetir cartas en tu mazo)
- **Costo máximo**: 6 elixir
- **Costo mínimo**: 2 elixir
- **Estructuras**: solo La Carreta sin Bueyes

---

## Tabla resumen

| # | Nombre | Costo | Clase | Habilidad principal | Pasiva |
|---|--------|-------|-------|--------------------|--------|
| 1 | La Llorona | 4 | Tanque | Aura slowdown 3 tiles | Charco de lágrimas al morir (2s) |
| 2 | La Cegua | 3 | Asesino | Transformación humana→monstruosa | — |
| 3 | El Cadejo | 5 | Tanque | Aura de protección a aliados | — |
| 4 | El Pisiuicas | 6 | Luchador | Pacto de curación cada 3 golpes | — |
| 5 | El Duende | 2 | Invocador | Spawn duendecito cada 4s (max 3) | — |
| 6 | La Mona | 3 | Luchador | Rugido AoE: empujón + aturdimiento | — |
| 7 | La Muerte | 5 | Tanque mágico | Resurrección (1 vez) | — |
| 8 | La Carreta | 4 | Estructura | Spawn 2 bueyes fantasma cada 6s | — |
| 9 | La Tulevieja | 4 | Soporte | Raíces enraizantes cada 7s | — |
| 10 | El Jinete Sin Cabeza | 5 | Tanque montado | Carga de 3 tiles al spawn + cada 10s | — |
| 11 | El Malacrianza | 6 | Luchador | Carga inicial + Pisotón AoE cada 12s | — |
| 12 | La Bruja | 4 | Mago | Cohete ranged + Conjuro AoE cada 10s | — |

---

## #1 — La Llorona (4 elixir) | Tanque

**Clase**: Tanque | **Coste**: 4 | **Tipo**: Unidad
**Lore**: espíritu femenino que busca a sus hijos perdidos. Camina por
riberas de ríos llorando.

### Concepto visual
Espíritu flotante con vestimenta rasgada y cabello negro largo. Camina
arrastrando los pies. **Niebla azul visible** alrededor (visualización
del aura de ralentización).

### Perfil de combate
- **HP**: alto (1400)
- **Movimiento**: lento
- **Rango**: cuerpo a cuerpo
- **Daño**: medio (80)
- **Velocidad de ataque**: 1.5s/golpe

### Habilidad principal — "Llanto Fantasmal" (Aura pasiva)
- Radio de **3 tiles** alrededor
- Enemigos dentro del aura: **-25% velocidad de movimiento**
- Persiste mientras La Llorona esté viva
- **Visual**: niebla azul claro en suelo, visible siempre

### Pasiva — "Charco de lágrimas" (al morir)
- Al morir deja un **charco de agua/lágrimas** en su posición
- Persiste **2 segundos**
- Enemigos que lo pisan: **-20% velocidad** (debuff corto)

---

## #2 — La Cegua (3 elixir) | Asesino

**Clase**: Asesino | **Coste**: 3 | **Tipo**: Unidad
**Lore**: mujer hermosa de día, bestia equina de noche. Asusta hombres
infieles y borrachos. Aroma de azahar confunde.

### Concepto visual
Mitad mujer (torso arriba) mitad bestia equina (cuerpo abajo). Cara
distorsionada con sonrisa seductora y ojos que brillan. Al galope.

### Perfil de combate
- **HP**: medio (600)
- **Movimiento**: humano MUY rápido (2x); monstruosa lento
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: humano casi nada; monstruoso devastador

### Habilidad principal — "Cambiaformas" (ciclo de vida)
**Forma humana** (al spawnear, hasta que toque un enemigo):
- Apariencia: mujer de vestido largo
- Velocidad: **MUY rápida (2x)**
- Enemigos **no la detectan** hasta estar a 2 tiles de distancia (no aggroe)
- Daño: casi cero
- Va directo hacia la torre/aldea más cercana

**Transformación** (al primer contacto con cualquier enemigo):
- Animación 1-1.5s con grito (1 sola vez por unidad)
- Velocidad: **60%** de la forma humana (mucho más lenta)
- HP: **-15%** (la transformación le cuesta vida)
- Daño: ALTO (primer golpe devastador)
- Cambia sprite a forma monstruosa

### Pasiva — ninguna
Su transformación ES la habilidad. Sin extras.

### Visual
- Aura tenue mientras camina en forma humana
- Onda expansiva roja al momento de la transformación
- Sombra oscurecida después de transformación

---

## #3 — El Cadejo (5 elixir) | Tanque

**Clase**: Tanque | **Coste**: 5 | **Tipo**: Unidad
**Lore**: perro fantasmal que cuida a los caminantes. Ataca a pecadores,
protege a los buenos.

### Concepto visual
Perro fantasmal grande con collar de cruces, ojos rojos brillantes. Pelo
desgreñado. **Aura dorada** alrededor (visualización del buff).

### Perfil de combate
- **HP**: muy alto (1500)
- **Movimiento**: medio
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: medio (90)
- **Velocidad de ataque**: 1.2s/golpe

### Habilidad principal — "Aura de Protección" (pasiva constante)
- Radio de **2 tiles** alrededor
- Aliados dentro: **+15% HP máximo**
- Persiste mientras El Cadejo esté vivo
- **Visual**: aura dorada circular alrededor de El Cadejo

### Pasiva — ninguna
Mantener el aura simple y obvia.

### Al morir
- Se disuelve en niebla
- Aura desaparece instantáneamente (efecto mecánico claro)

---

## #4 — El Pisiuicas (El Diablo) (6 elixir) | Luchador (Win Condition)

**Clase**: Luchador | **Coste**: 6 (cara) | **Tipo**: Unidad
**Lore**: el diablo tico engaña con promesas. Pacta con mortales. Cumple
a medias.

### Concepto visual
Humanoide oscuro con cuernos, pezuñas, capa con forro rojo que
arrastra fuego. Ojos de brasas. Sonrisa maliciosa. Sable en mano.

### Perfil de combate
- **HP**: alto (1200)
- **Movimiento**: medio
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: alto (160)
- **Velocidad de ataque**: 1.0s/golpe

### Habilidad principal — "Pacto Diabólico" (cada 3 golpes)
- Animación 0.8s con firma de "contrato"
- Se cura **10% del HP máximo**
- **Visual**: **sello de fuego rojo brillante** aparece en el suelo al firmar
- Si HP <50%: el Pacto se vuelve cada **2 golpes** en lugar de 3

### Pasiva — ninguna
El Pacto ya es suficientemente característico.

### Al morir
- Desaparece entre llamas con grito distorsionado
- Sello roto en el suelo (visual sin efecto mecánico)

---

## #5 — El Duende (2 elixir) | Invocador

**Clase**: Invocador | **Coste**: 2 (cheap) | **Tipo**: Unidad
**Lore**: pequeño ser travieso de las leyendas rurales. Practica
brujería menor. Roba gallinas.

### Concepto visual
Pequeño ser jorobado con sombrero cónico, ojos amarillos enormes,
sonrisa de dientes afilados, pantalón remendado. 60% del tamaño normal.
Lleva un **saco** en la espalda.

### Perfil de combate
- **HP**: muy bajo (300)
- **Movimiento**: rápido
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: bajo (30)
- **Velocidad de ataque**: 0.6s/golpe

### Habilidad principal — "Saco de Criaturas" (cada 4s)
- Suelta un **duendecito** en una tile cercana (al lado o detrás)
- Duendecito: HP muy bajo, daño bajo, cuerpo a cuerpo
- Máximo **3 duendecitos vivos** a la vez (los viejos se desvanecen)
- **Visual**: el saco en su espalda se abre y aparece un duendecito

### Pasiva — ninguna

### Al morir
- Grito agudo distorsionado
- Suelta su sombrero al suelo 3s (visual)

---

## #6 — La Mona (3 elixir) | Luchador

**Clase**: Luchador | **Coste**: 3 | **Tipo**: Unidad
**Lore**: mono encantado grande y aterrador. Pelaje oscuro, ojos rojos
brillantes, brazos largos. Asusta viajeros de noche.

### Concepto visual
Mono grande aterrador con pelaje oscuro, ojos rojos brillantes, colmillos
largos, brazos muy largos. Camina como gorila.

### Perfil de combate
- **HP**: alto (1100)
- **Movimiento**: medio-rápido
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: alto (130)
- **Velocidad de ataque**: 1.0s/golpe

### Habilidad principal — "Rugido Terrorífico" (cada 8s)
- Rugido en radio de **2.5 tiles**
- Efectos a enemigos en radio:
  - **Empujón**: 1 tile de retroceso (knockback)
  - **Aturdimiento**: 1.5 segundos sin moverse ni atacar
- **Visual**: **onda expansiva azul/roja** visible desde La Mona

### Pasiva — ninguna

### Al morir
- Cae al suelo convertida en silueta de mujer brevemente (visual)
- Aura de terror en suelo 1.5s (visual)

---

## #7 — La Muerte (5 elixir) | Tanque mágico

**Clase**: Tanque | **Coste**: 5 | **Tipo**: Unidad
**Lore**: la Parca. Invoca su guadaña y regresa una vez de la muerte.

### Concepto visual
Figura encapuchada negra totalmente cubierta con túnica y guadaña.
Capucha tiene rostro esqueleto dentro. Flota sobre el suelo.

### Perfil de combate
- **HP**: alto (1200)
- **Movimiento**: lenta (flota)
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: alto (140)
- **Velocidad de ataque**: 1.5s/golpe

### Habilidad principal — "Resurrección" (1 vez por batalla)
- Primera vez que llega a 0 HP: **NO muere**
- Animación 1.5s con capucha echándose hacia atrás
- Restaura **40% del HP máximo**
- Tras resucitar: gana **5s de furia** (ataques +30% velocidad, +20% daño)
- **Visual**: aura violeta, silueta que se levanta del suelo
- Segunda vez que llegue a 0 HP: **muerte definitiva**

### Pasiva — ninguna
La Resurrección es suficiente.

### Al morir definitivo
- Desaparece en humo negro con risa distorsionada
- Túnica cae al suelo y se desintegra

---

## #8 — La Carreta sin Bueyes (4 elixir) | Estructura

**Clase**: Estructura | **Coste**: 4 | **Tipo**: Estructura (no se mueve)
**Lore**: carreta fantasmal que aparece en caminos rurales. Llega
empujada por bueyes invisibles. ¿O tal vez sola?

### Concepto visual
Carreta de madera antigua con ruedas altas y desgastadas, lona o toldo
encima rasgado. Madera con musgo. NO tiene bueyes enganchados.

### Perfil de estructura
- **Estática** donde se coloque (no se mueve)
- **HP**: medio-alto (900)
- **Sin ataque propio** — solo invoca bueyes
- **Spawn time al invocar**: 2s

### Habilidad principal — "Spawn de Bueyes Fantasmales" (cada 6s)
- Spawnea exactamente **2 bueyes fantasma**
- Máximo **6 bueyes vivos** a la vez
- Si hay 6, no genera hasta que alguno muera/desaparezca

### Comportamiento de los bueyes
- **Invisibles** mientras caminan
- Se materializan **solo al momento de atacar**
- Van siempre a la **estructura (torre) más cercana**
- Si una torre cae, redirigen a la siguiente más cercana
- Si mueren antes de llegar: desaparecen con bufido
- Si llegan: atacan 3 veces y desaparecen automáticamente
- **Visual**: aura tenue donde caminan; **materialización** con cuernos al atacar

### Pasiva — ninguna

### Al destruir la Carreta
- Bueyes vivos se desvanecen
- Único bufido fantasmal en su lugar

---

## #9 — La Tulevieja (Tula) (4 elixir) | Soporte

**Clase**: Soporte | **Coste**: 4 | **Tipo**: Unidad
**Lore**: anciana que protege ríos y nacientes. Castiga a los que
maltratan la naturaleza. En algunas versiones es guardiana, no malvada.

### Concepto visual
Anciana con cabello plateado largo, vestimenta de juncos y plumas, bastón.
Ojos amarillentos. Aura de hojas flotando.

### Perfil de combate
- **HP**: medio (700)
- **Movimiento**: lento
- **Rango**: cuerpo a cuerpo extendido (2 tiles)
- **Daño**: bajo (50)
- **Velocidad de ataque**: 1.0s/golpe

### Habilidad principal — "Raíces Atrapadoras" (cada 7s)
- Lanza una **red de raíces** hacia el enemigo más cercano (en rango)
- Si toca a un enemigo:
  - **Lo enraíza** (no puede moverse ni atacar) por **2.5 segundos**
- 1 enemigo máximo por lanzamiento
- Prioridad: enemigo más cercano
- **Visual**: **raíces marrones saliendo del suelo** hacia el objetivo

### Pasiva — ninguna

### Al morir
- Polvo verde con forma de hoja flotante
- Sonido de agua

---

## #10 — El Jinete Sin Cabeza (5 elixir) | Tanque montado

**Clase**: Tanque | **Coste**: 5 | **Tipo**: Unidad
**Lore**: figura decapitada montada en caballo oscuro. Donde estaría la
cabeza hay una linterna de calabaza. Cabalga de noche por caminos
solitarios.

### Concepto visual
Figura encapuchada montada en caballo oscuro. Túnica ondea con viento.
Donde estaría la cabeza: linterna de calabaza con velas. Caballos con
ojos rojos brillantes.

### Perfil de combate
- **HP**: alto (1100)
- **Movimiento**: rápido (galope)
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: alto (130)
- **Velocidad de ataque**: 1.0s/golpe

### Habilidad principal — "Carga Siniestra" (al spawn + cada 10s)
- **Al spawnear**: ejecuta carga inmediata de 3 tiles
- **Cada 10s**: nueva carga disponible
- Carga en línea recta:
  - **Ignora enemigos** en frente (los atraviesa con daño de contacto)
  - **Empuja** unidades a los lados
  - **Daño de área** (3 tiles de ancho durante la carga)
- Si choca con pared: aturde 0.5s y cambia dirección
- **Visual**: aura de fuego durante la carga

### Pasiva — ninguna

### Al morir
- Caballo se desvanece en ceniza
- Calabaza cae al suelo 3s con llama interior (visual)

---

## #11 — El Malacrianza (6 elixir) | Luchador (Win Condition)

**Clase**: Luchador | **Coste**: 6 (cara) | **Tipo**: Unidad
**Lore**: toro negro bravo. Indómito, sin jinete, sin control. Carga sin
rumbo. *Malacrianza = malcriado.*

### Concepto visual
Toro bravo grande con pelaje negro completo, musculatura potente, ojos
rojos brillantes. Cuernos con humo. Brazalete de runas oscuras en una
pezuña.

### Perfil de combate
- **HP**: muy alto (1600)
- **Movimiento**: muy rápido al cargar, medio al caminar
- **Rango**: cuerpo a cuerpo (1)
- **Daño**: alto (170)
- **Velocidad de ataque**: 1.1s/golpe

### Habilidad principal — "Carga Malcriada" + "Pisotón"
**Carga inicial** (al spawnear):
- Carga inmediata en línea recta hasta la estructura más cercana
- 3 tiles de longitud mínima

**Pisotón** (cada 12s, AoE):
- Daña a enemigos en radio de **1.5 tiles**
- Mareo (knockback) ligero
- **Visual**: nube de polvo + onda expansiva

### Pasiva — ninguna
Mantener simple. La furia / rabia se agrega en versiones evolucionadas
(Fase 9+).

### Al morir
- Se arrodilla, mugido fantasmal dramático
- Nube de polvo negro

---

## #12 — La Bruja (4 elixir) | Mago

**Clase**: Mago | **Coste**: 4 | **Tipo**: Unidad
**Lore**: mujer practicante de magia oscura. Vuela en escoba. Lanza
conjuros.

### Concepto visual
Mujer con sombrero picudo grande, vestidura larga oscura con
estrellas, manos huesudas, escoba horizontal bajo pies, ojos
brillantes de maga. Bastón corto. Flota a 1 tile de altura.

### Perfil de combate
- **HP**: bajo-medio (650)
- **Movimiento**: medio (flota)
- **Rango**: ranged (4-5 tiles)
- **Daño**: medio (90)
- **Velocidad de ataque**: 1.0s/golpe

### Habilidades — 2 ataques complementarios
**Ataque 1 — "Cohete mágico"** (cada ~1s, ataque principal):
- Proyectil cohete al enemigo más cercano (parabólico)
- Al impacto: explosión pequeña AoE en radio de 1 tile
- **Visual**: trazo verde/morado brillante

**Ataque 2 — "Conjuro AoE"** (cada 10s):
- Canalización 1.5s (brazo extendido, área objetivo parpadea)
- Conjuro en área **2x2 tiles**
- Daño medio en área
- **Visual**: lluvia de símbolos arcanos en el área objetivo

### Pasiva — ninguna
Por simplicidad. La Bruja NO vuela sobre unidades terrestres (mantener
flotando es solo animación, no mecánica de evasion).

### Al morir
- Grito corto, escobas/conjuros se disipan
- Cae del cielo convertida en polvo morado
- Sombrero picudo permanece 3s en suelo (visual)

---

## Notas de implementación

- Cada carta modelada como `UnitCardSO` o `StructureCardSO`
- Stats finales (HP, daño, rango) en `CardCreatorWindow.cs` (placeholders)
- **`Type` de cada `CardSO`** se calcula según clase:
  - Tanque/Luchador/Asesino/Soporte/Mago/Invocador → `UnitCardSO`
  - Estructura → `StructureCardSO`
- Las mecánicas simples se implementan en:
  - **Domain/Application** para lógica pura (aura, enraizar, cooldown, etc.)
  - **Infrastructure/MonoBehaviours** para VFX/spawning (cuando llegue Phase 1+)
- Las **visuales** se documentan aquí como guía para Fase 7 (arte con IA)
- Si necesitas mecánica adicional durante playtesting: **primero agregala como carta nueva**, no modifiques cartas existentes hasta tener ≥3 cartas nuevas probadas
