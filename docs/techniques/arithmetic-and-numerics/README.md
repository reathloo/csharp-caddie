# Arithmetic identities and range-dependent comparisons

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Advanced continuation: [floating sentinels, masked shifts, and overflow state machines](../advanced-and-obscure/numeric-domain-abuse.md).


<details>
<summary>On this page</summary>

- [Integer-boundary rewrites](#integer-boundary-rewrites)
- [Complement as negation minus one](#complement-as-negation-minus-one)
- [Division and rounding](#division-and-rounding)
- [Scientific notation and literal types](#scientific-notation-and-literal-types)
- [Literal representations](#literal-representations)
- [Library mathematics](#library-mathematics)
- [Remainder-based range identities](#remainder-based-range-identities)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Integer-boundary rewrites

Adjacent integer bounds can remove one character:

### Baseline

```csharp
x<=0
```

### Golfed variant

```csharp
x<1
```


For integer `x`, these expressions are equivalent. Similar rewrites include `x>=1` to `x>0`.

By contrast, replacing `x!=0` with `x>0` requires `x` to be non-negative.

## Complement as negation minus one

### Baseline

```csharp
-a-1
```

### Golfed variant

```csharp
~a
```

The types and overflow context still matter inside a larger expression. Forms such as `-~a` for `a+1` are not automatically shorter than `a+1`; they become useful when they interact with precedence or another transformation.

## Division and rounding

For non-negative integer `n` and positive `d`, compare the general floating-point route with integer ceiling division.

### Baseline

```csharp
(int)Math.Ceiling((double)n/d)
```

### Golfed variant

```csharp
(n+d-1)/d
```

computes ceiling division. Signed integer division rounds toward zero, so the formula is not a general mathematical ceiling for negative operands.
For `int`, also require that `n+d-1` does not overflow in the active checked or unchecked context.

## Scientific notation and literal types

`1e3` is a `double`, not an `int`. For a `double` value of one thousand, compare these equivalent representations:

### Baseline

```csharp
1000d
```

### Golfed variant

```csharp
1e3
```

A visually short literal can still introduce conversions, overload changes, or floating-point behavior. Compare the complete expression and required result type.

## Literal representations

C# supports decimal, hexadecimal, and binary integer literals plus type suffixes. Compare the exact value rather than assuming another base is shorter:

Candidate representations of the same integer are `255`, `0xFF`, and `0b11111111`.

Here decimal is shortest. Character literals can represent suitable integer constants, but their UTF-8 source cost matters for non-ASCII characters.

Calculated constants such as `1<<n` may beat a long power-of-two literal when `n` is small or already available. Constant-expression type and overflow rules still apply.

## Library mathematics

`Math.Min`, `Max`, `Abs`, `Sqrt`, `Pow`, and `Clamp` can replace manual algorithms. For two already available values, a conditional expression may be shorter than `Math.Min`; for a larger computation, the library call may remove a whole loop. C# uses `^` for XOR, not exponentiation.

## Remainder-based range identities

For a value `b` guaranteed to be between 48 and 95 inclusive:

### Baseline

```csharp
b-48
```

### Golfed variant

```csharp
b%48
```

equals `b-48`. The form can remove parentheses when used next to multiplication or division, but it is a narrow range identity rather than a general subtraction replacement.

## Boundaries and related techniques

- Algebraic identities must preserve integer promotion, overflow, and rounding.
- Division-based rewrites need explicit sign and divisibility assumptions.
- Scientific notation changes literal type when suffixes or context differ.
- A range identity is valid only over the documented interval.

See [bitwise operations](../bitwise-operations/README.md),
[numeric-domain abuse](../advanced-and-obscure/numeric-domain-abuse.md), and
[primitive generic math](../advanced-and-obscure/primitive-generic-math.md).

## Measurement summary

### Integer-boundary rewrites

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 4 | 4 |
| Golfed variant | expression | 3 | 3 |
| Saving | | 1 | 1 |

## Entry metadata

- **Entry title:** Arithmetic identities and range-dependent comparisons
- **Status:** `syntax-reviewed`
- **Categories:** `arithmetic-and-numerics`
- **Mechanisms:** `arithmetic`, `syntax`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types>
