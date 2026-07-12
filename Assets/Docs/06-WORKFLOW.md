# 06 — Workflow de Trabajo

## Git básico

### Ramas

- `main`: versión estable, commiteable
- `feature/*`: features nuevas (ej. `feature/cartas-cegua`)
- `bugfix/*`: corrección de bugs (ej. `bugfix/elixir-regen`)
- `refactor/*`: refactor (ej. `refactor/structurecard-decompose`)
- `docs/*`: cambios solo en documentación

### Convención de commits

Formato: `<tipo>(<scope>): <descripción>`

Tipos permitidos:
- `feat`: nueva feature
- `fix`: corrección de bug
- `chore`: tareas mecánicas (paquetes, setup)
- `docs`: solo documentación
- `refactor`: cambio sin comportamiento
- `test`: solo tests
- `style`: formato sin lógica

Ejemplos:
```
feat(cards): add La Cegua transformation mechanic
fix(elixir): elixir regenerates 1 every 2.5s not 3s
chore: add Cinemachine package
docs: update cards catalog with v2 La Mona
refactor(domain): extract CardFactory from CardSO
test(use-cases): add DeployCardUseCase tests
```

### Estructura de un commit
- Una cosa por commit (atomic)
- Mensaje en inglés
- Descripción corta (< 60 chars en la primera línea)
- Cuerpo opcional con detalles

## Workflow por fase

1. Crear rama: `git checkout -b feature/<nombre>`
2. Hacer cambios, **commitear frecuente**
3. Al terminar funcionalidad: merge a main o PR si hay otro dev
4. Si pasa tests y se valida: mergea

## Antes de commitear

Checklist:
- [ ] Compila sin warnings
- [ ] Tests pasan (si hay)
- [ ] `.meta` files incluyen en el commit
- [ ] NO commiteo archivos temporales (`*.tmp`, `.vs/`)
- [ ] Mensaje sigue convención

## Despliegue (por ahora, no es prioridad)

- **No hay aún** sistema de CI/CD
- Builds manuales desde Unity Editor
- En Fase 9 se decide distribución (Steam, itch.io, etc.)

## 🗂️ Cómo navegar archivos

- **Domain**: lógica del juego, todo C# puro
- **Application**: Use Cases, orquestación
- **Infrastructure**: implementaciones de interfaces, Unity-coupled
- **Presentation**: UI, escenas, composition root
- **Editor**: herramientas de desarrollo
- **Docs**: este directorio

## 📁 Estructura de proyecto

```
/Clash Tico (root)
├── .gitignore
├── .git/
├── Assets/
├── Library/    ← Unity (NO commitear, está en .gitignore)
├── Logs/       ← Unity (NO commitear)
├── Packages/
│   ├── manifest.json
│   └── packages-lock.json
├── ProjectSettings/
├── Temp/       ← Unity (NO commitear)
└── UserSettings/  ← Unity (NO commitear)
```

## ⚠️ Conflictos comunes

- **`Packages/packages-lock.json`** se actualiza con cada cambio
- **`.meta` files** se generan por Unity, incluye en commits
- **Borrar un asset?** Borrar también su `.meta`
- **Cambiar nombre de archivo?** Renombrar también `.meta`
