# Clash Tico

> Videojuego de estrategia 1v1 online inspirado en el folklore costarricense.

![Status](https://img.shields.io/badge/status-in%20development-yellow)
![Unity](https://img.shields.io/badge/Unity-6000.5.3f1-blue)
![Architecture](https://img.shields.io/badge/architecture-Clean-green)

## 🎯 Resumen ejecutivo

**Clash Tico** es un juego de estrategia en tiempo real donde dos jugadores se
enfrentan en arenas usando cartas de leyendas del folklore costarricense. Cada
carta invoca una unidad, estructura o hechizo. El objetivo: destruir las 3 torres
del rival usando estrategia de elixir.

- **Plataforma**: PC (Windows / macOS / Linux)
- **Multijugador**: Online 1v1 (host + join)
- **Arte**: 2D top-down, sprites oscuros generados con IA
- **Inspiración mecánica**: Clash Royale
- **Identidad**: Folklore de Costa Rica (Cegua, Llorona, Cadejo, Diablo, etc.)

## 📚 Documentación completa

Toda la documentación del proyecto vive en [`Assets/Docs/`](./Assets/Docs/).

| # | Archivo | Para qué |
|---|---------|----------|
| 1 | [01-GAME-DESIGN](./Assets/Docs/01-GAME-DESIGN.md) | Concepto, lore, mecánica de juego |
| 2 | [02-CARDS-CATALOG](./Assets/Docs/02-CARDS-CATALOG.md) | Las 12 cartas con todo el detalle |
| 3 | [03-ARCHITECTURE](./Assets/Docs/03-ARCHITECTURE.md) | Clean Architecture aplicada |
| 4 | [04-CODING-RULES](./Assets/Docs/04-CODING-RULES.md) | Convenciones de código |
| 5 | [05-ROADMAP](./Assets/Docs/05-ROADMAP.md) | Fases del proyecto |
| 6 | [06-WORKFLOW](./Assets/Docs/06-WORKFLOW.md) | Git, commits, despliegue |
| 7 | [07-PHASE-0-CHECKLIST](./Assets/Docs/07-PHASE-0-CHECKLIST.md) | Tareas inmediatas |
| 8 | [08-CLASSES](./Assets/Docs/08-CLASSES.md) | Sistema de 7 clases (Tanque, Luchador, etc.) |
| 9 | [ART_BIBLE](./Assets/Docs/ART_BIBLE.md) | Guía visual (silueta, paleta, prompt IA) — **clave para Fase 7** |
| 10 | [VIDEO_PROMPTS](./Assets/Docs/VIDEO_PROMPTS.md) | 5 prompts de animación para Luma/Runway (preview) |
| 11 | [ART_ASSETS_INVENTORY](./Assets/Docs/ART_ASSETS_INVENTORY.md) | Inventario de imágenes AI generadas (arena, torres, unidades) — estado de integración |
| 12 | [MOBILE_STRATEGY](./Assets/Docs/MOBILE_STRATEGY.md) | Estrategia de migración a mobile — **no migrar hasta terminar Phase 2** |

## 🛠️ Stack técnico

- **Unity 6** (6000.5.3f1)
- **URP** + **2D Renderer** (ya instalado)
- **Netcode for GameObjects** (online)
- **New Input System** (input moderno)
- **Cinemachine** (cámara de juego)

## 📊 Estado del proyecto (Julio 2026)

- ✅ **Phase 0** (Setup): completa — Bootstrap, scripts, scenes, asmdef
- ✅ **Phase 1** (Combat MVP): completa — Arena 18x24 + 2 unidades
- ✅ **Phase-Towers** (6 torres + arena AI): completa — Volcanes,
  Chozas, King Level 1-14 con escalado 5%, sistema de skins
- 🔄 **Phase 2** (Mano + Spawn): documentada, implementación próxima
- ⏳ Phase 3-9: pendientes

## ▶️ Cómo empezar (desarrollo)

1. Clonar el repo
2. Abrir Unity Hub, agregar el proyecto
3. Abrir escena `Assets/Scenes/Arena.unity`
4. Arrastrá `CardCatalog.asset` al campo `_ Card Catalog` del GameObject
   `Bootstrap`
5. Apretá Play — vas a ver: arena AI, 6 torres (2 volcanes + 4
   chozas), 2 unidades dummy (cuadrados de color) peleando

## 👤 Autor

Pocho — primer juego, aprendiendo Unity y arquitectura Clean.

## 📝 Licencia

Privado / sin licencia (a definir más adelante).
