---
title: Arithmetic identities and range-dependent comparisons
status: syntax-reviewed
categories: [arithmetic-and-numerics]
mechanisms: [arithmetic, syntax]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement]
level: intermediate
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: local
sources: []
---

# Arithmetic identities and range-dependent comparisons

## Integer-boundary rewrites

Adjacent integer bounds can remove one character:

```csharp
x<=0
```

```csharp
x<1
```

| Variant | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 4 | 4 |
| Golfed | expression | 3 | 3 |
| Saving | | 1 | 1 |

For integer `x`, these expressions are equivalent. Similar rewrites include `x>=1` to `x>0`.

By contrast, replacing `x!=0` with `x>0` requires `x` to be non-negative.

## Complement as negation minus one

For two’s-complement integral values, C# defines bitwise complement so that:

```csharp
-a-1
```

can be written:

```csharp
~a
```

The types and overflow context still matter inside a larger expression. Forms such as `-~a` for `a+1` are not automatically shorter than `a+1`; they become useful when they interact with precedence or another transformation.

## Division and rounding

For non-negative integer `n` and positive `d`:

```csharp
(n+d-1)/d
```

computes ceiling division. Signed integer division rounds toward zero, so the formula is not a general mathematical ceiling for negative operands.

## Scientific notation and literal types

`1e3` is a `double`, not an `int`. A visually short literal can introduce conversions, overload changes, or floating-point behavior. Compare the complete expression and required result type.

## Literal representations

C# supports decimal, hexadecimal, and binary integer literals plus type suffixes. Compare the exact value rather than assuming another base is shorter:

```csharp
255
0xFF
0b11111111
```

Here decimal is shortest. Character literals can represent suitable integer constants, but their UTF-8 source cost matters for non-ASCII characters.

Calculated constants such as `1<<n` may beat a long power-of-two literal when `n` is small or already available. Constant-expression type and overflow rules still apply.

## Library mathematics

`Math.Min`, `Max`, `Abs`, `Sqrt`, `Pow`, and `Clamp` can replace manual algorithms. For two already available values, a conditional expression may be shorter than `Math.Min`; for a larger computation, the library call may remove a whole loop. C# uses `^` for XOR, not exponentiation.

## Remainder-based range identities

For a value `b` guaranteed to be between 48 and 95 inclusive:

```csharp
b%48
```

equals `b-48`. The form can remove parentheses when used next to multiplication or division, but it is a narrow range identity rather than a general subtraction replacement.

