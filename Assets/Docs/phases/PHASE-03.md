# PHASE 03 — 12 Cartas Jugables en Local

⏱️ **Tiempo estimado**: 2.5 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 02
➡️ **Habilita**: Phase 04

> 📦 **Inventario visual**: ver [`../ART_ASSETS_INVENTORY.md`](../ART_ASSETS_INVENTORY.md)
> para saber qué sprites de cartas ya están generados.

---

## 🎯 Goal

Las 12 cartas del folklore costarricense están implementadas, cada
una con su mecánica especial funcional (incluidas transformaciones,
resurrecciones, cargas, raíces, hechizos invisibles). Se puede
probar localmente cualquier combinación. El mazo inicial tiene las
12 cartas disponibles; el jugador todavía no elige mazo (eso es Fase
4).

---

## ✅ Acceptance Criteria

### Generales

- [ ] **AC1**: Las 12 cartas existen en `Assets/ScriptableObjects/Cards/`
- [ ] **AC2**: Cada carta tiene un `UnitCardSO` o `StructureCardSO`
  con stats placeholder alineados con su clase (ver
  [`08-CLASSES.md`](../08-CLASSES.md))
- [ ] **AC3**: Cada carta tiene un prefab asociado
- [ ] **AC4**: Las 12 cartas son invocables desde el mazo
- [ ] **AC4bis**: Cada carta tiene **1 habilidad principal + máximo
  1 pasiva simple**. Sin mecánicas compuestas (no más de 2 efectos
  por carta). Regla de diseño fija para evitar complejidad innecesaria.

### Mecánicas funcionales (1 por carta, simple y testeable)

- [ ] **AC5**: **La Llorona** (Tanque) tiene aura de ralentización 3
  tiles (-25%) + charco de lágrimas al morir (2s, -20%)
- [ ] **AC6**: **La Cegua** (Asesino) spawnea humana invisible (no aggroe,
  2x vel) y transforma a monstruosa al primer contacto
- [ ] **AC7**: **El Cadejo** (Tanque) tiene aura de protección 2
  tiles (+15% HP a aliados)
- [ ] **AC8**: **El Pisiuicas** (Luchador Win) hace Pacto de curación
  cada 3 golpes (+10% HP, animado con sello de fuego)
- [ ] **AC9**: **El Duende** (Invocador) suelta 1 duendecito cada 4s
  (max 3 vivos)
- [ ] **AC10**: **La Mona** (Luchador) tiene Rugido AoE 2.5 tiles cada
  8s (empujón + aturdimiento 1.5s)
- [ ] **AC11**: **La Muerte** (Tanque) resucita una vez con 40% HP +
  furia 5s (+30% vel. atk, +20% daño)
- [ ] **AC12**: **La Carreta** (Estructura) spawnea 2 bueyes fantasma
  cada 6s (max 6, invisibles hasta atacar, van a torre más cercana)
- [ ] **AC13**: **La Tulevieja** (Soporte) lanza raíces enraizantes
  cada 7s (2.5s al enemigo más cercano)
- [ ] **AC14**: **El Jinete** (Tanque) ejecuta carga inicial 3 tiles
  al spawnear, repetible cada 10s
- [ ] **AC15**: **El Malacrianza** (Luchador Win) hace carga inicial
  + Pisotón AoE 1.5 tiles cada 12s
- [ ] **AC16**: **La Bruja** (Mago) lanza cohete ranged + Conjuro AoE
  2x2 cada 10s

### Visuales

- [ ] **AC17a**: Arena visual integrado (imagen AI en lugar de sprite verde runtime) ✅ imagen lista en `/home/pocho/Downloads/arena/Arena.jpg`
- [ ] **AC17b**: 6 torres con sprites reales integrados (3 por lado: 1 volcán + 2 chozas) ✅ 4 imágenes listas en `/home/pocho/Downloads/arena/`
- [ ] **AC17**: Cada mecánica tiene un **visual único y reconocible**
  (aura azul, raíces, onda de choque, etc.). Ver tabla de visuales
  en [`02-CARDS-CATALOG.md`](../02-CARDS-CATALOG.md)
- [ ] **AC18**: Los visuales son legibles con 20+ unidades en pantalla
- [ ] **AC19**: Ninguna mecánica depende solo de números — siempre
  hay un efecto visual que comunique qué está pasando

### Estructurales

- [ ] **AC20**: Mock de ambos lados en pantalla (1P izquierda, 2P
  derecha con IA simple para testear)
- [ ] **AC21**: Ajustes iniciales de stats (HP, daño, costo) según
  la tabla de clases
- [ ] **AC22**: Cada mecánica principal tiene al menos 1 test
  unitario
- [ ] **AC23**: Validación de 30 min de gameplay con todas las cartas
  invocadas sin crashes
- [ ] **AC24**: Cada carta respeta el rango típico de stats de su
  clase (Tanque 1200-1600 HP, Asesino 400-700 HP, etc.)

---

## 📦 Scope (In)

- Las 12 cartas con sus mecánicas especiales funcionales
- Stats placeholder (ajustables en fase posterior)
- Mock 1v1 con IA simple del lado derecho
- Visual placeholder para transformaciones (2 estados)
- Visual placeholder para hechizos invisibles (aura tenue)
- Validación de bugs en cada mecánica

## 🚫 Out of Scope

- ❌ Deck Builder y persistencia — Fase 4
- ❌ Multijugador real — Fase 5
- ❌ Pantallas UI (Loading, Home, Settings, etc.) — Fase 6
- ❌ Arte final — Fase 7
- ❌ Sonido — Fase 8
- ❌ Balance fino — solo stats tentativos

---

## 📝 Tasks

1. [ ] Crear las 12 Card `.asset` con stats placeholder
2. [ ] Crear 12 prefabs (uno por carta)
3. [ ] Implementar Llorona (aura slowdown + charco al morir)
4. [ ] Implementar Cegua (transformación humana/monstruosa + miedo)
5. [ ] Implementar Cadejo (aura protección + mordisco crítico)
6. [ ] Implementar Pisiuicas (Pacto + Llamarada)
7. [ ] Implementar Duende (spawner duendecitos)
8. [ ] Implementar Mona (salto + rugido)
9. [ ] Implementar Muerte (resurrección + marcas)
10. [ ] Implementar Carreta (spawner estático)
11. [ ] Implementar Tulevieja (raíces + maldición del río)
12. [ ] Implementar Jinete (carga inicial + calabaza)
13. [ ] Implementar Malacrianza (carga malcriada + Pisotón)
14. [ ] Implementar Bruja (vuelo + cohete + conjuro + resistencia
    mágica)
15. [ ] Mock IA simple (lado derecho invoca carta aleatoria cada
    10s)
16. [ ] Test smoke: invocar las 12 cartas seguidas sin crash
17. [ ] Ajustar stats si alguna carta es ridículamente OP/UP
18. [ ] Documentar comportamientos edge-case descubiertos

---

## 🧪 Tests / Validation

### Tests unitarios (uno por mecánica especial)

```csharp
// Ejemplo: La Cegua
public class CeguaTransformationUseCaseTests
{
    [Fact]
    public void Cegua_OnContact_TransformsToMonsterForm()
    {
        var cegua = new CeguaUnit(Form.Human);
        var enemy = new TestUnit();

        new CeguaContactUseCase().OnContactWith(cegua, enemy);

        Assert.Equal(Form.Monster, cegua.CurrentForm);
    }

    [Fact]
    public void Cegua_Transformation_AppliesFearInArea()
    {
        var cegua = new CeguaUnit(Form.Human);
        var enemies = GenerateEnemiesInRadius(cegua.Position, radius: 2.5f);
        var initialSpeeds = enemies.Select(e => e.Speed).ToList();

        new CeguaContactUseCase().OnContactWith(cegua, enemies.First());
        new CeguaFearUseCase().ApplyFear(cegua, enemies);

        foreach (var enemy in enemies)
        {
            Assert.True(enemy.Speed < initialSpeeds[enemies.IndexOf(enemy)]);
        }
    }
}

// Ejemplo: La Muerte
public class MuerteResurrectionUseCaseTests
{
    [Fact]
    public void Muerte_FirstDeath_ResurrectsAt40PercentHP()
    {
        var muerte = new MuerteUnit(hp: 1000);
        muerte.TakeDamage(1500);

        var resurrected = muerte.TryResurrect();

        Assert.True(resurrected);
        Assert.Equal(400, muerte.HP);
    }

    [Fact]
    public void Muerte_SecondDeath_DiesFinal()
    {
        var muerte = new MuerteUnit(hp: 1000);
        muerte.TakeDamage(1500);  // Primera muerte
        muerte.TryResurrect();
        muerte.TakeDamage(500);

        var resurrected = muerte.TryResurrect();

        Assert.False(resurrected);
        Assert.True(muerte.IsDead);
    }
}

// Ejemplo: La Carreta
public class CarretaSpawnerUseCaseTests
{
    [Fact]
    public void Carreta_Tick_SpawnsPhantomMules()
    {
        var carreta = new CarretaStructure();
        var muleCountBefore = carreta.SpawnedMules.Count;

        new CarretaSpawnUseCase().Tick(carreta);

        Assert.Equal(muleCountBefore + 2, carreta.SpawnedMules.Count);
    }
}
```

### Validación manual

- [ ] Invocar cada una de las 12 cartas y validar comportamiento
- [ ] Llorona aplica aura slowdown visible
- [ ] Cegua transiciona de humana (rápida, invisible) a monstruosa
  (lenta, fuerte) al contacto
- [ ] Pisiuicas se cura visiblemente al firmar "Pacto"
- [ ] Pisiuicas dispara rayo de fuego (Llamarada)
- [ ] Duende suelta duendecitos visibles
- [ ] Mona salta y ruge (empujón visible)
- [ ] Muerte muere, vuelve a levantarse con animación
- [ ] Carreta spawnea bueyes invisibles (aura tenue), se materializan
  al atacar
- [ ] Tulevieja enraíza enemigos (no se mueven, animación visual)
- [ ] Jinete hace carga inicial al spawnear
- [ ] Jinete ilumina (calabaza brillante, 4 tiles)
- [ ] Malacrianza carga inicial al spawnear (3 tiles)
- [ ] Bruja flota (no es atacada por melee)
- [ ] Mock 2P (IA) funciona al menos 5 min sin loop infinito

---

## 📋 Validation Checklist

- [ ] AC1-AC20 ✅
- [ ] 12+ tests unitarios pasan (uno por mecánica)
- [ ] Playtesting propio: 1 sesión de 30 minutos usando las 12 cartas
- [ ] Sin bugs críticos (crashes, loops infinitos, NaN)
- [ ] Stats parecen "razonablemente" balanceados (no Llorona vs Duende)
- [ ] Documentación de bugs/edge cases
- [ ] Commits siguen convención

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Mecánica de Cegua (transformación) rompe pathfinding | Alto | Desactivar AI durante transformación; reanudar post-tranform |
| 12 cartas con stats desbalanceados | Alto | Iteración rápida de balance; consultar a 1 amigo externo |
| Malacrianza carga inicial mata al propio jugador | Alto | Validar spawn point en mitad izquierda propia |
| Carreta spawner satura el mapa de bueyes | Medio | Tope de 6 bueyes (ya en spec) |
| Muerte resucita sin animación | Bajo | Agregar animación simple de "se levanta" |
| Mona salto entre carriles rompe targeting | Medio | Reset target al aterrizar |
| Performance con muchas unidades | Bajo | Phase 1 usa pocas unidades; se valida performance en Phase 6/9 |
| IA mock 2P rompe | Bajo | Si la IA no funciona, hacer 1P vs dummy sin IA |

---

## 💾 Commits esperados

```bash
feat(cards): add 12 Card assets with placeholder stats
feat(cards): add Llorona aura slowdown mechanic
feat(cards): add Cegua transformation mechanic
feat(cards): add Cadejo aura protection mechanic
feat(cards): add Pisiuicas Pact and Hellfire mechanic
feat(cards): add Duende spawner mechanic
feat(cards): add Mona jump and roar mechanic
feat(cards): add Muerte resurrection and death mark
feat(cards): add Carreta phantom mule spawner
feat(cards): add Tulevieja roots and river curse
feat(cards): add Jinete headless charge and lantern
feat(cards): add Malacrianza angry bull charge
feat(cards): add Bruja flying ranged with magic resistance
feat(ai): add simple 2P mock with random card spawning
test(application): add 12 unit tests (one per mechanic)
docs(phase-03): mark phase as completed
```

---

## 📤 Deliverable

> "Las 12 cartas del folklore costarricense son invocables, cada
> una con su mecánica especial funcional (transformación, resurección,
> cargas, raíces, hechizos, etc.). Puedo probar cualquier combinación
> y ver el comportamiento real. Un mazo básico del juego es jugable
> localmente."

---

## 🔗 Next Phase

➡️ **PHASE 04**: Collection + Deck Builder UI + persistencia

---
