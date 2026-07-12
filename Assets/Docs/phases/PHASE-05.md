# PHASE 05 — Networking (Host + Join, Partida Online)

⏱️ **Tiempo estimado**: 3 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 04
➡️ **Habilita**: Phase 06

---

## 🎯 Goal

Dos jugadores en máquinas distintas pueden jugar una **partida
completa online** (1v1) usando Netcode for GameObjects. El host
controla la lógica de juego server-authoritative, el cliente solo
envía inputs y renderiza. Validación de: invocación, movimiento,
combate, victoria/derrota sincronizadas.

---

## ✅ Acceptance Criteria

### Lobby y conexión

- [ ] **AC1**: Pantalla `BattleLobbyScreen` muestra opciones: "Crear
  partida (Host)" o "Unirse por IP"
- [ ] **AC2**: Host inicia `NetworkManager.Singleton.StartHost()`
  con éxito
- [ ] **AC3**: Cliente introduce IP y llama
  `NetworkManager.Singleton.StartClient()`
- [ ] **AC4**: Ambos lados ven mensaje "Conectando..." durante
  conexión
- [ ] **AC5**: Si falla la conexión, mensaje claro al usuario
  (timeout, IP inválida, etc.)
- [ ] **AC6**: Una vez conectados, transición automática a
  `BattleScreen`

### Sincronización

- [ ] **AC7**: Ambos lados ven el mismo estado del juego al inicio
  de la partida (mismos mazos, mismo mapa)
- [ ] **AC8**: Elixir regenera al mismo ritmo en ambos lados
- [ ] **AC9**: Cuando jugador A invoca carta, jugador B la ve
  aparecer en menos de 200ms (latencia razonable)
- [ ] **AC10**: Solo el jugador propietario del mazo puede invocar
  sus cartas (validación server-side)
- [ ] **AC11**: Unidades se mueven en el cliente (predicción local)
  y reconcilian con el servidor
- [ ] **AC12**: HP de torres se sincroniza
- [ ] **AC13**: Victoria detectada en servidor, propagada a
  ambos clientes
- [ ] **AC14**: Pantalla de victoria/derrota aparece en ambos

### Robustez

- [ ] **AC15**: Si un cliente se desconecta, el host recibe
  notificación y termina la partida
- [ ] **AC16**: Si el host se desconecta, el cliente recibe
  notificación y vuelve al lobby
- [ ] **AC17**: Reconexión intentada al lobby sin crash

### Arquitectura

- [ ] **AC18**: Lógica de juego en `Server-authoritative`: cliente
  solo envía intents (RPC), servidor valida y aplica
- [ ] **AC19**: `INetworkSession` interface implementado con NGO
- [ ] **AC20**: Tests unitarios de Use Cases que usan
  `INetworkSession` mock

---

## 📦 Scope (In)

- Implementación de `NetcodeNetworkSession`
- NetworkBehaviour para Units, Towers, Structures
- NetworkVariables para estado de juego (elixir, HP, score)
- Server RPCs para acciones de jugador (invocar carta)
- Client RPCs para feedback (animaciones, sonidos)
- Pantalla `BattleLobbyScreen`
- Sincronización de mazos pre-partida
- Sistema de victoria/derrota server-side
- Manejo de desconexión

## 🚫 Out of Scope

- ❌ Matchmaking online (servidor de matches) — en esta fase solo
  Host/Join por IP directa
- ❌ Anti-cheat — solo server-authoritative básico
- ❌ Sincronización de UI (carga visual) — fase 6
- ❌ Replay o spectating
- ❌ Múltiples partidas simultáneas
- ❌ Persistencia de estadísticas online
- ❌ Tienda o progresión cross-player

---

## 📝 Tasks

### Infrastructure / Networking

1. [ ] Agregar paquete `com.unity.netcode.gameobjects` y
   `com.unity.transport` (ya hecho en Phase 0)
2. [ ] Crear `NetcodeNetworkSession` implementando `INetworkSession`
3. [ ] Crear `ServerRpcs` con utilidades: `RequestDeployCardServerRpc`,
   `RequestEndTurnServerRpc`, etc.
4. [ ] NetworkBehaviour: `UnitController`, `TowerController`,
   `StructureController`
5. [ ] `NetworkVariable<int>` para HP de torres
6. [ ] `NetworkVariable<float>` para elixir por jugador
7. [ ] Spawn de unidades vía `NetworkObject.Spawn()`
8. [ ] Despawn de unidades al morir
9. [ ] NetworkTransform para sincronizar posición
10. [ ] Validación server-side: ¿es tu turno? ¿tienes elixir?

### Lobby

11. [ ] Pantalla `BattleLobbyScreen` (Host / Join UI)
12. [ ] Input field para IP del host
13. [ ] Botón "Crear partida"
14. [ ] Botón "Unirse a partida"
15. [ ] Estado "Buscando..." durante conexión
16. [ ] Estado "Conectado" pre-partida
17. [ ] Selección de mazo en lobby (mantiene mazos de Fase 4)

### Game Flow

18. [ ] Sincronizar mazos al iniciar partida
19. [ ] Sincronizar mano de cada jugador
20. [ ] Sincronizar estado de juego (Phase, time, score)
21. [ ] Server RPC para invocar carta (ServerRpcParams con
    SenderClientId)
22. [ ] Validación server-side del intento
23. [ ] Broadcast a otros clientes
24. [ ] Detección de torre destruida server-side
25. [ ] Broadcast victoria/derrota
26. [ ] Pantalla resultado sincronizada

### Desconexión

27. [ ] Callback de NetworkManager.OnClientDisconnectCallback
28. [ ] Manejo de abandono (host sale → cliente vuelve al lobby)
29. [ ] Manejo de abandono (cliente sale → host termina partida)

---

## 🧪 Tests / Validation

### Tests unitarios

```csharp
public class DeployCardUseCaseTests_WithNetworkMock
{
    [Fact]
    public void DeployCard_ValidRequest_SpawnsUnit()
    {
        var mockNetwork = new MockNetworkSession();
        var useCase = new DeployCardUseCase(
            cardRepo: TestCardRepo,
            network: mockNetwork);

        useCase.Execute(playerId: 1, cardId: "llorona",
            position: new TilePosition(5, 5));

        Assert.True(mockNetwork.WasUnitSpawned);
    }

    [Fact]
    public void DeployCard_InsufficientElixir_RejectsRequest()
    {
        var mockNetwork = new MockNetworkSession();
        var useCase = new DeployCardUseCase(
            cardRepo: TestCardRepo,
            network: mockNetwork);

        // Setup: jugador con 0 elixir
        SetupPlayerElixir(playerId: 1, amount: 0);

        useCase.Execute(playerId: 1, cardId: "llorona",  // cost 4
            position: new TilePosition(5, 5));

        Assert.False(mockNetwork.WasUnitSpawned);
    }
}
```

### Validación manual (2 máquinas / 2 instancias)

- [ ] Máquina A: Host → "Esperando jugador..."
- [ ] Máquina B: Join con IP de A → "Conectado"
- [ ] Ambas ven escena `Arena_01`
- [ ] Máquina A invoca Llorona → aparece en ambas
- [ ] Maquina B invoca Muerte → aparece en ambas
- [ ] Las unidades se mueven y atacan torres
- [ ] HP de torres se sincroniza (destruir torre en A → B ve explosión)
- [ ] Una torre cae → "Victoria" en una, "Derrota" en la otra
- [ ] Máquina A cierra → Máquina B ve "Oponente desconectado"
- [ ] Test con 2 ventanas (2 instancias de Unity en misma máquina):
  funciona en localhost

---

## 📋 Validation Checklist

- [ ] AC1-AC20 ✅
- [ ] 2 instancias de Unity pueden jugar conectadas por localhost
- [ ] 2 máquinas distintas pueden jugar por LAN
- [ ] Sin bugs críticos de sincronización
- [ ] Performance: la unidad se ve fluida en ambos lados (30 fps mínimo)
- [ ] Sin "teleports" raros al mover unidades
- [ ] Reconexión fluida sin necesidad de reinstalar

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Latencia alta hace partidas injugables | Alto | Client-side prediction + server reconciliation; interpolar posición |
| Netcode NGO complejo para primerizo | Alto | Hacer sub-fase por sub-fase (primero solo Hosting, luego join, luego gameplay) |
| Desincronización (mismo estado, distinta vista) | Alto | Single source of truth: el servidor. Cliente solo renderiza |
| Cheating: cliente modifica variables locales | Alto | Server-authoritative estricto; validar cada RPC |
| NetworkObject no se spawnea correctamente | Medio | Verificar que se llama `Spawn()` después de `Instantiate()` |
| Reconexión causa crash | Medio | Try-catch en callbacks; cleanup de objetos de red |
| NetworkTransform lag visual | Bajo | Interpolar posición en cliente, suavizar |
| 100+ NetworkObject en mapa | Bajo | Phase 6+ testea performance |

---

## 💾 Commits esperados

```bash
feat(network): add NetcodeNetworkSession implementing INetworkSession
feat(network): add ServerRpcs for card deployment validation
feat(network): add NetworkBehaviour controllers (Unit, Tower, Structure)
feat(network): add NetworkVariables for elixir, HP, score
feat(network): implement server-authoritative spawn logic
feat(network): add disconnect handling callbacks
feat(lobby): add BattleLobbyScreen with host/join UI
feat(gameplay): sync match start state (mazos, manos)
feat(gameplay): sync deploy request validation server-side
feat(gameplay): sync tower destruction event
feat(gameplay): sync victory/defeat event
test(application): add DeployCardUseCase tests with MockNetworkSession
docs(phase-05): mark phase as completed
```

---

## 📤 Deliverable

> "Como jugador, puedo crear una partida online (Host) o unirme a
> una con IP. Una vez conectado, ambos jugadores vemos la arena
> sincronizada, pueden invocar cartas, las unidades se mueven
> correctamente en ambos lados, las torres reciben daño visible, y
> se detecta victoria/derrota. La primera partida online funciona
> end-to-end. Todavía falta pulir UX, pero el core multi funciona."

---

## 🔗 Next Phase

➡️ **PHASE 06**: UI/UX completa, HUD, todas las pantallas, navbar

---
