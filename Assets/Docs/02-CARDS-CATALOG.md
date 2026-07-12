# 02 — Catálogo de Cartas (12 Leyendas del Folklore CR)

> **Importante**: este documento es la **fuente única de verdad** del
> comportamiento de cada carta. Si en el código algo no coincide con lo
> que dice aquí, hay un BUG.

## Información general

- **Total de cartas**: 12
- **Mazo por jugador**: 8 cartas (puedes repetir cartas en tu mazo)
- **Costo máximo**: 6 elixir
- **Costo mínimo**: 2 elixir
- **Sinergias explícitas**: una sola (Mandinga eliminada, queda solo
  Pisiuicas-Mandinga si existiera, pero ambas están)
- **Estructuras en juego**: solo La Carreta sin Bueyes

---

## Tabla resumen

| # | Nombre | Costo | Tipo | Rol principal |
|---|--------|-------|------|---------------|
| 1 | La Llorona | 4 | Unidad | Tanque híbrido + aura slowdown |
| 2 | La Cegua | 3 | Unidad | Cambiaformas humana / monstruosa |
| 3 | El Cadejo | 5 | Unidad | Tanque protector |
| 4 | El Pisiuicas | 6 | Unidad | Win condition (Diablo) |
| 5 | El Duende | 2 | Unidad | Spawner barato |
| 6 | La Mona | 3 | Unidad | Luchadora tanque |
| 7 | La Muerte | 5 | Unidad | Tanque mágico con resurrección |
| 8 | La Carreta sin Bueyes | 4 | Estructura | Spawner de bueyes fantasma |
| 9 | La Tulevieja | 4 | Unidad | Control de raíces |
| 10 | El Jinete Sin Cabeza | 5 | Unidad | Tanque montado con carga |
| 11 | El Malacrianza | 6 | Unidad | Toro bravo carga frontal |
| 12 | La Bruja | 4 | Unidad | Voladora flotante rango |

---

## #1 — La Llorona (4 elixir) | UNIDAD

**Lore**: espíritu femenino que busca a sus hijos perdidos.
Camina por riberas de ríos llorando. Su llanto es eterno.

### Concepto visual
Espíritu flotante, vestimenta rasgada, cabello negro largo. Camina
arrastrando los pies con llanto fantasmal. Aura de bruma.

### Perfil de combate
- Movimiento: lento (puede cruzar agua/terreno)
- Rango: cuerpo a cuerpo
- HP: alto
- Daño: medio
- Velocidad de ataque: lenta (1.5s por golpe)

### Patrón de ataque
- Abrazo mortal: cierra las manos en ataque de área corta
- Daño fantasma que atraviesa armadura (ignora 1 tropa por delante)

### Mecánica especial
- **"Llanto fantasmal"**: aura de 3 tiles alrededor
  - Enemigos en el aura: **-25% velocidad de movimiento**
  - Cosmético: niebla azul claro visible en suelo

### Al morir
- Deja charco de agua/lágrimas que persiste 3s
- Enemigos que pisan el charco: **ralentizados 30%**

---

## #2 — La Cegua (3 elixir) | UNIDAD cambiahumanos

**Lore**: mujer hermosa de día, bestia equina de noche. Tiene
aroma de azahar que confunde a quien la huele. Asusta a hombres
infieles y borrachos.

### Concepto visual
Mitad mujer (torso arriba) mitad bestia equina (cuerpo abajo). Cara
distorsionada con sonrisa seductora y ojos que brillan. Al galope.

### Forma humana (inicial, al spawnear)
- Apariencia: mujer de vestido largo, rostro hermoso
- **Movimiento**: MUY rápido (2x velocidad normal)
- **Detección**: enemigos no la ven hasta estar a 2 tiles (no aggroe)
- HP: medio
- **Daño: ninguno o muy bajo**
- Objetivo: corre directo hacia la torre/aldea rival más cercana
- Ignora tropas aliadas y enemigas en ruta

### Forma monstruosa (al contacto con un enemigo)
- Animación de transformación (1-1.5s con grito)
- **Velocidad**: 60% de la forma humana (más lenta)
- **HP**: -15% del HP actual (pierde vida al transformar)
- **Daño**: ALTO (primer golpe devastador)

### Mecánica especial
- **"Miedo a la Cegua"**: grito en radio de 2.5 tiles al transformar
  - Enemigos afectados: **-20% velocidad, -15% velocidad de ataque** por 3s
  - Afecta tropas y torres

### Al morir
- Vuelve a forma humana brevemente antes de desvanecerse

---

## #3 — El Cadejo (5 elixir) | UNIDAD

**Lore**: perro fantasmal que cuida a los caminantes. El Cadejo
negro ataca a los pecadores; el blanco los protege. Sigue a quien
lo invocará por siempre.

### Concepto visual
Perro fantasmal grande, encadenado a un collar con cruces, ojos rojos
brillantes, pelo desgreñado. Aura de niebla. Sombra de perro visible
al lado del sprite.

### Perfil de combate
- Movimiento: medio
- Rango: cuerpo a cuerpo (mordisco y zarpazos)
- HP: muy alto
- Daño: medio-alto
- Velocidad de ataque: lenta (1.2s)

### Patrón de ataque
- Mordisco frontal con sacudida (3 frames)
- Mordisco crítico si enemigo tiene <30% HP (mata de un golpe)

### Mecánica especial — "Sombra del Cadejo"
- Proyecta sombra diagonal fija que muestra la dirección del próximo
  ataque (enemigos pueden intentar esquivar si tienen espacio)

### Pasiva — "Aura de protección"
- Aliados dentro de 2 tiles: **+15% HP máximo**

### Al morir
- Se disuelve en niebla con aullido final
- Aliados en 2 tiles: **"bendición"** por 1.5s → +10% daño

---

## #4 — El Pisiuicas (El Diablo) (6 elixir) | UNIDAD WIN CONDITION

**Lore**: el diablo tico engaña con promesas. Pacta. Cumple a medias.

### Concepto visual
Humanoide oscuro con cuernos de chivo, pezuñas, capa con forro rojo
que arrastra fuego. Cara con sonrisa maliciosa, ojos de brasas,
cola con punta de flecha.

### Perfil de combate
- Movimiento: medio
- Rango: cuerpo a cuerpo (sable/tridente)
- HP: alto
- Daño: ALTO (win condition)
- Velocidad de ataque: media (1.0s)

### Patrón de ataque
- Carga contra enemigo, atraviesa con sable
- Animación: planta, avanza, atraviesa, vuelve a planta
- Sable deja marcas de fuego en suelo (1.5s)

### Pasiva — "Pacto Diabólico" (cada 3 golpes)
- Animación 0.8s, firma contrato visual
- Se cura **10% HP**
- Frecuencia aumenta a cada 2 golpes si HP <50%

### Activa — "Llamarada Infernal" (cada 8s)
- Línea de fuego 4 tiles de largo hacia enemigo más lejano
- Daño medio en línea recta
- Daño de quemadura 2s adicional

### Al morir
- Desaparece entre llamas con grito distorsionado
- Dejar "pacto roto" en suelo (visual, sin efecto mecánico)

---

## #5 — El Duende (2 elixir) | UNIDAD SPAWNER

**Lore**: pequeño ser travieso de las leyendas rurales ticas.
Practicaba brujería menor. Roba gallinas y bebe aguardiente.

### Concepto visual
Pequeño ser jorobado con sombrero cónico, ojos amarillos enormes,
sonrisa de dientes afilados, pantalón remendado, sandalias con
cascabeles. Tamaño 60% del normal. Lleva un saco en la espalda.

### Perfil de combate
- Movimiento: rápido
- Rango: cuerpo a cuerpo (zarpazos y mordiscos)
- HP: muy bajo
- Daño: bajo
- Velocidad de ataque: rápida (0.6s)

### Pasiva — "Saco de Criaturas" (cada 4s)
- Suelta un "duendecito" en una tile cercana (al lado o detrás)
- Duendecito hereda HP bajo, daño bajo, cuerpo a cuerpo
- Máximo 3 duendecitos vivos a la vez

### Al morir
- Grito agudo distorsionado
- Suelta su sombrero al suelo 3s (visual)

---

## #6 — La Mona (3 elixir) | UNIDAD LUCHADORA

**Lore**: mono encantado de las leyendas. En folklore CR es un mono
grande y aterrador, pelaje oscuro, ojos rojos brillantes, brazos muy
largos. Asusta viajeros de noche y salta sobre los techos de las
casas. Antes de transformarse, es una mujer practicante de brujería.

### Concepto visual
Mono grande aterrador, pelaje oscuro/negro, ojos rojos brillantes,
colmillos largos, brazos muy largos y fuertes. Camina como gorila.

### Perfil de combate
- Movimiento: medio-rápido (NO vuela)
- Rango: cuerpo a cuerpo
- HP: ALTO (luchadora, segunda con más HP después de tanques)
- Daño: ALTO
- Velocidad de ataque: media (1.0s)

### Activa — "Salto entre carriles" (cada 6s)
- Salta muros/caminos durante 1s
- Cruza a otra línea, ignora obstáculos
- Impulso breve

### Activa — "Rugido terrorífico" (cada 8s)
- Rugido en radio 2.5 tiles
- Empujón corto (1 tile de retroceso)
- Aturdimiento 1.5s
- Cancela saltos enemigos

### Al morir
- Breve vuelta a forma de "mujer practicante de brujería"
- Aura de terror en suelo 1.5s (visual)

---

## #7 — La Muerte (5 elixir) | UNIDAD TANQUE MÁGICO

**Lore**: la Parca. Invoca su guadaña. Drena vida.

### Concepto visual
Figura encapuchada negra, totalmente cubierta con túnica y guadaña
grande. Capucha tiene rostro esqueleto dentro. Capa arrastra como
sombra líquida. Flota sobre el suelo a 1cm.

### Perfil de combate
- Movimiento: lenta (flota majestuosamente)
- Rango: cuerpo a cuerpo (guadaña)
- HP: alto-medio
- Daño: ALTO
- Velocidad de ataque: lenta (1.5s)

### Patrón de ataque
- Guadaña con movimiento circular amplio (con AoE frontal en cono)
- Golpea 2-3 enemigos si están alineados

### Pasiva única — "Resurrección" (1 vez por batalla)
- Primera vez que llega a 0 HP: NO muere
- Animación 1.5s con capucha que se echa hacia atrás
- Restaura **40% del HP máximo**
- Gana **5s de furia**: +30% vel. ataque, +20% daño
- Segunda muerte: muerte definitiva

### Pasiva — "Marca de la Muerte"
- Cada 4to enemigo golpeado: marca visible que persiste en él
- Cualquier aliado atacando a ese enemigo: **+25% daño**
- Se acumulan hasta 4 marcas

### Al morir definitivo
- Desaparece en humo negro con risa distorsionada
- Túnica cae al suelo y se desintegra

---

## #8 — La Carreta sin Bueyes (4 elixir) | ESTRUCTURA

**Lore**: carreta fantasmal que aparece en caminos rurales de noche.
Llega empujada por bueyes invisibles (fantasmas), ¿o tal vez sola?

### Concepto visual
Carreta de madera antigua, ruedas altas y desgastadas, lona o toldo
encima rasgado. Madera con musgo y tierra. NO tiene bueyes
enganchados. La lona se mueve sola (como si tiraran de ella).

### Perfil de estructura
- **Estática donde se coloque**
- HP: medio-alto (estructura tanque, ~800-1000)
- **Sin ataque propio**, solo invoca bueyes
- Spawn time al invocar: 2s

### Pasiva — Spawn de Bueyes Fantasmales (cada 6s)
- Spawnea exactamente **2 bueyes fantasma**
- Máximo **6 bueyes vivos** a la vez
- Si hay 6, no genera hasta que alguno muera/desaparezca

### Comportamiento bueyes
- Inviables mientras caminan
- Se materializan solo al atacar (como Bruja Nocturna)
- Van siempre a la **estructura más cercana** (torres)
  - Si una torre cae, redirigen a la siguiente más cercana
- Si mueren antes de llegar, desaparecen con bufido
- Si llegan a la torre, atacan 3 veces y desaparecen

### Al destruir la Carreta
- Bueyes vivos se desvanecen
- Único bufido fantasmal en su lugar

---

## #9 — La Tulevieja (Tula) (4 elixir) | UNIDAD CONTROL

**Lore**: anciana que protege ríos y nacientes. Castiga a quienes
maltratan la naturaleza. Persigue irrespetuosos. En algunas versiones
es guardiana, no malvada.

### Concepto visual
Anciana con cabello plateado largo, vestimenta de juncos y plumas,
bastón. Ojos amarillentos. Aura mística de hojas flotando.

### Perfil de combate
- Movimiento: lento
- Rango: cuerpo a cuerpo extendido (2 tiles)
- HP: medio
- Daño: bajo
- Velocidad de ataque: media

### Pasiva — "Guardiana"
- Tula NO se cura a sí misma con efectos
- Aliados en 2.5 tiles: **ganan 10% HP adicional** (max)
- Aplica una sola vez (no se acumula)

### Activa — "Raíces Atrapadoras" (cada 7s)
- Lanza red de raíces en área
- Si toca a un enemigo: lo **enraíza** (no puede moverse ni atacar)
  por **2.5s**
- 1 enemigo raíz máximo por lanzamiento (prioridad al más cercano)

### Activa — "Maldición del Río" (cada 12s)
- Marca una tile en radio 4 tiles alrededor
- "Manantial maldito" durante 5s
- Enemigos que la pisan: **0.5s raíz + 15 daño por segundo**
- No se acumula con Raíces Atrapadoras

### Al morir
- Polvo verde con forma de hoja flotante
- Cabello/enredadera se disuelve con sonido de agua

---

## #10 — El Jinete Sin Cabeza (5 elixir) | UNIDAD TANQUE MONTADO

**Lore**: figura decapitada montada en caballo oscuro. Donde estaría
la cabeza hay una linterna de calabaza. Cabalga de noche por caminos
solitarios.

### Concepto visual
Figura encapuchada montada en caballo oscuro. Túnica ondea con viento
fantasmal. Donde debería estar la cabeza: linterna de calabaza con
velas. Caballos con ojos rojos brillantes. Cascabeles en montura.

### Perfil de combate
- Movimiento: rápido (galope montado)
- Rango: cuerpo a cuerpo (lanza)
- HP: alto-medio
- Daño: alto
- Velocidad de ataque: media (1.0s)

### Patrón de ataque
- Lanza como arma (brazo extendido hacia adelante)
- Embestida con montura hacia enemigos

### Activa — "Carga siniestra" (al spawnear + cada 10s)
- Carga de 3 tiles de largo
- Ignora enemigos (los atraviesa con daño de contacto)
- Empuja unidades a los lados
- Daño de área (3 tiles de ancho)

### Pasiva — "Estela de viento"
- Aliados detrás del Jinete (en estela): **+15% velocidad de movimiento**

### Activa — "Linterna de Calabaza" (cada 14s)
- Ilumina 4 tiles de radio durante 4s
- Durante luz activa:
  - **Unidades invisibles se vuelven visibles**
  - Aliados en radio: **+10% daño**

### Al morir
- Caballo se desvanece en ceniza
- Jinete yace envuelto en túnica
- Calabaza cae al suelo 3s con llama interior (visual)

---

## #11 — El Malacrianza (6 elixir) | UNIDAD WIN CONDITION (TORO)

**Lore**: toro negro bravo. Indómito, sin jinete, sin control. Carga
sin rumbo. Su nombre es metáfora: malcriado, salvaje.

### Concepto visual
Toro bravo grande, pelaje negro completo, musculatura potente, ojos
rojos brillantes. Cuernos grandes y afilados que emanan humo. Sin
montura ni control. Una pezuña tiene brazalete de metal con runas
oscuras. Aura de "alma indómita" en el lomo.

### Perfil de combate
- Movimiento: muy rápido al cargar, medio al caminar
- Rango: cuerpo a cuerpo (cornada y pisotón)
- HP: muy alto (tank win condition)
- Daño: ALTO
- Velocidad de ataque: media (1.1s)

### Patrón de ataque
- **Cornada** con cuernos (doblada + embiste)
- **Pisotón** frontal cuando está cerca

### Pasiva única — "Carga malcriada" (al spawnear)
- EJECUTA INMEDIATAMENTE UNA CARGA al entrar al mapa
- Carga en línea recta hasta la estructura más cercana (3 tiles mínimo)
- Durante la carga:
  - **Destruye unidades pequeñas** (costo 1-2) instantáneamente
  - **Empuja** unidades medianas (costo 3-5) con daño alto
  - **Terreno atravesable** (rocas, estanques)
  - Si choca con pared: aturde 0.5s y cambia dirección

### Pasiva — "Bravo indómito"
- Una vez elegido target, **no cambia de objetivo** (a menos que muera)
- Puede cargar contra torres ignorando tropas aliadas en ruta
- HP <30%: **+20% velocidad** (furia del toro)
- HP <15%: **+30% daño** (rabia final)

### Activa — "Pisotear todo" (cada 12s, AoE)
- Daña a todos los enemigos en radio 1.5 tiles
- Mareo (knockback) ligero
- Si pisa enemigo pequeño (costo 1-2): lo mata del impacto

### Al morir
- Se arrodilla, mugido fantasmal dramático
- Cae al suelo, cuernos dejan de humear
- Desaparece en nube de polvo negro

---

## #12 — La Bruja (4 elixir) | UNIDAD VOLADORA RANGO

**Lore**: mujer practicante de magia oscura. Vuela en escoba, lanza
conjuros. Aparece en versiones del folklore para proteger o castigar.

### Concepto visual
Mujer con sombrero picudo grande, vestidura larga oscura con
estrellas, manos huesudas, escoba horizontal bajo pies, ojos
brillantes de maga. Bastón corto en mano. Flota a 1 tile de altura.

### Perfil de combate
- Movimiento: medio (flota sin tocar suelo)
- Rango: ranged (4-5 tiles)
- HP: bajo-medio
- Daño: medio
- Velocidad de ataque: media (1.0s por disparo)

### Patrón de ataque
- Proyectil cohete al enemigo más cercano (parabólico)
- Brazo extendido, destello verde/morado
- Al impacto: explosión pequeña AoE en radio 1 tile

### Pasiva — "Vuelo sobrenatural"
- Flota a 1 tile de altura
- Enemigos cuerpo a cuerpo terrestres NO la pueden atacar
- Solo ranged, torres o voladores altos la pueden herir

### Activa — "Conjuro AoE" (cada 10s)
- Canalización 1.5s
- Conjuro en área 2x2 tiles
- Daño medio en área
- Afecta tanto aliados como enemigos

### Pasiva — "Resistencia a magias"
- Recibe **25% menos daño de habilidades mágicas/hechizos** del rival
- No afecta daño físico

### Al morir
- Grito corto, escobas/conjuros se disipan
- Cae del cielo, polvo morado
- Sombrero picudo permanece 3s en suelo (visual)

---

## Notas de implementación (para devs)

- Todas las cartas se modelan con `CardSO` (ScriptableObject)
- 3 derivadas: `UnitCardSO`, `StructureCardSO`, `SpellCardSO`
  - La Carreta → `StructureCardSO`
  - Las 11 restantes → `UnitCardSO`
- Los stats finales (HP, daño, rango) se ajustan en **Fase 3 (playtesting)**
- Los valores actuales son **tentativos** — el balance fino viene después
