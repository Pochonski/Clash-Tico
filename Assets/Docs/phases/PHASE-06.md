# PHASE 06 — UI/UX Completa, HUD y Pantallas con Navbar

⏱️ **Tiempo estimado**: 1.5 semanas
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 05
➡️ **Habilita**: Phase 07

---

## 🎯 Goal

Construir el **shell de pantallas** completo: pantalla de carga,
navegación con navbar inferior (Inicio, Mazos, Tienda, Batalla,
Configuración), HUD de batalla pulido con feedback visual, y
cinemática de cámara con Cinemachine. La experiencia de usuario debe
sentirse como un juego **pulido** y no un prototipo.

---

## ✅ Acceptance Criteria

### Pantalla de carga

- [ ] **AC1**: Pantalla `LoadingScreen` con logo, spinner y tips
  rotativos cada 3s
- [ ] **AC2**: Tips vienen de una lista de 20+ frases folclóricas
- [ ] **AC3**: Auto-transición a `MainShell` cuando Unity termine
  de cargar assets
- [ ] **AC4**: Botón "Saltar" funciona (pero se recomienda esperar)

### MainShell y Navbar

- [ ] **AC5**: Escena `MainShell.unity` es persistente y contiene
  el NavBar y el ScreenContainer
- [ ] **AC6**: NavBar inferior con 5 tabs: Inicio, Mazos, Tienda,
  Batalla, Configuración
- [ ] **AC7**: Cada tab activa su pantalla correspondiente
- [ ] **AC8**: Indicador visual del tab activo
- [ ] **AC9**: NavBar OCULTO durante `BattleScreen`
- [ ] **AC10**: Al volver de batalla → vuelve al tab previamente
  activo

### Pantallas individuales

- [ ] **AC11**: `HomeScreen` con avatar, botón "¡BATALLA!", stats
  rápidos, accesos directos (Editar mazo, Ver colección)
- [ ] **AC12**: `ShopScreen` placeholder "Próximamente" (estructura
  lista)
- [ ] **AC13**: `SettingsScreen` con sliders de volumen música/SFX,
  idioma, créditos
- [ ] **AC14**: `CollectionScreen` (ya existe de Fase 4) accesible
  desde aquí

### HUD de batalla

- [ ] **AC15**: HUD muestra elixir (0/10), mano (4 cartas), tiempo
  restante, marcador de torres (3-3 a 0-3)
- [ ] **AC16**: Cartas en mano se atenúan si elixir insuficiente
- [ ] **AC17**: Feedback visual al invocar: carta se mueve al
  tablero, efecto de spawn
- [ ] **AC18**: Damage numbers flotantes
- [ ] **AC19**: Hit flash en unidades/torres al recibir daño
- [ ] **AC20**: Partículas para: invocación, ataque, muerte, hechizos

### Cámara

- [ ] **AC21**: Cinemachine 2D con cinemática suave
- [ ] **AC22**: Cámara sigue la acción cuando invocación es lejos
- [ ] **AC23**: Pan con click derecho + drag
- [ ] **AC24**: Zoom con scroll wheel (entre límites)
- [ ] **AC25**: Zoom in automático al inicio de partida

### Modal de resultado

- [ ] **AC26**: Al terminar partida → `MatchResultModal` aparece
- [ ] **AC27**: Modal muestra Victoria/Derrota/Empate, stats
  finales, recompensas (placeholder)
- [ ] **AC28**: Botón "Salir al inicio" oculta modal y vuelve a
  HomeScreen

---

## 📦 Scope (In)

- Pantalla de carga
- MainShell con navbar inferior persistente
- 5 pantallas nuevas (Home, Shop, Settings) + integración de las
  existentes (Collection, DeckBuilder, BattleLobby)
- HUD de batalla pulido
- Feedback visual completo (daño, partículas)
- Cinemachine integration
- Modal de resultado

## 🚫 Out of Scope

- ❌ Multijugador real (red) — ya hecho en Fase 5
- ❌ Sprites finales, animaciones únicas — Fase 7
- ❌ Audio (música/SFX) — Fase 8
- ❌ Tienda real (solo placeholder "Próximamente")
- ❌ Internacionalización (solo español esta fase)
- ❌ Tutorial del juego (se podría hacer aquí o Fase 9)

---

## 📝 Tasks

### Pantallas base

1. [ ] Pantalla `LoadingScreen` con animaciones (fade in/out)
2. [ ] Escena `MainShell.unity` con NavBar y ScreenContainer
3. [ ] Componente `NavBarController` (gestiona tabs)
4. [ ] Servicio `SceneUINavigationService` (show/hide screens)
5. [ ] Pantalla `HomeScreen` con layout y elementos
6. [ ] Pantalla `ShopScreen` placeholder
7. [ ] Pantalla `SettingsScreen` con sliders
8. [ ] Modal `MatchResultModal`
9. [ ] Transición animada entre pantallas (fade o slide)

### HUD de batalla

10. [ ] HUD Canvas con todos los elementos
11. [ ] Script `BattleHUDController` actualizando datos en vivo
12. [ ] Indicador de elixir (barra animada)
13. [ ] Cartas en mano con costo, elixir disponible (atenuar si
    insuficiente)
14. [ ] Tiempo restante (cuenta regresiva)
15. [ ] Marcador de torres (visual corazonada)
16. [ ] Damage numbers flotantes (TextMeshPro siguiendo posición)
17. [ ] Hit flash (sprite cambia a blanco y vuelve)
18. [ ] Partículas de invocación
19. [ ] Partículas de ataque (golpe)
20. [ ] Partículas de muerte

### Cámara

21. [ ] `CinemachineCamera` configurado para 2D top-down
22. [ ] Componente `BattleCameraController` (pan/zoom)
23. [ ] Zoom in al inicio (de overview a posición inicial)
24. [ ] Follow cuando invocación es lejos
25. [ ] Cinemática de fin de partida (zoom out)

### Polish

26. [ ] Tooltips en botones
27. [ ] Cursor cambia en zonas interactivas
28. [ ] Animación de "barajando cartas" al inicio
29. [ ] Settings guardan preferencias (PlayerPrefs)
30. [ ] Settings persisten entre sesiones

---

## 🧪 Tests / Validation

### Tests unitarios

```csharp
public class LoadingScreenTipsTests
{
    [Fact]
    public void Tips_RotateEvery3Seconds()
    {
        var tips = new LoadingTipsService();
        var initial = tips.Current;

        // simulate 3 seconds
        for (int i = 0; i < 30; i++) tips.Tick(0.1f);

        Assert.NotEqual(initial, tips.Current);
    }
}

public class SettingsRepositoryTests
{
    [Fact]
    public void Settings_SaveAndLoad_PersistsVolume()
    {
        var repo = new PlayerPrefsSettingsRepository();
        repo.SetMusicVolume(0.7f);
        repo.SetSFXVolume(0.3f);

        var loaded = repo.Load();

        Assert.Equal(0.7f, loaded.MusicVolume);
        Assert.Equal(0.3f, loaded.SFXVolume);
    }
}
```

### Validación manual

- [ ] Abrir juego → Pantalla de carga → MainShell aparece
- [ ] Click en Inicio → HomeScreen
- [ ] Click en Mazos → DeckBuilderScreen
- [ ] Click en Tienda → "Próximamente"
- [ ] Click en Configuración → sliders funcionan
- [ ] Click en Batalla → BattleLobbyScreen
- [ ] En batalla, HUD muestra elixir, mano, tiempo
- [ ] Invocar carta → feedback visual claro
- [ ] Daño a unidad → número de daño aparece, hit flash
- [ ] Muerte de unidad → partículas, fade out
- [ ] Finalizar partida → MatchResultModal aparece
- [ ] Click "Salir al inicio" → HomeScreen
- [ ] NavBar desaparece durante batalla y reaparece al volver
- [ ] Pan y zoom cámara funcionan
- [ ] Settings persisten al cerrar y reabrir

---

## 📋 Validation Checklist

- [ ] AC1-AC28 ✅
- [ ] Tests unitarios pasan
- [ ] Sin glitches visuales (UI que parpadea, posiciones malas)
- [ ] Performance: 60 fps en pantalla de batalla
- [ ] Tip rotación sin bugs
- [ ] Settings persisten correctamente
- [ ] Sin memoria: no hay GameObjects fantasma al cambiar pantallas
- [ ] Sin errores en consola tras 5 min de juego

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Cinemachine no funciona en 2D | Medio | Fallback a script custom de pan/zoom |
| Damage numbers pierden referencia a entidad | Bajo | Pool de objetos para reusar |
| NavBar overlay cubre gameplay | Alto | Diseño responsive + ocultar durante batalla |
| Settings persisten pero UI no las refleja | Bajo | Subscribe a evento `OnSettingsChanged` |
| 5+ pantallas cargadas en memoria | Bajo | Carga aditiva + descarga al cambiar |
| Texto ilegible con tamaños variados | Medio | Estilos de fuente predefinidos (header / body / caption) |
| Tips repetidos consecutivamente | Bajo | Aumentar lista o algoritmo de "no repetir último" |
| Cancelar modal en partida | Alto | Modal no se cancela con ESC durante resultado |

---

## 💾 Commits esperados

```bash
feat(ui): add LoadingScreen with rotating tips
feat(ui): add MainShell with persistent navbar
feat(ui): add HomeScreen with battle entry
feat(ui): add ShopScreen placeholder
feat(ui): add SettingsScreen with sliders
feat(ui): add MatchResultModal
feat(infrastructure): add SceneUINavigationService
feat(hud): add BattleHUDController with live updates
feat(hud): add damage numbers with object pooling
feat(hud): add hit flash on units and towers
feat(vfx): add spawn/attack/death particles
feat(camera): add Cinemachine integration with pan/zoom
feat(settings): add PlayerPrefs persistence
test(settings): add PlayerPrefsSettingsRepository tests
docs(phase-06): mark phase as completed
```

---

## 📤 Deliverable

> "El juego tiene todas las pantallas completas (carga, inicio,
> mazos, tienda, batalla, configuración, modal de resultado). La
> navegación es intuitiva con navbar inferior. El HUD de batalla es
> pulido con feedback visual rico. La cámara Cinemachine sigue la
> acción. La experiencia se siente como un juego pulido y no un
> prototipo."

---

## 🔗 Next Phase

➡️ **PHASE 07**: Arte final (sprites generados con IA, post-procesado)

---
