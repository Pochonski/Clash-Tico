# 04 — Reglas de Código y Convenciones

## C# general

- **Versión**: C# 9.0 (compatible con Unity 6)
- **Nullable**: habilitado (`<Nullable>enable</Nullable>` en csproj)
- **Estilo**: Microsoft C# Coding Conventions + adaptaciones
- **Indentación**: 4 espacios (no tabs)
- **Encoding**: UTF-8

## Naming

| Elemento | Convención | Ejemplo |
|----------|------------|---------|
| Clases | PascalCase | `CardSO`, `UnitCardSO` |
| Interfaces | IPascalCase | `IDeckRepository` |
| Métodos públicos | PascalCase | `DeployCard`, `TrySpawnUnit` |
| Métodos privados | PascalCase o _camelCase | `Initialize` o `_initialize` |
| Variables públicas | camelCase | `cardDatabase` |
| Variables privadas | _camelCase | `_elixirAmount` |
| Constantes | UPPER_SNAKE_CASE | `MAX_ELIXIR = 10` |
| Enums | PascalCase valores | `CardType.Unit` |
| Namespaces | PascalCase | `ClashTico.Domain.Entities` |

## Archivos

- **Un archivo = una clase pública principal**
- Nombre del archivo = nombre de la clase (`Card.cs` contiene `Card`)
- **No usar `partial class`** salvo para Generated/Editor purposes

## Organización de carpetas (Code)

```
ClashTico.Domain
├── Entities/
│   ├── Card.cs
│   ├── Unit.cs
│   └── Tower.cs
├── ValueObjects/
│   ├── ElixirAmount.cs
│   └── TilePosition.cs
├── DomainServices/
└── DomainEvents/
```

## Reglas críticas (NO NEGOCIABLES)

### 1. Domain nunca referencia Unity
```csharp
// ❌ MAL (en Domain)
using UnityEngine;
public class Card { public Vector3 position; }

// ✅ BIEN (en Domain)
public class Card { public TilePosition position; }

// ✅ Vector3 solo en Infrastructure
```

### 2. Use Cases reciben dependencias por constructor
```csharp
// ✅ BIEN
public class DeployCardUseCase
{
    private readonly ICardRepository _repo;
    public DeployCardUseCase(ICardRepository repo) { _repo = repo; }
}

// ❌ MAL
public class DeployCardUseCase
{
    public static ICardRepository _repo; // ServiceLocator
}
```

### 3. DomainEvents para comunicación desacoplada
```csharp
public class UnitDiedEvent : IDomainEvent
{
    public Guid UnitId { get; init; }
    public int KillerPlayerId { get; init; }
}
```

### 4. Testear al usar domain o application
- Domain.Tests obligatorio para cualquier lógica
- Application.Tests obligatorio para Use Cases
- NO testear Presentation o Infrastructure

### 5. Prohibido
- ❌ `static class` para lógica de juego (excepto servicios puros)
- ❌ `Singleton` en Domain/Application
- ❌ `MonoBehaviour` con lógica (solo sirven de adapters)
- ❌ Eventos estáticos globales (`public static event`)
- ❌ God classes con cientos de líneas

## Estilo de código

- Una línea por sentencia (excepto casos obvios)
- Llaves en línea nueva (estilo Allman) — NO usar K&R
  ```csharp
  // ✅ BIEN
  if (condition)
  {
      DoSomething();
  }

  // ❌ MAL
  if (condition) {
      DoSomething();
  }
  ```
- Namespaces entre `{ }`:
  ```csharp
  namespace ClashTico.Domain.Entities
  {
      public class Card { }
  }
  ```
- **NO usar comentarios** a menos que sean críticos
  - Si necesitas comentar, es mejor extraer a un método con nombre descriptivo
  - Solo comentar: por qué algo se hace (no qué)

## 🃏 CardSO (ScriptableObject)

```csharp
[CreateAssetMenu(fileName = "Card", menuName = "ClashTico/Card")]
public abstract class CardSO : ScriptableObject
{
    [SerializeField] private string _id;          // "la_cegua"
    [SerializeField] private string _displayName;
    [SerializeField] private int _elixirCost;
    [SerializeField] private string _loreText;
    [SerializeField] private Sprite _artwork;

    public string Id => _id;
    public string DisplayName => _displayName;
    public int ElixirCost => _elixirCost;
    public string LoreText => _loreText;
    public Sprite Artwork => _artwork;
}

[CreateAssetMenu(fileName = "UnitCard", menuName = "ClashTico/Unit")]
public class UnitCardSO : CardSO
{
    [SerializeField] private int _maxHp;
    [SerializeField] private int _damage;
    // ... etc
}
```

## Git commits

- Mensajes en **inglés** (convención universal)
- Formato: `tipo(scope): descripción corta`
- Tipos: `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `style`
- Ejemplo:
  ```
  feat(cards): add La Cegua card with transformation mechanic

  - CardSO subclass UnitCardSO with stats
  - 2 sprites, 2 prefabs (humanoid, monster)
  - Behavior config script attached
  - Test for transformation trigger
  ```

## Estructura de pruebas

```csharp
// Tests/Domain.Tests/Entities/CardTests.cs
public class CardTests
{
    [Fact]
    public void Card_WithValidStats_IsCreated()
    {
        var card = new UnitCard(
            id: "cegua",
            hp: 100,
            damage: 20
        );

        Assert.Equal("cegua", card.Id);
        Assert.Equal(100, card.Hp);
    }
}
```

## 🛑 Code review checklist

Antes de pedir merge:
- [ ] Compila sin warnings
- [ ] Tests pasan
- [ ] No hay archivos generados sin `.meta`
- [ ] Sigue arquitectura (Domain no usa Unity)
- [ ] Nombres claros
- [ ] Sin código comentado innecesario
- [ ] Formato pasa lint
