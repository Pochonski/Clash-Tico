# PHASE 01 — Core Local (Una carta funcional)

⏱️ **Tiempo estimado**: 1 semana
🎯 **Estado**: ✅ **Completada**
📌 **Depende de**: Phase 0 (completada)
➡️ **Habilita**: Phase 02

> ✅ **Completada**: commit `566737d feat(arena): Phase 1 — 2 units
> fighting on a 18x24 arena` + `c051683 fix(arena): restore unit spawn
> position SerializeFields (Vector2Int)`. Resultado: arena 18x24
> con 2 unidades (Llorona + Cegua con stats reales) que pelean
> automáticamente, HP visible en HUD, win condition al morir ambas.

> 🔄 **Refactor importante**: la lógica de "spawn al click" que
> originalmente estaba planeada para esta fase se movió a
> **Phase 02** (PHASE-02.md) junto con la mano de cartas y el
> sistema de elixir. Phase 01 se enfoca solo en el combat loop básico.

---

## 🎯 Goal

Lograr que **La Llorona** (Tanque, la carta seleccionada para esta
fase) pueda ser invocada, se mueva automáticamente, ataque, **aplique
su aura de ralentización** y deje un **charco al morir**. El primer
visual único del juego también queda validado en esta fase: la
**niebla azul** alrededor de La Llorona.

Después de esta fase, el ciclo más básico del juego está validado:
**carta → invocación → combate → resultado**, y se demuestra que el
principio "1 habilidad + 1 visual" de las 12 cartas simplificadas
funciona en práctica.

---

## ✅ Acceptance Criteria (Definition of Done)

Cada AC es **binario** (cumple/no cumple):

- [ ] **AC1**: La escena `Arena_01.unity` está creada con tilemap 2D
- [ ] **AC2**: Existe 1 torre aliada (izquierda) y 1 torre enemiga
  (derecha), cada una con HP, sprite y barra visible
- [ ] **AC3**: La carta `LloronaCard.asset` (UnitCardSO) existe y está
  enlazada al prefab correspondiente
- [ ] **AC4**: Al clickear "Llorona" en mano → aparece preview de
  posición en la arena
- [ ] **AC5**: Al confirmar click en zona válida → La Llorona se
  spawnea en esa posición en menos de 0.5s
- [ ] **AC6**: Si el click es fuera del área válida, se cancela sin
  spawnear
- [ ] **AC7**: La Llorona camina automáticamente hacia el objetivo más
  cercano (torre si no hay tropas)
- [ ] **AC8**: La Llorona ataca cuerpo a cuerpo en su rango (1 tile)
- [ ] **AC9**: La unidad recibe daño de la torre enemiga y muere al
  llegar a 0 HP
- [ ] **AC10**: Existe un HUD mínimo con: elixir (sin regeneración
  aún), mano (4 slots, 1 ocupado), tiempo restante
- [ ] **AC11**: Al destruir la torre enemiga, aparece estado
  "Victoria"
- [ ] **AC12**: Al pasar 3 min sin victoria, aparece estado "Derrota"
- [ ] **AC13**: Existe botón "Reset" para reiniciar la escena y probar
  de nuevo
- [ ] **AC14**: Toda la lógica de combate está en
  Domain/Application, NO en MonoBehaviour
- [ ] **AC15**: Existe al menos un test unitario que valida
  `Llorona` buscando torre enemiga como target prioritario
- [ ] **AC16**: La Llorona aplica aura de ralentización 3 tiles
  (-25% velocidad a enemigos; visual: niebla azul)
- [ ] **AC17**: Al morir La Llorona, deja charco de lágrimas 2
  segundos que ralentiza 20% a quien lo pise

---

## 📦 Scope (In)

- Tilemap 2D básico (top-down, no isométrico aún en esta fase)
- 2 torres con HP, sprite, barra de vida visible
- La Llorona: 1 Prefab + 1 CardSO + 1 Behavior
- Click → preview → confirm → spawn
- Movimiento automático simple (NavMesh o Vector2.MoveTowards)
- Ataque cuerpo a cuerpo con daño aplicado
- HUD con 3 textos (elixir / mano / tiempo) — placeholders visuales
- Estados de juego: Setup → Playing → Victory / Defeat

## 🚫 Out of Scope (no se hace aquí)

- ❌ Mazo barajado, mano rotando, deck building — Fase 2/4
- ❌ Elixir regenerándose (se ve en HUD pero el valor no aumenta)
- ❌ Cualquier otra carta que no sea La Llorona
- ❌ Multijugador / red
- ❌ Sprites finales / arte generado con IA (placeholders simples)
- ❌ Sonido
- ❌ Animaciones complejas (sprite estático basta)
- ❌ Mecánica especial de Llorona **compleja** (ahora aura + charco
  son parte **dentro** de Phase 1, son las 2 mecánicas mínimas de
  La Llorona)
- ❌ UI de menú principal, navbar, Configuración
- ❌ Cámara Cinemachine con seguimiento (cámara estática)

---

## 📝 Tasks (orden sugerido)

1. [ ] Crear escena `Arena_01.unity` con tilemap + cámara 2D ortográfica
2. [ ] Modelar en Domain: `Tower`, `Unit`, `TilePosition`
3. [ ] Modelar en Application: `SpawnUnitUseCase`,
   `MoveUnitUseCase`, `ResolveAttackUseCase`,
   `TickGameTimeUseCase`
4. [ ] Crear MonoBehaviour `TowerView` que sincroniza con entidad
   `Tower` (patrón adapter delgado)
5. [ ] Crear MonoBehaviour `UnitView` que sincroniza con entidad `Unit`
6. [ ] Configurar NavMesh o lógica de pathfinding simple en Prefab
   Llorona
7. [ ] Crear `LloronaCard.asset` con stats tentativos
   (HP: 800, Daño: 60, Velocidad ataque: 1.5s)
8. [ ] Crear Prefab Llorona con sprite placeholder (color plano)
9. [ ] Implementar `UnityInputService` (detección de click, raycast)
10. [ ] Preview de spawn (sprite transparente en posición)
11. [ ] Validación de zona válida (solo mitad izquierda)
12. [ ] Confirmación de spawn (click + spawn)
13. [ ] HUD mínimo (Canvas con 3 TextMeshPro)
14. [ ] Implementar loop: Setup (3s) → Playing → Result
15. [ ] Botón Reset (recarga escena)

---

## 🧪 Tests / Validation

### Tests unitarios (Application.Tests)

```csharp
public class MoveUnitUseCaseTests
{
    [Fact]
    public void Unit_MoveTowardEnemyTower_PathIsDirect()
    {
        var unit = new Unit(...);
        var tower = new Tower(side: PlayerSide.Enemy, ...);
        var useCase = new MoveUnitUseCase();

        useCase.Move(unit, tower.Position);

        Assert.True(unit.HasPath);
    }

    [Fact]
    public void Unit_NoTargets_DefaultsToEnemyTower()
    {
        var unit = new Unit(...);
        var noTroops = new List<Unit>();
        var towers = new List<Tower> { enemyTower };
        var target = new TargetingService().SelectTarget(unit, noTroops, towers);

        Assert.Equal(enemyTower, target);
    }
}
```

### Validación manual (playtesting con vos mismo)

Pruebas mínimas al terminar:
- [ ] Click en Llorona → preview aparece
- [ ] Click en zona enemiga → spawn inmediato
- [ ] Click en zona aliada → spawn válido (mitad izquierda)
- [ ] Click fuera del mapa → cancela, no spawn
- [ ] Llorona camina y llega a la torre
- [ ] Llorona ataca la torre 3+ veces antes de morir
- [ ] La torre dispara a Llorona cuando está en rango
- [ ] Llorona muere → desaparece
- [ ] Torre enemiga llega a 0 HP → pantalla "Victoria"
- [ ] Botón "Reset" → escena reinicia correctamente

---

## 📋 Validation Checklist (antes de cerrar fase)

- [ ] Proyecto compila sin warnings
- [ ] Todos los 15 AC marcados ✅
- [ ] Al menos 2 tests unitarios pasan
- [ ] Validación manual realizada por 1+ persona
- [ ] Sin código comentado innecesario
- [ ] Sin TODOs sin resolver
- [ ] Sin archivos `Debug.Log` olvidados en producción
- [ ] Commits estructurados por feature (ver lista abajo)
- [ ] Documentación de la fase (este archivo) actualizada con
  estado "Completado" y fecha

---

## ⚠️ Riesgos específicos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| NavMesh no funciona en 2D top-down | Medio | Fallback a `Vector2.MoveTowards` + steering simple |
| Llorona muy fuerte/débil | Bajo | Stats placeholder; balance fino en Fase 3 |
| Tilemap 2D ortográfico limitado | Bajo | Usar GameObjects planos con sorting layers si tilemap bloquea |
| Click no detecta zona válida | Medio | Debug visual con `OnDrawGizmos` en editor para ver raycast |
| MonoBehaviour tiene lógica de combate | Bloqueante | Code review para verificar; regla "Domain no usa Unity" |

---

## 💾 Commits esperados

```bash
feat(domain): add Tower and Unit entities
feat(domain): add TilePosition value object
feat(application): add SpawnUnitUseCase
feat(application): add MoveUnitUseCase
feat(application): add ResolveAttackUseCase
feat(infrastructure): add TowerView and UnitView MonoBehaviours
feat(cards): add Llorona CardSO and prefab
feat(scene): create Arena_01 with tilemap and camera
feat(input): implement UnityInputService with click and raycast
feat(gameplay): implement unit spawn, move, attack loop
feat(ui): add minimal HUD for elixir, hand, timer
test(application): add MoveUnitUseCase tests
docs(phase-01): mark phase as completed
```

---

## 📤 Deliverable (qué puede hacer el usuario al terminar)

> "Puedo invocar 1 Llorona en mi mitad del mapa, ella camina sola
> hacia la torre enemiga, la ataca, y puede morir. Si mata la torre,
> gano. Si pasan 3 minutos, pierdo."

**Versión jugable mínima end-to-end del loop de combate**, sin más
features que el click → spawn → walk → attack → death → win/loss.

---

## 🔗 Next Phase

➡️ **PHASE 02**: Batalla Mínima (3 cartas, mazo, elixir)

---

**Última actualización**: [pendiente al cerrar la fase]
**Owner**: Pocho
**Reviewer**: Auto-revisión (proyecto personal)
