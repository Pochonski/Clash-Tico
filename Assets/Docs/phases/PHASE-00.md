# PHASE 00 — Setup del Proyecto

⏱️ **Tiempo estimado**: 1.5 semanas
🎯 **Estado**: Pendiente
➡️ **Habilita**: Phase 01

---

## 🎯 Goal

Tener el proyecto compilando, con la arquitectura Clean configurada, los
paquetes instalados, las 12 cartas como ScriptableObject vacíos, git
inicializado, y escena Bootstrap funcional.

---

## ✅ Acceptance Criteria (Definition of Done)

Cada AC es binario (cumple / no cumple):

- [ ] **AC1**: `Packages/manifest.json` incluye los 3 paquetes:
  `com.unity.netcode.gameobjects`, `com.unity.cinemachine`,
  `com.unity.collections`
- [ ] **AC2**: Estructura de carpetas completa bajo `Assets/`
  (Domain, Application, Infrastructure, Presentation, Editor, etc.)
- [ ] **AC3**: 5 archivos `.asmdef` creados con dependencias correctas
- [ ] **AC4**: `git init` ejecutado en el directorio raíz, con
  `.gitignore` Unity estándar aplicado
- [ ] **AC5**: Primer commit `chore: initial project setup` en `main`
- [ ] **AC6**: Escena `Bootstrap.unity` existe, abre sin errores,
  tiene cámara Cinemachine 2D configurada
- [ ] **AC7**: Las clases base de Domain existen: `Card`, `Unit`,
  `Tower`, `ElixirAmount`, `TilePosition`
- [ ] **AC8**: Las interfaces base de Application existen:
  `INetworkSession`, `IInputService`, `ITimeProvider`,
  `IUINavigationService`
- [ ] **AC9**: `CardSO` + 3 derivadas (`UnitCardSO`, `StructureCardSO`,
  `SpellCardSO`) existen
- [ ] **AC10**: 12 Card `.asset` files existen en
  `Assets/ScriptableObjects/Cards/`
- [ ] **AC11**: `GameCompositionRoot.cs` compila y se ejecuta al
  iniciar la escena Bootstrap
- [ ] **AC12**: Input Actions (Click, Drag, PanCamera, ZoomCamera)
  configuradas en `InputSystem_Actions.inputactions`
- [ ] **AC13**: Documentos `Docs/*.md` existen (los 8 previos + los 10
  PHASE-XX.md adicionales + `08-CLASSES.md`)
- [ ] **AC14**: Proyecto compila sin warnings ni errores
- [ ] **AC15**: Tests placeholder (Domain.Tests, Application.Tests)
  corren aunque sean vacíos (test trivial `True == True`)
- [ ] **AC16**: Verificar que la regla de "Domain no usa Unity" se
  cumple (buscar `using UnityEngine` en `Assets/Scripts/Domain/` = 0)

---

## 📦 Scope (In)

- Instalación de paquetes y configuración de asmdef
- Estructura de carpetas vacías
- Clases base de Domain (entities, value objects, enums, interfaces)
- Interfaces base de Application (servicios y use cases)
- `CardSO` framework + 12 placeholders sin sprites/stats
- Bootstrap scene con cámara Cinemachine
- Composition Root inicial
- Documentación completa
- Git init + primer commit

## 🚫 Out of Scope (no se hace aquí)

- ❌ Lógica de juego (spawneo, combate, victoria) — Fase 1
- ❌ Sprites, animaciones, audio — Fases 7-8
- ❌ Pantallas UI (más allá de Bootstrap vacía) — Fase 6
- ❌ Multijugador — Fase 5
- ❌ Mecánicas especiales de cartas — Fase 3
- ❌ Hand controllers, deck builder — Fases 2-4
- ❌ Generación de arte — Fase 7

---

## 📝 Tasks (orden sugerido)

1. [ ] Editar `Packages/manifest.json` con los 3 paquetes
2. [ ] Reiniciar Unity, confirmar que los paquetes cargaron
3. [ ] Crear estructura de carpetas bajo `Assets/`
4. [ ] Crear 5 archivos `.asmdef` con referencias correctas
5. [ ] Crear clases base de Domain (ver `07-PHASE-0-CHECKLIST.md`)
6. [ ] Crear interfaces base de Application
7. [ ] Crear `CardSO` + 3 derivadas en Infrastructure
8. [ ] Crear `JsonFileDeckRepository`, `JsonFilePlayerProgressRepository`
   en Infrastructure
9. [ ] Crear `GameCompositionRoot.cs` y `GameContext.cs` en Presentation
10. [ ] Crear 12 Card `.asset` files con stats placeholder
11. [ ] Crear escena `Bootstrap.unity` con cámara Cinemachine 2D
12. [ ] Configurar Input Actions (Click, Drag, PanCamera, ZoomCamera)
13. [ ] Agregar `Bootstrap.unity` a Build Settings (index 0)
14. [ ] Verificar que Unity compila sin errores ni warnings
15. [ ] `git init` en el directorio del proyecto
16. [ ] Copiar `.gitignore` Unity estándar
17. [ ] Primer commit con estructura y documentación

---

## 🧪 Tests / Validation

### Tests unitarios

```csharp
// Domain.Tests / placeholder test
public class DomainPlaceholderTests
{
    [Fact]
    public void ProjectCompiles()
    {
        Assert.True(true);
    }
}
```

### Validación manual (obligatoria)

- [ ] Unity Editor abre sin errores en Project window
- [ ] Console limpia (sin warnings ni errores)
- [ ] Script `GameCompositionRoot` se ejecuta sin excepciones en
  el `Awake` de la escena Bootstrap
- [ ] Script editor `CardCreatorWindow` accesible desde menú
  `Window > ClashTico > Card Creator` (aunque esté vacío)
- [ ] Los 12 Card assets son visibles en
  `Assets/ScriptableObjects/Cards/`
- [ ] Build a Standalone Windows succeeds (no requiere ejecutarse,
  solo smoke test de "File > Build" sin errores)

---

## 📋 Validation Checklist (antes de cerrar fase)

- [ ] Proyecto compila sin warnings
- [ ] Todos los 16 AC marcados ✅
- [ ] Al menos 2 tests placeholder pasan
- [ ] Validación manual realizada
- [ ] `git log` muestra al menos 1 commit
- [ ] Sin código comentado innecesario
- [ ] Sin `Debug.Log` olvidados
- [ ] Sin TODOs sin resolver (`grep -r "TODO" Assets/` debe ser
  razonablemente acotado, solo permitido en bloques específicos)
- [ ] Documentación de la fase (este archivo) marca estado
  "Completado"
- [ ] Siguiente fase (Phase 01) puede comenzar sin blockers

---

## ⚠️ Riesgos específicos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Paquetes NGO incompatibles con Unity 6 | Bloqueante | Verificar versiones en Package Manager antes de instalar; fallback a LTS NGO 1.x si es necesario |
| Asmdef mal configurado causa ciclos | Bloqueante | Empezar simple sin referencias cruzadas; agregar refs gradualmente |
| Git no sube archivos `.meta` | Bloqueante | Comprobar `.gitignore` NO excluye `*.meta` |
| Unity tarda en cargar paquetes | Bajo | Esperar 5-10 minutos en la primera importación |
| Script compiler falla por usar Unity API en Domain | Bloqueante | Regla dura: cero `using UnityEngine` en Domain. Code review al final |
| Documentación queda obsoleta rápido | Bajo | Tratar los `.md` como código, versionar con commits |

---

## 💾 Commits esperados

```bash
# En orden aproximado
1. docs: add initial Game Design Document and detailed phase plans
2. chore: add packages NGO, Cinemachine, Collections
3. feat(architecture): create asmdefs for clean architecture
4. feat(domain): add base entities (Card, Unit, Tower, Player)
5. feat(domain): add value objects (ElixirAmount, TilePosition, Damage)
6. feat(domain): add enums (CardType, PlayerSide, GamePhase)
7. feat(domain): add interfaces ICardRepository, IDeckRepository
8. feat(application): add interfaces (INetworkSession, IInputService, ...)
9. feat(application): add UseCase interfaces (DeployCard, ResolveAttack, ...)
10. feat(infrastructure): add CardSO base class and 3 derivatives
11. feat(infrastructure): add JsonFileDeckRepository, PlayerProgressRepository
12. feat(presentation): add GameCompositionRoot and GameContext
13. chore: create 12 CardSO placeholder assets
14. feat(scene): create Bootstrap.unity with Cinemachine 2D camera
15. chore: initial git setup, first commit
```

---

## 📤 Deliverable (qué puede hacer el equipo al terminar)

> "El proyecto Unity abre sin errores, tiene arquitectura Clean
> Architecture configurada con 5 capas y sus asmdef, las 12 cartas
> del folklore CR existen como ScriptableObject vacíos, los paquetes
> para multijugador y cámara están instalados, git está inicializado
> con `.gitignore` Unity, y la documentación está completa. Listo
> para empezar a programar reglas de juego en Fase 1."

---

## 🔗 Next Phase

➡️ **PHASE 01**: Core Local — primera carta funcional (La Llorona)

---

**Última actualización**: [pendiente al cerrar la fase]
**Owner**: Pocho
**Reviewer**: Auto-revisión (proyecto personal)
