# Assignment, increment, and Boolean operators

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Foundational · **Applicability:** General · **Risk:** Assumption Sensitive · **Obscurity:** Familiar


<details>
<summary>On this page</summary>

- [Compound assignment](#compound-assignment)
- [Increment and decrement](#increment-and-decrement)
- [Chained assignment](#chained-assignment)
- [Boolean XOR for inequality](#boolean-xor-for-inequality)
- [Non-short-circuit Boolean operators](#non-short-circuit-boolean-operators)
- [Conditional and null operators](#conditional-and-null-operators)
- [Tuple equality](#tuple-equality)
- [Combinations](#combinations)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Compound assignment

### Baseline

```csharp
a=a+b;
```

### Golfed variant

```csharp
a+=b;
```


Compound assignment can also differ subtly from an expanded assignment because C# performs an implicit conversion back to the left operand’s type. Do not assume `x+=y` and `x=x+y` are interchangeable for every pair of operand types.

## Increment and decrement

### Baseline

```csharp
a=a+1;
```

### Golfed variant

```csharp
a++;
```


Prefix and postfix forms produce different expression values:

- `a++` yields the old value and then increments.
- `++a` increments and yields the new value.

They are equivalent as standalone statements, but not necessarily inside a larger expression.

## Chained assignment

Assignments associate from right to left and yield the assigned value:

### Baseline

```csharp
a=0;b=0;
```

### Golfed variant

```csharp
a=b=0;
```

Both variables must accept the assigned value, and the change in assignment order must not affect observable behavior.

## Boolean XOR for inequality

For two `bool` operands:

### Baseline

```csharp
A!=B
```

### Golfed variant

```csharp
A^B
```


For numeric operands, `^` is bitwise XOR and is not an inequality test.

## Non-short-circuit Boolean operators

For Boolean operands, `&` and `|` return the same truth tables as `&&` and `||`, but they always evaluate both sides.

### Baseline

```csharp
A&&B
```

### Golfed variant

```csharp
A&B
```

The one-byte saving is valid only when evaluating `B` unconditionally cannot change the result through an exception, side effect, input read, mutation, or invalid access.

## Conditional and null operators

A value-producing branch can often become a conditional expression:

### Baseline

```csharp
if(A)b=c;else b=d;
```

### Golfed variant

```csharp
b=A?c:d;
```

The two result expressions must have a compatible type, and only the selected branch is evaluated.

For nullable values, `x??y` and `x??=y` can replace longer null checks. They are applicable only when nullability is part of the actual type and behavior; they do not express arbitrary false/zero fallback.

## Tuple equality

For two integer values, compare separate equality tests with tuple equality.

### Baseline

```csharp
x==5&&y==6
```

### Golfed variant

```csharp
(x,y)==(5,6)
```

This can replace two comparisons, but all tuple elements are evaluated and the feature requires C# 7.3 or later.

## Combinations

- Postfix values can move counter updates into loop conditions.
- Non-short-circuit operators can combine several pure comparisons.
- Assignment expressions can combine calculation and condition checks.

## Boundaries and related techniques

- Prefix and postfix operators produce different expression values.
- Compound assignment evaluates a receiver once and can include a narrowing conversion.
- `&` and `|` always evaluate both Boolean operands.
- Tuple equality evaluates every element and can invoke overloaded equality.

See [compound-assignment conversions](../advanced-and-obscure/compound-assignment-conversions.md),
[side-effect expression weaving](../advanced-and-obscure/side-effect-expression-weaving.md),
and [control-flow placement](../control-flow-and-loops/README.md).

## Measurement summary

### Compound assignment

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 6 | 6 |
| Golfed variant | statement | 5 | 5 |
| Saving | | 1 | 1 |

### Increment and decrement

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 6 | 6 |
| Golfed variant | statement | 4 | 4 |
| Saving | | 2 | 2 |

### Boolean XOR for inequality

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 4 | 4 |
| Golfed variant | expression | 3 | 3 |
| Saving | | 1 | 1 |

## Entry metadata

- **Entry title:** Assignment, increment, and Boolean operators
- **Status:** `syntax-reviewed`
- **Categories:** `operators-and-booleans`
- **Mechanisms:** `syntax`, `control-flow`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/assignment-operator>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/boolean-logical-operators>
