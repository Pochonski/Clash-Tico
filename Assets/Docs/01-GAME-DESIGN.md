# 01 — Game Design Document (GDD)

Documento vivo del diseño de juego de Clash Tico.

## 1. Concepto

**"Clash Royale ambientado en el folklore costarricense"**

Dos jugadores invocan leyendas, fantasmas y seres míticos del
folklore de Costa Rica para destruir las torres del rival en una
arena simétrica.

- **Género**: Estrategia en tiempo real (RTS 1v1)
- **Plataforma**: PC (Windows / macOS / Linux)
- **Modalidad**: Online (Host + Join por IP)
- **Cámara**: 2D top-down estilo MOBA

## 2. Inspiración

- **Mecánica**: Clash Royale (Supercell)
- **Estética**: Darkest Dungeon / Hades (atmósfera oscura)
- **Identidad cultural**: Folklore de Costa Rica

## 3. Arena

- Mapa simétrico 2D estilo Clash Royale
- Dos lados: izquierda/derecha (jugador 1 vs jugador 2)
- **3 torres por jugador**:
  - 1 Torre Corona (centro, atrás)
  - 2 Torres Aldea (flancos)
- La arena está dividida por un río central
- Hay 2 puentes conectando ambos lados

## 4. Mecánica core (gameplay loop)

### 4.1 Elixir
- Barra de elixir: **0 a 10** puntos
- Regenera **+1 cada 2.5 segundos**
- Tope máximo: 10 (no se acumula)
- Cada unidad/spell tiene un costo en elixir

### 4.2 Mazo
- Cada jugador arma su **mazo de 8 cartas**
- Las 8 cartas se barajan al iniciar
- Jugador tiene **mano de 4 cartas** visibles
- Al usar una carta, la siguiente del mazo entra a la mano
- **Rotación automática** (no se elige qué entra)

### 4.3 Invocación
- Click izquierdo en una carta de la mano → la carta entra a "modo despliegue"
- Click derecho o click izquierdo en la arena → confirma invocación
- Solo se puede invocar en **tu mitad del mapa**
- Las unidades spawnean en el instante, pero con una pequeña animación

### 4.4 Tormento
- Al comenzar la partida, hay un **tormento inicial** de **5 segundos**
- Durante el tormento, **no se puede invocar nada** (preparación)
- Da tiempo a leer la mano inicial y pensar la estrategia

### 4.5 Unidades
- Las unidades se mueven automáticamente (IA)
- **Target**: la unidad enemiga más cercana en su rango
- Si no hay tropas, van a la **torre más cercana** de su carril
- Si no hay torres, van a la **Torre Corona**
- Las unidades no se controlan individualmente (no son como LOL)

### 4.6 Torres
- Atacan automáticamente a la unidad enemiga más cercana
- Daño medio, alcance 5 tiles
- HP diferenciado:
  - **Torre Aldea**: 2500 HP
  - **Torre Corona**: 3500 HP
- Al caer una **Torre Aldea**, se revela la corona y se activa la corona para la torre
- Al caer la **Torre Corona**, el jugador pierde

### 4.7 Condición de victoria
- **Destruir la Torre Corona** del rival
- Empate: gana quien tenga más daño total en corona
- Tiempo máximo: 5 minutos + overtime 2 min + súbita 1 min

## 5. Cartas

**12 cartas disponibles** (ver [`02-CARDS-CATALOG.md`](./02-CARDS-CATALOG.md))
**Mazo**: 8 cartas por jugador

Tipos de carta:
- **Unidad** (movimiento + ataque)
- **Estructura** (estática, sin ataque propio, tiene pasiva)
- **Hechizo** (efecto inmediato sin entidad persistente)
- **Spawner** (invoca unidades menores durante su vida)

## 6. Roles en el juego

Cada carta tiene un rol que define su uso estratégico:

- **Tanque**: mucho HP, poco daño. Absorbe golpes
- **Rush**: rápido, baja vida. Embestidas rápidas
- **Cuerpo a cuerpo**: se acerca para atacar
- **Ranged**: dispara a distancia
- **Volador**: ignora el suelo, no es atacado por melee terrestre
- **Spawner**: invoca unidades secundarias
- **Hechizo**: efecto inmediato AoE o utility
- **Win condition**: carta cara, alto impacto, fin de partida

## 7. Cámara

- Vista top-down
- Sigue la acción: cuando pones una carta en zona alejada,
  la cámara se acerca a ese sector
- **Pan** con click derecho + arrastrar
- **Zoom** con scroll wheel
- Cinemachine se encarga de todo

## 8. Diseño de audio (planes)

- **Música**: ambiente folclórico tico (marimba suave, brisa nocturna)
- **SFX colación**: cartas invocadas con sonido de "cristal mágico + folklore"
- **SFX combate**: golpes secos + variaciones por unidad
- **SFX ambiente**: grillos, viento, hojas, río lejano

## 9. Diseño visual (planes)

- Estilo **2D sprites con fondo nocturno oscuro**
- Paleta: violetas, azules, negros, acentos dorados
- Animaciones: cada unidad tiene mínimo 4 estados
  (idle, walk, attack, death)
- Efectos: niebla, brasas, sangre, raíces, humo
- Generación de arte: **IA generativa (DALL-E / Midjourney)**,
  cada carta con 3-5 variantes para elegir

## 10. Filosofía de diseño

- **Accesibilidad**: empezar a jugar en menos de 2 minutos de tutorial
- **Profundidad**: las mecánicas individuales simples pero las
  combinaciones estratégicas son profundas
- **Identidad**: que sea inmediatamente reconocible como "Costa Rica"
- **Balance**: ninguna carta es indispensable; los mazos deben ser variados
- **Honestidad visual**: lo que se ve debe coincidir con lo que hace

## 11. Anti-patrones a evitar

- ❌ Cartas con lore bonito pero mecánicas genéricas (fauna sin folklore)
- ❌ Costos incoherentes con la utilidad real
- ❌ Efectos visuales confusos (niebla que tapa acción clave)
- ❌ Dependencia de RNG (suerte decide la partida)
- ❌ Pay-to-win (todos los elementos se obtienen jugando)

## 12. Glosario

- **Elixir**: recurso que limita la invocación de cartas
- **Carta**: unidad, estructura o hechizo invocable
- **Mazo**: conjunto de 8 cartas elegidas por el jugador
- **Torre Corona**: objetivo final, defendida por 2 Torres Aldea
- **Aldea**: torre lateral que protege la corona
- **Invisible**: estado que solo se rompe al atacar (Bruja Nocturna/Night Witch)
- **Carga (dash)**: movimiento rápido en línea recta
- **AOe (Area of Effect)**: efecto que daña a múltiples unidades en un área
- **DOT (Damage over Time)**: daño continuo durante X segundos
- **CC (Crowd Control)**: efectos de stun, raíz, silencio
- **KS**: sinergia entre 2+ cartas que potencia el efecto
