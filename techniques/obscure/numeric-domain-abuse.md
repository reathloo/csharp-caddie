# Floating sentinels, masked shifts, and overflow state machines

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Implementation Dependent · **Obscurity:** Esoteric

Numeric edge behavior can manufacture constants, normalize state, or terminate algorithms without explicit branches.

## Manufacture IEEE 754 sentinels

Floating-point division by zero does not throw for `double`. Compare the named IEEE constants with expressions that manufacture the same values.

### Baseline

```csharp
double.NaN
double.PositiveInfinity
double.NegativeInfinity
```

### Golfed variants

```csharp
0d/0
1d/0
-1d/0
```


The `d` forces floating-point division; `0/0` with integral operands is invalid.

## Detect NaN through failed self-equality

### Baseline

```csharp
double.IsNaN(x)
```

### Golfed variant

```csharp
x!=x
```

is true exactly when a `double` or `float` value is NaN. It is four bytes instead of 15 for `double.IsNaN(x)`.

The compiler can warn about comparison with the same variable. Golf environments that reject warnings or treat them as errors need a different profile.

## Let shifts perform the modulus

For `int` and `uint`, C# uses only the low five bits of a shift count. Compare explicit modulo normalization with the masked shift behavior.

### Baseline

```csharp
x<<(n%32)
```

### Golfed variant

```csharp
x<<n
```

already behaves as if the count were `n&31`. For `long` and `ulong`, the count is masked with 63.

This permits deliberate cyclic state machines and removes an explicit normalization when modulo-32 or modulo-64 behavior is exactly required. It also means an out-of-range index does not fail: it silently wraps to another bit position.

## Extract a sign mask

For an `int`, compare a relational sign test with the arithmetic right-shift mask.

### Baseline

```csharp
x<0?-1:0
```

### Golfed variant

```csharp
x>>31
```

produces `0` for non-negative values and `-1` for negative values. The mask can select bits, conditionally negate values, or be added directly without converting a Boolean.

The unsigned cast can instead produce numeric `0` or `1` when that result is more useful:

### Baseline

```csharp
x<0?1:0
```

### Alternative numeric representation (not locally shorter)

```csharp
(uint)x>>31
```

The cast-based form yields `uint`; choose it only when that type or the bit itself helps the surrounding expression.

## Use overflow as implicit modulo arithmetic

In the default unchecked context for nonconstant integral operations, compare explicit narrowing with increment on a narrow variable.

### Baseline

```csharp
b=(byte)(b+1)
```

### Golfed variant

```csharp
b++
```

wraps `b` to zero. A small integral type can therefore combine storage, modulo reduction, and a loop state transition.

The project compiler option can enable checked arithmetic. Constant expressions are checked by default even when ordinary runtime arithmetic is not. Treat overflow-dependent golf as environment-dependent.

## Combinations

- Use a signed right-shift mask to select fields from a packed lookup.
- Let byte overflow advance a finite-state machine without `%256`.
- Use NaN as a sentinel that propagates through later floating-point arithmetic.
- Exploit masked shifts when a packed table is cyclic or symmetric.
- Combine compound assignment with a narrow type so conversion and modulo truncation happen in one operator.

## Related techniques

- [Arithmetic and numerics](../foundations/arithmetic-and-numerics.md)
- [Bitwise operations](../foundations/bitwise-operations.md)
- [Compound-assignment conversions](../advanced/compound-assignment-conversions.md)
- [Packed integer lookups](../advanced/packed-bitset-lookups.md)

## Verification

NaN, both infinities, the self-inequality test, masked shifts, signed and unsigned sign extraction, and byte wraparound were compiled and executed with .NET SDK 10.0.400 and C# 14.

## Measurement summary

### Manufacture IEEE 754 sentinels

| Meaning | Baseline | Baseline bytes | Golfed variant | Golfed bytes |
|---|---|---:|---|---:|
| Not a number | `double.NaN` | 10 | `0d/0` | 4 |
| Positive infinity | `double.PositiveInfinity` | 23 | `1d/0` | 4 |
| Negative infinity | `double.NegativeInfinity` | 23 | `-1d/0` | 5 |

## Entry metadata

- **Entry title:** Floating sentinels, masked shifts, and overflow state machines
- **Status:** `compiled`
- **Categories:** `obscure`, `arithmetic-and-numerics`, `bitwise-operations`
- **Mechanisms:** `floating-point`, `overflow`, `bitwise`, `encoding`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/right-shift-operator>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/checked-and-unchecked>
