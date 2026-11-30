# Tokenization, precedence, and compiler inference

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** General · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon


<details>
<summary>On this page</summary>

- [Remove whitespace only at valid token boundaries](#remove-whitespace-only-at-valid-token-boundaries)
- [Use precedence instead of redundant parentheses](#use-precedence-instead-of-redundant-parentheses)
- [Target typing](#target-typing)
- [Generic inference and overload resolution](#generic-inference-and-overload-resolution)
- [Unicode identifiers are not free bytes](#unicode-identifiers-are-not-free-bytes)
- [Verbatim identifiers and enum casts](#verbatim-identifiers-and-enum-casts)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Remove whitespace only at valid token boundaries

Whitespace can disappear only when token boundaries remain intact.

### Baseline

```csharp
int[] f(int[] a) => a;
```

### Golfed variant

```csharp
int[]f(int[]a)=>a;
```

but `int a` cannot become `inta`, because that creates one identifier. Comments, numeric suffixes, contextual keywords, generic delimiters, and interpolated strings introduce additional boundaries to inspect.

## Use precedence instead of redundant parentheses

### Baseline

```csharp
a+(b*c)
```

### Golfed variant

```csharp
a+b*c
```

because multiplication binds more tightly than addition. Operators on the same precedence level may associate left-to-right or right-to-left; removing parentheses around subtraction, division, shifts, conditionals, null operators, or assignments can change the result.

## Target typing

Expected types can shorten `new`, collection expressions, lambdas, `default`, and conditional expressions. Compare a standalone construction with the target-typed form:

### Baseline

```csharp
List<int>a=new List<int>();
```

### Golfed variant

```csharp
List<int>a=new();
```

A transformation may stop compiling when moved out of the context that supplied the target type.

## Generic inference and overload resolution

Generic type arguments and lambdas can disappear when parameter types identify them. A shorter argument can also select a different overload, change numeric promotion, or introduce ambiguity. Treat the chosen signature as part of the technique.

## Unicode identifiers are not free bytes

C# accepts many Unicode identifier characters and Unicode escapes, but a non-ASCII one-character name can occupy multiple UTF-8 bytes. Alternative glyphs such as `≤` are not substitutes for C# operators such as `<=`.

## Verbatim identifiers and enum casts

`@` allows a keyword to be used as an identifier, but the extra character rarely helps a fresh golf solution. It matters when a supplied API already exposes an awkward name.

An enum member can sometimes be constructed from its known underlying value. Compare a named constant with the numeric representation when the mapping is fixed by the challenge.

### Baseline

```csharp
DayOfWeek.Sunday
```

### Golfed variant

```csharp
(DayOfWeek)0
```

This is valid only when the numeric mapping is part of the declared contract. The cast may still be longer than the member access in the complete context.

Modern features with unusually large structural savings—natural lambda types, primary constructors, `field`, and null-conditional assignment—are collected in [Modern C# syntax with structural savings](../advanced-and-obscure/modern-language-shortcuts.md).

## Boundaries and related techniques

- Removing whitespace is safe only when the resulting token stream is unchanged.
- Parentheses may encode evaluation order, associativity, or overload selection.
- Target typing disappears when an expression is moved to an untyped context.
- Shorter literals and casts can silently select another overload.

Continue with [declarations and target typing](../declarations-and-types/README.md),
[modern language shortcuts](../advanced-and-obscure/modern-language-shortcuts.md),
[tuple expression sequencing](../advanced-and-obscure/tuple-expression-sequencing.md),
and [common false optimizations](../../pitfalls/common-false-optimizations.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Remove optional whitespace | function | 22 | 18 | 4 |
| Rely on multiplication precedence | expression | 7 | 5 | 2 |
| Target-typed construction | statement | 27 | 17 | 10 |
| Construct a fixed enum value | expression | 16 | 12 | 4 |

## Entry metadata

- **Entry title:** Tokenization, precedence, and compiler inference
- **Status:** `syntax-reviewed`
- **Categories:** `compiler-and-language-rules`
- **Mechanisms:** `compiler`, `syntax`, `type-system`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`, `program`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/lexical-structure>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/member-access-operators>
