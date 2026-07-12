# 📱 MOBILE_STRATEGY — Estrategia de migración a Mobile

> **Decisión** (Julio 2026): **No migrar ahora**. Terminar Phase 2
> primero (Mano + Spawn) que ya resuelve el 80% del trabajo mobile-friendly.
> Después de Phase 2, dedicamos 3-5 días a migración mobile para tener
> un APK jugable.
>
> **Razón principal**: Clash Royale es mobile-first, así que el juego
> hereda esa DNA. La adaptación es mucho más fácil que migrar un
> juego desktop-first.

---

## 📊 Estado actual: ¿qué tan mobile-ready está el proyecto?

| Aspecto | Estado | Notas |
|---|---|---|
| **Unity 6 + URP** | ✅ Mobile-ready | URP corre nativamente en Android/iOS |
| **New Input System** | ✅ Soporta touch | Ya está configurado, no usamos legacy Input |
| **2D sprites** | ✅ Mobile-friendly | Livianos, sin overhead 3D |
| **Build Settings** | ❌ Solo Standalone | Hay que agregar Android + iOS |
| **UI/HUD (OnGUI)** | ❌ **No funciona en mobile** | **Bloqueo principal** |
| **Touch input** | ❌ Falta implementar | Previsto en Phase 2 |
| **Aspect ratios** | ❌ Solo 16:9 desktop | Hay que soportar portrait/landscape |
| **Safe area handling** | ❌ No implementado | Notches en phones modernos |
| **Texture compression mobile** | ❌ Default settings | ASTC/ETC2 no configurado |
| **Performance profiling** | ❌ No hecho en mobile | Necesario antes de release |
| **App icon + splash** | ❌ No existe | Necesario para stores |
| **Privacy / ToS / store listing** | ❌ No existe | Necesario para release |

**Veredicto**: ~30% mobile-ready. El resto es trabajo de migración,
pero la mayor parte se solapa con el trabajo de Phase 2 (UI real +
touch input).

---

## 💰 Estimación de esfuerzo

### Build mobile jugable (MVP funcional)

| Tarea | Tiempo | Dificultad |
|---|---|---|
| Setup build target (Android + iOS) | 0.5 día | Fácil |
| Reemplazar `OnGUI` por UGUI Canvas | 1-2 días | Media |
| Touch input para spawn de cartas | 0.5-1 día | Media |
| Camera ortho + aspect ratio adaptation | 0.5 día | Fácil |
| Texture compression (ASTC/ETC2) | 0.5 día | Fácil |
| Performance profiling + optimización | 1-2 días | Media-Alta |
| Test en device real + debugging | 1 día | Media |
| **TOTAL MVP mobile** | **5-8 días** | **Media** |

### Release en stores (Google Play / App Store)

| Tarea | Tiempo |
|---|---|
| Privacy policy + Terms of Service | 1 día |
| App icon + splash screen + store assets | 1 día |
| Sign in con Apple/Google (opcional) | 1-2 días |
| Push notifications (opcional) | 1-2 días |
| IAP / in-app purchases (opcional) | 2-3 días |
| Compliance + age rating | 0.5 día |
| **TOTAL para release** | **+6-10 días extra** |

**Total estimado end-to-end**: 5-8 días (jugable) + 6-10 días
(release) = **~2-3 semanas**.

---

## 🎯 La coincidencia excelente: Phase 2 ya hace el 80% del trabajo mobile

El roadmap actual ya requiere reemplazar `OnGUI` por UI real:

**Phase 2 — Mano + Spawn ya incluye:**
- ✏️ Reemplazar `OnGUI` por `HandView`, `CardView`, `ElixirBarView`
  (UGUI Canvas real)
- ✏️ Touch input para click en cartas y arena (funciona en desktop
  Y mobile)
- ✏️ HUD con barras y elementos grandes (mobile-friendly por diseño)

**Es decir**: hacer Phase 2 pensando en mobile-friendly desde el
inicio = matar dos pájaros de un tiro. La migración post-Phase 2
queda en solo:

| Queda después de Phase 2 | Tiempo |
|---|---|
| Build target setup (Android + iOS) | 0.5 día |
| Camera ortho + aspect ratio | 0.5 día |
| Texture compression (ASTC/ETC2) | 0.5 día |
| Safe area handling | 0.5 día |
| Performance profiling | 1-2 días |
| **TOTAL post-Phase 2** | **~3-5 días** |

---

## 🛠️ Stack técnico mobile recomendado

```
Unity 6 + URP
├─ Target platforms:
│   ├─ Android (prioridad — Android 7.0+ API 24)
│   └─ iOS (secundario — requiere Mac para build)
├─ Min SDK: Android 7.0 (API 24) — cubre 99% de devices
├─ UI: UGUI Canvas (más maduro, mejor soporte mobile que UI Toolkit
│       para nuestro caso de uso de cartas + HUD)
├─ Input: New Input System (ya lo tenés)
│   ├─ Touch para click (Touchscreen.current.tap)
│   └─ Mouse fallback para desktop testing
├─ Texturas: ASTC 6x6 (Android) + ASTC LDR (iOS)
├─ Resolución target: 1080x1920 portrait (mobile portrait como
│   Clash Royale)
├─ Aspect ratio support: 16:9, 18:9, 19.5:9, 20:9 (gestión de
│   safe area para notches)
└─ Performance target: 60 FPS en gama media (Snapdragon 720G / A12)

Arquitectura input:
├─ IDragHandler para drag de cartas
├─ IPointerClickHandler para click
├─ ITapGesture para tap-to-place (mobile-specific)
└─ Keyboard / Mouse como fallback para testing en editor
```

---

## ⚠️ Riesgos únicos de mobile

| Riesgo | Mitigación |
|---|---|
| `OnGUI` no compila en mobile | Reemplazar en Phase 2 antes de migrar |
| Touch input impreciso (dedos grandes) | UI con botones grandes (>44pt), drag preview visual |
| Safe areas (notches, cámaras con punch-hole) | Unity 6 tiene `Screen.safeArea` API |
| Throttling por calor en devices gama baja | Limitar fps a 30-60 dinámicamente con `Application.targetFrameRate` |
| Batería drena rápido | Pause game loop cuando la app está en background (`OnApplicationPause`) |
| Builds iOS requieren Mac con Xcode | Para empezar, solo Android — cubre 75% del mercado mobile gaming |
| Permisos (storage, notifications) | Solicitar solo cuando sea necesario, no al abrir la app |
| Texturas grandes consumen RAM mobile | Usar ASTC compression + max size 2048 |
| GC spikes (collections en frames críticos) | Pre-pooling de objetos (cards, towers) en Phase 2+ |

---

## 🤔 ¿Cuándo migrar?

| Opción | Pros | Contras |
|---|---|---|
| **A) Ahora** | Empezás con UI mobile-first | Hacer UI 2 veces si cambia |
| **B) Después de Phase 2** ✅ **Recomendado** | Phase 2 ya hace UI mobile-friendly | Esperás para ver el juego |
| **C) Después de Phase 3** | Juego más completo antes de mobile | Acumulás más trabajo de UI a migrar |

**Recomendación: Opción B**
1. Phase 2 (Mano + Spawn) → UI real + touch input
2. Post-Phase 2 → 3-5 días de mobile adaptation
3. Tendés APK jugable listo para testing en device

---

## 🎮 CR-style ya es mobile-friendly

Lo bueno: **Clash Royale es mobile-first**. Tu juego hereda esa DNA:

- ✅ Portrait orientation (vertical como CR)
- ✅ Touch para colocar cartas (no requiere mouse)
- ✅ UI con elementos grandes y claros (mobile-friendly por diseño)
- ✅ Loop de partidas cortas (3 min promedio = ideal para mobile)
- ✅ Elixir como recurso central (no requiere teclado numérico)
- ✅ 1v1 con tiempo de espera (matches rápidos)
- ✅ Cartas visualmente distintas (no requiere texto pequeño)

El juego está **diseñado** para mobile aunque lo estés haciendo en
desktop. La adaptación es **mucho más fácil** que migrar un juego
desktop-first (como un shooter en primera persona).

---

## 📋 Checklist post-Phase 2: "Mobile Migration Sprint"

Cuando llegue el momento de migrar (después de Phase 2), seguir
este checklist:

### Pre-build

- [ ] Definir target platforms (Android primario, iOS si hay Mac)
- [ ] Setup Android SDK + JDK en Unity Hub
- [ ] Crear keystore para Android (signing)
- [ ] Setup Apple Developer account (si iOS)

### Build Settings

- [ ] Agregar Android target en Build Settings
- [ ] Min SDK Level: 24 (Android 7.0)
- [ ] Target SDK Level: 34 (Android 14)
- [ ] Scripting Backend: IL2CPP (más rápido que Mono)
- [ ] Target Architecture: ARM64 (excluir ARMv7 para reducir tamaño)
- [ ] Graphics API: Vulkan (Android) + Metal (iOS)
- [ ] Texture compression: ASTC

### UI / Camera

- [ ] Reemplazar `OnGUI` (ya hecho en Phase 2)
- [ ] Camera ortho size adapta a aspect ratio
- [ ] Safe area handling con `Screen.safeArea`
- [ ] UI escala con DPI del device (`Canvas.ScaleMode = ScaleWithScreenSize`)
- [ ] Resolution: 1080x1920 portrait target

### Input

- [ ] Touch input para cartas (ya hecho en Phase 2)
- [ ] Mouse/keyboard fallback para desktop testing
- [ ] Gesture support (swipe, pinch) — opcional para v1

### Performance

- [ ] Texture compression: ASTC 6x6 (Android), ASTC LDR (iOS)
- [ ] Sprite atlas para batching (combinar sprites en 1 texture)
- [ ] Pooling de objetos para cards, units, towers
- [ ] Profiling en device real (Frame Debugger, Profiler)
- [ ] Target: 60 FPS en gama media, 30 FPS en gama baja
- [ ] Limitar `Application.targetFrameRate` dinámico según thermal state

### Polish

- [ ] App icon (1024x1024 + variants)
- [ ] Splash screen (Unity 6 tiene built-in)
- [ ] Safe area en HUD (que HP y elixir no queden bajo el notch)
- [ ] Haptics en acciones importantes (selección de carta, spawn)
- [ ] Pause cuando app va a background

### Compliance (para release en stores)

- [ ] Privacy policy (URL hosted, requerida por Google/Apple)
- [ ] Terms of service
- [ ] Age rating questionnaire (IARC)
- [ ] Store listing: title, description, screenshots, videos
- [ ] App icon + feature graphic (Google) + screenshots (varios devices)
- [ ] Content rating + target audience
- [ ] Data safety form (Google Play)
- [ ] App privacy details (App Store)

### Testing

- [ ] Test en device gama baja (Snapdragon 660 / A11)
- [ ] Test en device gama media (Snapdragon 720G / A12)
- [ ] Test en device gama alta (Snapdragon 888+ / A15+)
- [ ] Test en distintos aspect ratios (16:9, 18:9, 19.5:9, 20:9)
- [ ] Test de batería (1 hora de gameplay = % batería consumido)
- [ ] Test de throttling (jugar 30 min seguidos, ver FPS)

---

## 🔗 Documentos relacionados

- [`PHASE-02.md`](./phases/PHASE-02.md) — Mano + Spawn (resuelve 80% del trabajo mobile)
- [`PHASE-01.md`](./phases/PHASE-01.md) — Combat MVP (completada)
- [`PHASE-TOWERS.md`](./phases/PHASE-TOWERS.md) — Torres + King Level (completada)
- [`03-ARCHITECTURE.md`](./03-ARCHITECTURE.md) — Clean Architecture (reglas de capas)
- [`06-WORKFLOW.md`](./06-WORKFLOW.md) — Git workflow y convenciones

---

## 🔄 Última actualización

2026-07-12 — Estrategia mobile documentada. Decisión: no migrar
ahora, terminar Phase 2 primero (que ya hace UI mobile-friendly).
Post-Phase 2: sprint de 3-5 días para mobile adaptation.