# PHASE 09 — Polish + Build Distribuible + QA Final

⏱️ **Tiempo estimado**: 1 semana
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 08
➡️ **Habilita**: Release / Distribución

---

## 🎯 Goal

El juego está **pulido, balanceado y distribuible**. Builds para
Windows / macOS / Linux funcionan sin errores, han pasado QA con
bugs críticos resueltos, y la versión es presentable. Si se
decide publicar, la build está lista para itch.io/Steam (sin
automatización de publicación esta fase).

---

## ✅ Acceptance Criteria

### Build funcional

- [ ] **AC1**: Build de **Windows** (.exe) se genera sin errores
- [ ] **AC2**: Build de **macOS** (.app) se genera sin errores
- [ ] **AC3**: Build de **Linux** (.AppImage o .x86_64) se genera
  sin errores
- [ ] **AC4**: Cada build arranca sin crashear
- [ ] **AC5**: Juego completo end-to-end se puede jugar en cada
  plataforma
- [ ] **AC6**: Tamaño de build razonable (< 500MB)

### QA y bugs

- [ ] **AC7**: Sin bugs críticos (crashes, datos perdidos, NaN)
- [ ] **AC8**: Sin bugs mayores (mecánicas que no funcionan,
  sync roto, UI bloqueada)
- [ ] **AC9**: Bugs menores documentados en `KNOWN_BUGS.md`
- [ ] **AC10**: Sesión de playtesting de 1+ hora sin issues
  críticos

### Balance

- [ ] **AC11**: Las 12 cartas se sienten "útiles" (ninguna
  absolutamente inútil)
- [ ] **AC12**: Existe al menos 1 composición de mazo "tier S" y
  1 "tier F" (variabilidad)
- [ ] **AC13**: Partida típica dura 3-5 minutos (no 10s ni 30min)

### Polish

- [ ] **AC14**: Todos los textos sin typos (lore, UI, errores)
- [ ] **AC15**: Sin assets placeholder visibles en producción
- [ ] **AC16**: Créditos completos en Settings → Créditos
- [ ] **AC17**: Tutorial simple "cómo jugar" disponible (al menos
  texto)
- [ ] **AC18**: Primera partida de un nuevo jugador: ¿llega a la
  batalla en menos de 1 minuto?

### Distribución

- [ ] **AC19**: Nombre del ejecutable, icono y splash screen
  configurados
- [ ] **AC20**: Versión numerada (1.0.0 inicial)
- [ ] **AC21**: README incluye instrucciones de instalación
- [ ] **AC22**: Si distribución por itch.io o similar: assets
  preparados (banner, descripción, screenshots)

---

## 📦 Scope (In)

- Builds multiplataforma finales
- QA exhaustivo (bugs críticos resueltos)
- Polish visual y textual
- Balance final
- Documentación de release (changelog)
- Assets de marketing (banner, screenshots)

## 🚫 Out of Scope

- ❌ Publicación automatizada (CI/CD)
- ❌ Steamworks / Achievements / Cloud Saves
- ❌ Internacionalización (más allá del español)
- ❌ Sistema de reportes de bugs
- ❌ Auto-updater
- ❌ Mac App Store / Steam Store (si distribución oficial)
- ❌ Marketing / promoción

---

## 📝 Tasks

### Builds

1. [ ] Configurar Build Settings para 3 plataformas (Win, Mac,
   Linux)
2. [ ] Build Windows Standalone (.exe) → verificar ejecución
3. [ ] Build macOS (.app) → verificar ejecución
4. [ ] Build Linux (.x86_64) → verificar ejecución
5. [ ] Verificar que tamaños son razonables
6. [ ] Build Development vs Release (asegurar Release para
   distribución)

### QA

7. [ ] Playtesting 1+ hora por sesión, 3 sesiones
8. [ ] Smoke test: Pantalla de carga → Inicio → Batalla →
   Volver al menú
9. [ ] Test de stress: 100 invocaciones consecutivas sin crash
10. [ ] Test de red: 3 partidas online consecutivas sin
    desconexiones
11. [ ] Bugs encontrados → fix → re-test
12. [ ] Documentar bugs menores en `KNOWN_BUGS.md`

### Balance

13. [ ] Jugar 10 partidas propias con mazos variados
14. [ ] Identificar cartas muy débiles o muy fuertes
15. [ ] Ajustar stats (HP, daño, costo, cadencia) según necesidad
16. [ ] Validar duración de partida (3-5 min ideal)

### Polish

17. [ ] Spell-check de todos los textos en español
18. [ ] Reemplazar últimos assets placeholder
19. [ ] Añadir créditos finales (desarrollador, assets CC0, IA, etc.)
20. [ ] Crear tutorial en texto breve (3-5 pasos)
21. [ ] Splash screen (logo + título) al iniciar el juego
22. [ ] Icono personalizado para ejecutable (.exe)

### Distribución

23. [ ] Crear carpeta `release/` con builds
24. [ ] Crear ZIP de cada build
25. [ ] Actualizar `README.md` con instrucciones
26. [ ] Crear `CHANGELOG.md` con qué hay en 1.0.0
27. [ ] Tomar 3-5 screenshots de pantallas clave
28. [ ] Crear banner (si publicación en itch.io)

---

## 🧪 Tests / Validation

### Test final de aceptación

```csharp
public class GameAcceptanceTests
{
    [Fact]
    public void Game_StartsWithoutErrors()
    {
        // Test that loading game does not throw
    }

    [Fact]
    public void Game_AllCardsInvocable()
    {
        // Verify all 12 cards have CardSO references and are invocable
    }

    [Fact]
    public void Game_NetworkingStableFor3Matches()
    {
        // Integration test
    }
}
```

### Validación manual (QA)

#### Sesión 1: caminata feliz

- [ ] Abre el juego
- [ ] Pantalla de carga → pantalla principal
- [ ] Click "¡BATALLA!" → Battle Lobby
- [ ] Crear partida (Host)
- [ ] Llega a escena de batalla
- [ ] Invoca varias cartas
- [ ] Completa batalla (victoria o derrota)
- [ ] Modal de resultado aparece
- [ ] "Salir al inicio" funciona
- [ ] No hay crashes ni bugs visuales

#### Sesión 2: stress

- [ ] Invocar 50+ unidades en una partida
- [ ] Sin lag notable (mantener 30+ fps)
- [ ] Sin memory leaks (verificar uso de RAM)
- [ ] Sin crashes

#### Sesión 3: multiplayer (2 instancias)

- [ ] Host + Join por IP local
- [ ] Partida completa sin desconexión
- [ ] Ambos lados ven misma victoria/derrota
- [ ] Reconexión limpia al lobby al cerrar

#### Sesión 4: edge cases

- [ ] Cerrar juego durante batalla → reabrir → no corrupción
- [ ] Cerrar juego durante matchmaking → reabrir → sin estado
  fantasma
- [ ] Filesystem corrupto → reabrir → mazo por defecto + mensaje
- [ ] Pérdida de conexión mid-game → manejo correcto

---

## 📋 Validation Checklist

- [ ] AC1-AC22 ✅
- [ ] 4 sesiones de QA completadas
- [ ] 3 builds funcionales (Win/Mac/Linux)
- [ ] Sin bugs críticos
- [ ] Tutorial funcional
- [ ] Documentación de release completa
- [ ] CHANGELOG.md presente
- [ ] Capturas de pantalla tomadas

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Build falla por errores específicos de plataforma | Alto | Smoke test en cada plataforma; investigar logs |
| Bug crítico descubierto tarde | Alto | QA temprano (no esperar a Phase 9); playtesting continuo desde Phase 1 |
| Balance requiere iteración larga | Medio | Acceptance: priorizar cartas rotas (inútiles), aceptar tier list temporal |
| Tamaño de build excesivo | Medio | Comprimir texturas; eliminar assets no usados |
| PlayerPrefs corrupto | Bajo | Try-catch + reset a default |
| IA assets con licencia dudosa | Alto | Documentar origen; sustituir si riesgo comercial |
| Tutorial texto confunde | Bajo | Beta test con 1-2 personas externas |
| Compatibilidad Mac (especial M1/M2) | Medio | Build x86_64 + Universal Binary |
| Música suena distorsionada en build | Bajo | Ajustar compresión AudioClip en import settings |

---

## 💾 Commits esperados

```bash
chore: configure Build Settings for Win/Mac/Linux
chore: build Windows, macOS, Linux release artifacts
fix: resolve QA-discovered bugs (with issue number)
chore: balance pass on card stats (post-playtesting)
docs: polish Spanish text in all UI strings
docs: add final credits and tutorial text
feat(ui): add splash screen and custom icon
docs: write CHANGELOG.md for 1.0.0
docs: write KNOWN_BUGS.md if applicable
release: prepare release folder with builds and assets
docs(phase-09): mark phase as completed and project shipped
```

---

## 📤 Deliverable

> "El juego está pulido, balanceado y distribuible. Genera 3 builds
> (Windows, macOS, Linux). Todos los sistemas funcionan, las 12
> cartas son jugables online entre 2 personas, hay música y
> efectos, hay menú completo, hay persistencia de mazos. Bugs
> críticos resueltos. Listo para mostrar a amigos o publicar en
> itch.io."

---

## 🎉 Hitos del proyecto (recap)

- 🎯 **M1**: ✅ Proyecto compila, arquitectura limpia (post-Fase 0)
- 🎯 **M2**: ✅ 12 cartas funcionan en local (post-Fase 3)
- 🎯 **M3**: ✅ Mazos persistentes, primera versión local completa
  (post-Fase 4)
- 🎯 **M4**: ✅ Primera partida online (post-Fase 5)
- 🎯 **M5**: ✅ Build distribuible — **PROYECTO COMPLETADO**
  (post-Fase 9)

---

## 📊 Métricas finales esperadas

- Tiempo total invertido: ~17-19 semanas part-time
- Líneas de código: 5000-10000 líneas estimadas
- Cartas implementadas: 12 (todas del folklore CR)
- Pantallas: 9-11 (Loading, MainShell, Home, Collection, DeckBuilder,
  DeckEdit, BattleLobby, Battle, MatchResult, Shop, Settings)
- Tests unitarios: 30-50+
- Builds distribuibles: 3 (Win, Mac, Linux)

---

## 🚀 Siguiente (más allá de Fase 9)

Si el proyecto crece después:
- Sistema de progresión/recompensas
- Más cartas (extender folklore a mexicano, panameño, etc.)
- Modo competitivo (clasificatoria)
- Tienda con cosméticos
- Internacionalización
- Modo cooperativo (2v2)
- Mobile (Android/iOS)

---

**Última actualización**: [pendiente al cerrar la fase final]
**Owner**: Pocho
**Estado del proyecto**: SHIPPED 🎉
