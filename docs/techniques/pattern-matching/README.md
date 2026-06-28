# Pattern matching and switch expressions

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Patterns can combine testing, destructuring, and binding, but their keywords are not automatically shorter than ordinary operators.


<details>
<summary>On this page</summary>

- [Multiple constants](#multiple-constants)
- [Relational patterns](#relational-patterns)
- [Property and list patterns](#property-and-list-patterns)
- [Bind a value inside an expression](#bind-a-value-inside-an-expression)
- [Switch expressions](#switch-expressions)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Multiple constants

### Baseline

```csharp
x==1||x==2||x==3
```

### Golfed variant

```csharp
x is 1 or 2 or 3
```

Whether the pattern wins depends on the number and textual size of alternatives. The space between `x` and `is` is required.

## Relational patterns

### Baseline

```csharp
x>0&&x<10
```

### Golfed variant

```csharp
x is >0 and <10
```

This expresses an integer range without repeating `x`. Compare the actual bounds and whitespace requirements.

## Property and list patterns

For a non-empty string:

### Baseline

```csharp
s.Length>0
```

### Golfed variant

```csharp
s is [_,..]
```

Property patterns can also test without a separate member-access expression, as in `s is {Length:>0}`. List patterns require the target type to provide the required length/count and indexer pattern support.

## Bind a value inside an expression

### Baseline

```csharp
int F(char c){var n=c-48;return n*n;}
```

### Golfed variant

```csharp
int F(char c)=>c-48 is{}n?n*n:0;
```

The empty property pattern always matches the non-nullable integer result and binds it to `n`; the fallback is unreachable. It hides an always-matching condition and must be measured in the exact surrounding function context. See [pattern captures as temporaries](../advanced-and-obscure/pattern-captures-as-temporaries.md) for compiled comparisons, null behavior, scope, and the rejected `void` variant.

## Switch expressions

### Baseline

```csharp
switch(x){case 1:return a;case 2:return b;default:return c;}
```

### Golfed variant

```csharp
x switch{1=>a,2=>b,_=>c}
```

This can replace value-producing `switch` statements or nested conditionals. Exhaustiveness, pattern order, and exception behavior are part of equivalence.

## Boundaries and related techniques

- Pattern keywords and required spaces often make small comparisons longer.
- List patterns require compatible length/count and indexer support.
- A switch expression must remain exhaustive or preserve the intended exception.
- A bound pattern variable can hide an always-true branch rather than save source.

See [operators and conditionals](../operators-and-booleans/README.md),
[compiler inference](../compiler-and-language-rules/README.md),
[pattern captures as temporaries](../advanced-and-obscure/pattern-captures-as-temporaries.md),
[tuple sequencing with a pattern capture](../advanced-and-obscure/tuple-expression-sequencing.md#combine-sequencing-with-a-pattern-temporary),
and [common false optimizations](../../pitfalls/common-false-optimizations.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Three integer constants | expression | 16 | 16 | 0 |
| Relational range | expression | 9 | 15 | -6 |
| Non-empty string | expression | 10 | 11 | -1 |
| Bind a computed temporary | function | 37 | 32 | 5 |
| Statement switch to expression | expression | 60 | 24 | 36 |

## Entry metadata

- **Entry title:** Pattern matching and switch expressions
- **Status:** `syntax-reviewed`
- **Categories:** `pattern-matching`
- **Mechanisms:** `syntax`, `type-system`, `control-flow`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/functional/pattern-matching>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/switch-expression>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/patterns>
