# 09 — Integración de Modelos 3D

> Plan para migrar los placeholders 2D (SpriteRenderer) a modelos 3D
> generados con Meshy AI (image-to-3d-texture), manteniendo la
> arquitectura limpia y el grid de 18×24 tiles.

---

## 1. Inventario de assets 3D

| Zip | Contenido | Uso en juego |
|-----|-----------|-------------|
| `arena.zip` | `arenai_battlefield.fbx` + textures | Arena / campo de batalla |
| `towergreenteam.zip` | `tower_green.fbx` + textures | Torres princesa — equipo **verde** |
| `towerredteam.zip` | `tower_red.fbx` + textures | Torres princesa — equipo **rojo** |
| `volcanogreenteam.zip` | `volcano_green.fbx` + textures | Volcán rey — equipo **verde** |
| `volcanoredteam.zip` | `volcano_red.fbx` + textures | Volcán rey — equipo **rojo** |

Cada zip: FBX + 5 texturas (albedo, emission, metallic, normal, roughness).

---

## 2. Estructura de destino en Unity

```
Assets/
├── Models/
│   ├── Arena/
│   │   ├── Materials/
│   │   ├── arenai_battlefield.fbx
│   │   └── (5 texturas)
│   └── Towers/
│       ├── GreenPrincess/   ← towergreenteam.zip
│       ├── RedPrincess/     ← towerredteam.zip
│       ├── GreenVolcano/    ← volcanogreenteam.zip
│       └── RedVolcano/      ← volcanoredteam.zip
├── Prefabs/
│   ├── Towers/
│   │   ├── Volcano_Green.prefab
│   │   ├── Volcano_Red.prefab
│   │   ├── PrincessTower_Green.prefab
│   │   └── PrincessTower_Red.prefab
│   └── Arena/
│       └── Arena_3D.prefab
```

---

## 3. Migración de código

### 3.1 `ArenaController.cs`

**Campos a cambiar:**

| Actual (2D) | Nuevo (3D) | Tipo |
|---|---|---|
| `_arenaSprite` | `_arenaPrefab` | `GameObject` |
| `_volcanoLeftSprite` | `_volcanoGreenPrefab` | `GameObject` |
| `_volcanoRightSprite` | `_volcanoRedPrefab` | `GameObject` |
| `_archerTowerLeftSprite` | `_towerGreenPrefab` | `GameObject` |
| `_archerTowerRightSprite` | `_towerRedPrefab` | `GameObject` |

**Métodos:**

- `LoadSpritesFromResources()` → eliminar (prefabs van en Inspector)
- `CreateFloor()` → instanciar `_arenaPrefab` con posición centrada
- `SpawnAllTowers()` → pasar prefab 3D a `TowerFactory.Create()` en vez de sprite

```csharp
_kingLeftView = TowerFactory.Create(_kingLeft, _volcanoGreenPrefab, "Tower_King_Green");
_kingRightView = TowerFactory.Create(_kingRight, _volcanoRedPrefab, "Tower_King_Red");
_princessLeftTopView = TowerFactory.Create(_princessLeftTop, _towerGreenPrefab, "Tower_Princess_Green_Top");
// ... etc
```

### 3.2 `TowerFactory.cs`

| Actual | Nuevo |
|--------|-------|
| Recibe `Sprite sprite, Color tint` | Recibe `GameObject prefab` |
| Crea GameObject + SpriteRenderer | `Instantiate(prefab)` |
| `sr.color = tint` | El color viene del material del modelo |

**Nueva firma:**

```csharp
public static TowerView Create(Tower model, GameObject prefab, string name = "Tower")
{
    var root = Object.Instantiate(prefab);
    root.name = name;
    var p = model.Position;
    root.transform.position = new Vector3(p.X, p.Y, 0f);
    root.transform.rotation = Quaternion.Euler(0f, 0f, model.OwnerSide == PlayerSide.Right ? 180f : 0f);

    var bar = CreateBar(root.transform, GetTeamColor(model.OwnerSide));
    var view = root.AddComponent<TowerView>();
    view.Bind(model);
    return view;
}
```

### 3.3 `TowerView.cs` — sin cambios mayores

```csharp
transform.position = new Vector3(p.X, p.Y, 0f);
```

### 3.4 `UnitFactory.cs`

- `CreateFloor()` → eliminar (lo reemplaza el arena 3D)
- `Create()` para unidades se mantiene igual (sin modelos 3D de unidades aún)

### 3.5 `HealthBarView.cs` — sin cambios

---

## 4. Cámara

✅ Mantener **Orthographic** por ahora. Los modelos con texturas PBR se ven bien.
Opción a futuro: Perspective + Cinemachine.

---

## 5. Health bars

Opción A (recomendada): SpriteRenderer hijo del modelo 3D, posicionado arriba.

---

## 6. Pipeline de prefabs

1. Arrastrar FBX a escena
2. Ajustar escala (1 unidad ≈ 1 tile)
3. Rotar para top-down
4. Arrastrar a `Assets/Prefabs/` como prefab
5. Asignar en `ArenaController` (Inspector)

---

## 7. Checklist

- [ ] Zips extraídos en `Assets/Models/`
- [ ] Materiales URP generados (sin shaders missing)
- [ ] Prefabs con posición/rotación/escala correcta
- [ ] `ArenaController` con referencias a los 5 prefabs
- [ ] `TowerFactory.Create()` modificado para instanciar prefabs 3D
- [ ] `CreateFloor()` reemplazado por arena 3D
- [ ] Health bars visibles sobre modelos 3D
- [ ] Torres en posiciones de tile correctas
- [ ] Sin errores de compilación
- [ ] `_leftColor`/`_rightColor` preservados solo para health bars

---

## 8. Archivos a modificar

| Archivo | Cambio |
|---------|--------|
| `ArenaController.cs` | Sprites → prefabs, métodos actualizados |
| `TowerFactory.cs` | Firma de `Create()`, instanciar prefabs |
| `TowerView.cs` | Posible ajuste Z |
| `UnitFactory.cs` | Eliminar `CreateFloor()` |

---

## 9. Pasos de implementación

1. Extraer los 5 zips en `Assets/Models/`
2. Crear prefabs desde los FBX (ajustar rotación 90° X, escala)
3. Modificar `ArenaController.cs` (campos + métodos)
4. Modificar `TowerFactory.cs` (firma + lógica)
5. Asignar prefabs en Inspector del ArenaController
6. Probar en Editor (Play Mode)
7. Ajustar escalas y posiciones según resultado visual
