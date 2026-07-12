# 08 — Sistema de Clases de Cartas

> **Por qué existen clases**: cuando hay 20 unidades peleando, el
> jugador necesita entender a qué familia pertenece cada carta para
> usarla bien. Una clase define **rol** (qué hace), **stats típicos**
> (con cuánto poder cuenta) y **estilo de visual** (cómo se reconoce
> en pantalla).

## Resumen

| Clase | Identidad | Cuándo usarla |
|-------|-----------|---------------|
| **Tanque** | Mucho HP, poco daño, cuerpo a cuerpo | Defender, absorber daño |
| **Luchador** | HP medio-alto, mucho daño, cuerpo a cuerpo | Atacar torres, romper líneas |
| **Asesino** | Poca HP, muchísimo daño, muy rápido | Weak/cheap pero mortal |
| **Soporte** | Stats bajas, habilidades de control/buff | Buff aliados, debuff enemigos |
| **Mago** | Rango medio, daño mágico, frágil | Daño desde lejos |
| **Invocador** | Spawnea unidades, baja presencia | Generar ventaja numérica |
| **Estructura** | Estática, sin movimiento | Defender zona, generar presión |

## Tabla detallada

### Tanque
- **HP típico**: 1200 - 1600
- **Daño típico**: 60 - 100
- **Velocidad**: lento a medio
- **Rango**: cuerpo a cuerpo (1 tile)
- **Rol**: Absorber daño, mantener la línea, proteger unidades frágiles
- **Visualización**: Aura dorada o azul alrededor (buff/debuff pasivo)
- **Estilo de carta**: sprites grandes, robustos, colores cálidos/oscuros
- **Cartas en catálogo**: La Llorona, El Cadejo, La Muerte (también mago-tanque)

### Luchador
- **HP típico**: 800 - 1100
- **Daño típico**: 100 - 180
- **Velocidad**: medio
- **Rango**: cuerpo a cuerpo (1 tile)
- **Rol**: Win condition de costo medio/alto, alto DPM, no tanquea mucho
- **Visualización**: Aura de furia + animación de impacto
- **Estilo de carta**: sprites musculosos, agresivos, rojos/cálidos
- **Cartas**: El Pisiuicas, La Mona, El Malacrianza

### Asesino
- **HP típico**: 400 - 700
- **Daño típico**: 150 - 250
- **Velocidad**: muy rápido
- **Rango**: cuerpo a cuerpo (1 tile)
- **Rol**: Cheap carta sorpresa. High risk / high reward
- **Visualización**: Aura tenue / invisible, primer golpe masivo
- **Estilo de carta**: sprites sutiles, delgados, oscuros
- **Cartas**: La Cegua

### Soporte
- **HP típico**: 400 - 600
- **Daño típico**: 30 - 50
- **Velocidad**: lento
- **Rango**: cuerpo a cuerpo extendido o área
- **Rol**: Control del campo (stun, slow, buff aliados)
- **Visualización**: Aura o efecto visual sobre otros, no sobre sí mismo
- **Estilo de carta**: sprites ancianos/florales, verdes/marrones
- **Cartas**: La Tulevieja

### Mago
- **HP típico**: 400 - 700
- **Daño típico**: 80 - 120
- **Velocidad**: lento
- **Rango**: ranged (4-5 tiles)
- **Rol**: Daño desde lejos, frágil, vulnerable
- **Visualización**: Proyectiles coloridos, área de efecto mágica
- **Estilo de carta**: sprites con túnicas, brasas/fuego/glow
- **Cartas**: La Bruja

### Invocador
- **HP típico**: 250 - 500
- **Daño típico**: 25 - 50
- **Velocidad**: rápido
- **Rango**: cuerpo a cuerpo (1 tile)
- **Rol**: Generar ventaja numérica con unidades pequeñas
- **Visualización**: Saco/portal/huevos animados al spawnear
- **Estilo de carta**: sprites pequeños, animales/duendes/etc
- **Cartas**: El Duende

### Estructura
- **HP típico**: 800 - 1000
- **Daño típico**: 0 (no ataca)
- **Velocidad**: 0 (inmóvil)
- **Rango**: N/A
- **Rol**: Defender zona, generar presión continua
- **Visualización**: Estructura fija en el terreno, distinta a unidades
- **Estilo de carta**: edificios/objetos con efecto de spawn
- **Cartas**: La Carreta sin Bueyes

## Reglas de diseño

### Cada carta tiene **1 clase principal**
Esto es la identidad. Una carta puede tener un toque de otra clase (ej:
La Muerte es Tanque+mago), pero su clase principal determina su rol en
la composición.

### Stats deben respetar la tabla
Si una "Tanque" tiene 400 HP, hay un problema. Si una "Asesino" tiene
800 HP, también. La tabla es una guía de balance.

### Cómo añadir una carta nueva

1. Asignar clase
2. Definir HP/daño en rango típico de la clase
3. Pensar en 1 habilidad principal (no más)
4. Pensar en 1 visual que indique la habilidad claramente
5. Revisar que el rol de la carta no duplique exactamente otra existente
6. Si hay 2+ cartas con rol similar: ajustar una o ambas

### Cómo evolucionar cartas (futuro)

Si una carta resulta muy básica después de playtesting:
1. NO modificar la carta existente (rompería mazos creados)
2. Crear una **variante evolucionada** (ej: "El Cadejo Antiguo")
3. La variante tiene 1 mecánica extra
4. Las variantes se desbloquean por separado en colección
