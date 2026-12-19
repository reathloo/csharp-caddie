# Generic-math APIs directly on primitive types

> **Level:** Expert · **Applicability:** Common Constraint · **Risk:** Version Sensitive · **Obscurity:** Uncommon

Since .NET 7, primitive numeric types implement generic-math interfaces through public static methods. A golfer can call many operations directly on the C# keyword type instead of qualifying `Math` or `BitOperations`.

## Population count

### Baseline

```csharp
BitOperations.PopCount((uint)x)
```

### Golfed variant

```csharp
int.PopCount(x)
```


The primitive form also avoids the cast and a dependency on a visible `System.Numerics` import or qualification.

## Power-of-two test

### Baseline

```csharp
BitOperations.IsPow2(x)
```

### Golfed variant

```csharp
int.IsPow2(x)
```

The expressions contain 23 and 13 ASCII bytes. `int.IsPow2` returns `false` for non-positive signed values, so it already includes the signed-domain semantics a manual `x>0&&(x&(x-1))==0` check needs.

## Rotation

### Baseline

```csharp
BitOperations.RotateLeft((uint)x,n)
```

### Golfed variant

```csharp
int.RotateLeft(x,n)
```

The expressions contain 35 and 19 ASCII bytes. The primitive form preserves the signed bit pattern and returns `int`; the `BitOperations` overload shown returns `uint`.

## Other directly callable operations

Useful candidates include:

```csharp
int.Abs(x)
int.Min(a,b)
int.Max(a,b)
int.Clamp(x,a,b)
int.Log2(x)
int.LeadingZeroCount(x)
int.TrailingZeroCount(x)
int.DivRem(a,b)
```

`int.Abs(x)` is one byte shorter than `Math.Abs(x)`. `int.DivRem(a,b)` is longer than the isolated pair `(a/b,a%b)`, but it evaluates long operands once and can become shorter when the dividend or divisor would otherwise be repeated.

## Type-directed variants

The same pattern applies to several primitive types, including `uint`, `long`, `ulong`, `short`, and `byte`. Selecting the receiver type can remove casts but may change signedness, return type, and overflow behavior.

## Constraints

- These methods require the appropriate modern runtime even if the language parser accepts the call shape.
- `Abs` still throws for the minimum signed value.
- `Log2`, rotations, and zero-count operations have precisely defined binary semantics; do not substitute a floating-point logarithm.
- Compare return types when replacing `BitOperations`, especially signed versus unsigned overloads.

## Related techniques

- [Bitwise operations](../foundations/bitwise-operations.md)
- [Arithmetic and numerics](../foundations/arithmetic-and-numerics.md)
- [Numeric-domain abuse](../obscure/numeric-domain-abuse.md)
- [Packed integer lookups](packed-bitset-lookups.md)

## Verification

The listed `int` calls were compiled and executed with .NET SDK 10.0.400. Representative results for population count, power-of-two detection, logarithm, rotation, absolute value, min/max, clamp, division/remainder, and zero counts matched their documented semantics.

## Measurement summary

### Population count

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 31 | 31 |
| Golfed variant | expression | 15 | 15 |
| Saving | | 16 | 16 |

## Entry metadata

- **Entry title:** Generic-math APIs directly on primitive types
- **Status:** `compiled`
- **Categories:** `advanced`, `arithmetic-and-numerics`, `bitwise-operations`
- **Mechanisms:** `library`, `type-system`, `arithmetic`
- **Minimum C#:** 11.0
- **Minimum runtime:** .NET 7
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.int32.popcount>
  - <https://learn.microsoft.com/dotnet/api/system.int32.rotateleft>
  - <https://learn.microsoft.com/dotnet/api/system.int32.divrem>
  - <https://learn.microsoft.com/dotnet/api/system.numerics.ibinarynumber-1>
