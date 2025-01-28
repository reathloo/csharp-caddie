---
title: Assignment, increment, and Boolean operators
status: syntax-reviewed
categories: [operators-and-booleans]
mechanisms: [syntax, control-flow]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement]
level: foundational
applicability: general
risk: assumption-sensitive
obscurity: familiar
impact: local
sources: []
---

# Assignment, increment, and Boolean operators

## Compound assignment

```csharp
a=a+b;
```

```csharp
a+=b;
```

| Variant | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 6 | 6 |
| Golfed | statement | 5 | 5 |
| Saving | | 1 | 1 |

Compound assignment can also differ subtly from an expanded assignment because C# performs an implicit conversion back to the left operand’s type. Do not assume `x+=y` and `x=x+y` are interchangeable for every pair of operand types.

## Increment and decrement

```csharp
a=a+1;
```

```csharp
a++;
```

| Variant | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 6 | 6 |
| Golfed | statement | 4 | 4 |
| Saving | | 2 | 2 |

Prefix and postfix forms produce different expression values:

- `a++` yields the old value and then increments.
- `++a` increments and yields the new value.

They are equivalent as standalone statements, but not necessarily inside a larger expression.

## Chained assignment

Assignments associate from right to left and yield the assigned value:

```csharp
a=0;b=0;
```

```csharp
a=b=0;
```

Both variables must accept the assigned value, and the change in assignment order must not affect observable behavior.

## Boolean XOR for inequality

For two `bool` operands:

```csharp
A!=B
```

```csharp
A^B
```

| Variant | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 4 | 4 |
| Golfed | expression | 3 | 3 |
| Saving | | 1 | 1 |

For numeric operands, `^` is bitwise XOR and is not an inequality test.

## Non-short-circuit Boolean operators

For Boolean operands, `&` and `|` return the same truth tables as `&&` and `||`, but they always evaluate both sides.

```csharp
A&&B
```

```csharp
A&B
```

The one-byte saving is valid only when evaluating `B` unconditionally cannot change the result through an exception, side effect, input read, mutation, or invalid access.

## Conditional and null operators

A value-producing branch can often become a conditional expression:

```csharp
if(A)b=c;else b=d;
```

```csharp
b=A?c:d;
```

The two result expressions must have a compatible type, and only the selected branch is evaluated.

For nullable values, `x??y` and `x??=y` can replace longer null checks. They are applicable only when nullability is part of the actual type and behavior; they do not express arbitrary false/zero fallback.

## Tuple equality

Modern C# can compare compatible value tuples element by element:

```csharp
(x,y)==(5,6)
```

This can replace two comparisons, but all tuple elements are evaluated and the feature requires C# 7.3 or later.

## Combinations

- Postfix values can move counter updates into loop conditions.
- Non-short-circuit operators can combine several pure comparisons.
- Assignment expressions can combine calculation and condition checks.

