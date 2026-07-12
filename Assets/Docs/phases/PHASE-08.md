# PHASE 08 — Audio (Música Ambiental, SFX, Sliders)

⏱️ **Tiempo estimado**: 1 semana
🎯 **Estado**: Pendiente
📌 **Depende de**: Phase 07
➡️ **Habilita**: Phase 09

---

## 🎯 Goal

El juego tiene **audio completo**: música ambiental folclórica
(marimba, brisa nocturna), efectos de sonido (invocación, combate,
muerte, ambiente) y **sliders de volumen** funcionales. Las
preferencias se persisten en PlayerPrefs. El audio se siente
coherente con la atmósfera oscura/nocturna del juego.

---

## ✅ Acceptance Criteria

### Música

- [ ] **AC1**: Música ambiental folclórica tica (marimba, brisa
  nocturna) como tema principal
- [ ] **AC2**: Track es loopable (al menos 2 min sin corte abrupto)
- [ ] **AC3**: Track sin copyright para uso comercial (CC0 o
  adquirido)
- [ ] **AC4**: Música se reproduce al entrar a `MainShell` y
  continúa durante pantallas de menú
- [ ] **AC5**: Música cambia a tema "batalla" durante
  `BattleScreen` (más intensa)
- [ ] **AC6**: Al volver al menú, vuelve a tema principal

### SFX de invocación

- [ ] **AC7**: SFX al invocar cualquier carta (cristal mágico +
  folklore mezclado)
- [ ] **AC8**: SFX breve (~0.5s) que no se sobrepone con la música
- [ ] **AC9**: Variaciones por carta (sutiles) o SFX universal

### SFX de combate

- [ ] **AC10**: SFX al atacar (golpe seco)
- [ ] **AC11**: Variaciones según tipo de daño (físico, mágico)
- [ ] **AC12**: SFX al recibir daño (impacto)
- [ ] **AC13**: SFX al morir (desvanecimiento, grito, etc.)

### SFX ambientales

- [ ] **AC14**: Ambiente con grillos, viento, hojas
- [ ] **AC15**: Río lejano (conectado a Tilemap de agua)
- [ ] **AC16**: Ambiente se reproduce en bucle

### Sliders y persistencia

- [ ] **AC17**: Sliders de volumen Música y SFX funcionales en
  SettingsScreen
- [ ] **AC18**: Cambiar slider aplica el cambio en tiempo real
- [ ] **AC19**: Slider 0 = silencio total
- [ ] **AC20**: Slider 1 = volumen máximo
- [ ] **AC21**: Volumen guardado en PlayerPrefs
- [ ] **AC22**: Volumen cargado al iniciar el juego (persiste
  entre sesiones)

### Mixer

- [ ] **AC23**: AudioMixer configurado con canales separados
  (Music, SFX, Ambient)
- [ ] **AC24**: AudioSource configurados por canal
- [ ] **AC25**: Sin bugs de audio (clipping, popping)

---

## 📦 Scope (In)

- 1-2 tracks de música (loopable, no copyright)
- ~10-15 SFX (invocación, ataque, muerte, ambiente)
- AudioMixer con 3 canales (Music, SFX, Ambient)
- AudioSources configurados en prefabs
- Sistema de settings de audio
- Sliders en SettingsScreen con persistencia

## 🚫 Out of Scope

- ❌ Música adaptativa por estado (salud baja, victoria cercana) —
  música por pantalla es suficiente
- ❌ Voz narrativa / locuciones
- ❌ Música personalizada por jugador
- ❌ Música para tienda (placeholder)
- ❌ SFX 3D positional avanzados
- ❌ SFX con doppler o reverb
- ❌ Integración con Wwise/FMOD (usamos AudioMixer nativo)

---

## 📝 Tasks

### Música

1. [ ] Buscar/crear track de música folclórica tica (CC0 o licencia
   libre)
2. [ ] Track principal: loopable, 2+ min, marimba + brisa
3. [ ] Track de batalla: loopable, 2+ min, más intensa pero
   coherente
4. [ ] Convertir a formato compatible Unity (OGG/WAV)
5. [ ] Importar a `Assets/Audio/Music/`

### SFX

6. [ ] Buscar/crear SFX de invocación (universal + 2-3 variaciones)
7. [ ] Buscar/crear SFX de ataque (3 variaciones, físico/mágico)
8. [ ] Buscar/crear SFX de muerte (3 variaciones: grito, susurro,
   cristal roto)
9. [ ] Buscar/crear SFX ambientales (grillos, viento, río)
10. [ ] Importar a `Assets/Audio/SFX/`
11. [ ] Configurar `AudioClip` settings (compression, quality)

### Mixer

12. [ ] Crear AudioMixer en `Assets/Audio/`
13. [ ] Definir 3 grupos: Music, SFX, Ambient
14. [ ] Crear Snapshots si se quiere (mute, lowpass para "danger")
15. [ ] Asignar AudioSources a grupos correctos

### Integración en prefabs

16. [ ] Añadir AudioSource al prefab de cada unidad (para SFX al
    morir/atacar)
17. [ ] Añadir AudioSource al prefab de cada estructura (para SFX al
    spawner/invocar)
18. [ ] Añadir AudioSource al prefab del GameManager para música
19. [ ] Conectar reproducción de SFX a eventos (atacar, morir,
    spawner)

### Sistema de settings

20. [ ] Crear `AudioSettingsService` (volumen persistido en
    PlayerPrefs)
21. [ ] Sliders en SettingsScreen (UI functional)
22. [ ] Vincular sliders a `AudioMixer.SetFloat()`
23. [ ] Persistir y cargar en `OnEnable`/`OnDisable`

### Música adaptativa

24. [ ] Reproducir música principal al entrar a MainShell
25. [ ] Cambiar a track de batalla al iniciar BattleScreen
26. [ ] Volver a principal al salir de batalla

---

## 🧪 Tests / Validation

### Tests unitarios (opcional pero útil)

```csharp
public class AudioSettingsServiceTests
{
    [Fact]
    public void Volume_SaveAndLoad_Persists()
    {
        PlayerPrefs.DeleteAll();
        var service = new PlayerPrefsAudioSettingsService();

        service.SetMusicVolume(0.6f);
        service.SetSFXVolume(0.4f);

        Assert.Equal(0.6f, service.GetMusicVolume());
        Assert.Equal(0.4f, service.GetSFXVolume());

        // simulate restart
        var newService = new PlayerPrefsAudioSettingsService();
        Assert.Equal(0.6f, newService.GetMusicVolume());
        Assert.Equal(0.4f, newService.GetSFXVolume());
    }
}
```

### Validación manual

- [ ] Abrir juego → música de menú suena
- [ ] Pantalla de carga → música continúa (no se corta)
- [ ] Iniciar batalla → música cambia a tema intenso
- [ ] Volver al menú → tema de menú vuelve
- [ ] Invocar carta → SFX de invocación suena
- [ ] Unidad ataca → SFX de golpe suena
- [ ] Unidad muere → SFX de muerte suena
- [ ] Slider Música a 0 → silencio musical
- [ ] Slider Música a 1 → volumen alto
- [ ] Slider SFX a 0 → SFX en silencio (pero música sigue)
- [ ] Cerrar y reabrir juego → sliders mantienen posición
- [ ] Ambiente (grillos) sigue sonando suavemente
- [ ] Sin popping al cambiar música

---

## 📋 Validation Checklist

- [ ] AC1-AC25 ✅
- [ ] Música sin glitches audibles
- [ ] SFX no se sobreponen de forma molesta
- [ ] Settings persisten correctamente
- [ ] Sin clipping ni distorsión
- [ ] Volumen razonable (no demasiado alto ni bajo)
- [ ] Música coherente con atmósfera (noche, folklore)

---

## ⚠️ Riesgos

| Riesgo | Impacto | Mitigación |
|--------|---------|------------|
| Licencias musicales: usar música con copyright | Bloqueante | Buscar explícitamente CC0, o pagar licencia, o crear propia |
| Calidad música baja | Medio | Iterar; pedir feedback externo |
| SFX se sobreponen (mix feo) | Medio | AudioMixer con canales separados; volumen balanceado |
| Música no encaja con atmósfera | Alto | Si no encaja, descarta y rehaz |
| Generación manual de SFX imposible (sin experiencia) | Bajo | Usar freesound.org + filtros personalizados |
| Popping al cambiar música | Bajo | Crossfade entre tracks (fade out + fade in) |
| Volumen guardado pero no aplicado | Medio | Verificar que `OnEnable` aplica volumen al cargar |
| Música se escucha muy fuerte | Bajo | Mezclada en -10dB por defecto |

---

## 💾 Commits esperados

```bash
chore: add CC0 music tracks (menu + battle)
chore: add SFX library (invocation, attack, death, ambient)
feat(audio): create AudioMixer with Music, SFX, Ambient channels
feat(audio): integrate AudioSources in unit prefabs
feat(audio): integrate AudioSources in structure prefabs
feat(audio): add music manager for adaptive music between screens
feat(settings): add AudioSettingsService with PlayerPrefs
feat(settings): wire up volume sliders in SettingsScreen
test(audio): add AudioSettingsService persistence tests
docs(phase-08): mark phase as completed
```

---

## 📤 Deliverable

> "El juego tiene ambiente sonoro completo. Música folclórica tica
> de fondo, SFX en invocaciones y combates, ambiente natural con
> grillos y viento. Sliders funcionales, persistencia de
> preferencias. El juego se siente inmersivo: oyes el folklore."

---

## 🔗 Next Phase

➡️ **PHASE 09**: Polish + Build distribuible + tests finales

---
