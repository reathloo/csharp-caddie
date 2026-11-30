# Declarations and type inference

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Foundational · **Applicability:** General · **Risk:** Safe · **Obscurity:** Familiar

Declaration costs depend on how often a type name, initializer, or constructor must appear across the measured scope.


<details>
<summary>On this page</summary>

- [Combine declarations of the same type](#combine-declarations-of-the-same-type)
- [Compare `var` with the actual type](#compare-var-with-the-actual-type)
- [Target-typed construction](#target-typed-construction)
- [Infer array element types](#infer-array-element-types)
- [Reuse an initialized value](#reuse-an-initialized-value)
- [Contextual literals and declarations](#contextual-literals-and-declarations)
- [`dynamic` is a semantic change](#dynamic-is-a-semantic-change)
- [Combinations](#combinations)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Combine declarations of the same type

### Baseline

```csharp
int a=1;int b=2;
```

### Golfed variant

```csharp
int a=1,b=2;
```


The declarators must use the same explicit type. An implicitly typed local declaration cannot contain multiple declarators, so `var a=1,b=2;` is invalid.

## Compare `var` with the actual type

`var` saves source only when it is shorter than the inferred type and the initializer already provides enough information. For a simple `int`, it is not shorter:

### Baseline

```csharp
int x=1;
```

### Golfed variant

```csharp
var x=1;
```

Both declarations have the same local length because `int` and `var` are three characters. `var` also requires an initializer and does not mean dynamic typing.

## Target-typed construction

When the destination supplies the type, C# 9 and later can omit it from construction.

### Baseline

```csharp
List<int>a=new List<int>();
```

### Golfed variant

```csharp
List<int>a=new();
```

The target type must be known. A standalone `var a=new();` has no type to infer.

## Infer array element types

### Baseline

```csharp
new int[]{1,2}
```

### Golfed variant

```csharp
new[]{1,2}
```

when all elements have a compatible best common type. C# 12 collection expressions are another target-typed candidate:

```csharp
int[]a=[1,2];
```

but `var a=[1,2];` has no target type and is invalid.

## Reuse an initialized value

### Baseline

```csharp
int a=s.Length,b=s.Length;
```

### Golfed variant

```csharp
int a=s.Length,b=a;
```

only when the second value is meant to equal the first evaluation. Reusing a result is not equivalent to calling a stateful or nondeterministic function twice.

## Contextual literals and declarations

The `default` literal can omit a repeated type when the destination supplies it:

```csharp
int a=default;
```

Inline declarations such as `out var x` can combine a declaration with a call. Discards remove a result only when that value is genuinely unused.

Tuple assignment can update several existing variables:

```csharp
(a,b)=(b,a);
```

This may replace a temporary when swapping values, but tuple syntax is not automatically shorter for arbitrary multiple assignments.

## `dynamic` is a semantic change

`dynamic` can place different runtime types in one explicit declaration, but it moves member and operator binding to runtime. The advanced [`dynamic` declaration-compression entry](../advanced-and-obscure/dynamic-declaration-compression.md) measures the narrow cases where that semantic change saves source.

## Combinations

- Target typing combines well with collection expressions.
- Same-type declarations can expose opportunities for reused initializers.
- Type changes can remove one declaration cost while introducing casts elsewhere; measure the complete scope.

## Boundaries and related techniques

- `var` preserves the inferred static type; `dynamic` defers binding to runtime.
- Target-typed `new` requires an unambiguous type from the surrounding context.
- Combining declarations can extend scope or change definite-assignment behavior.
- Reused variables may prevent recursion, reentrancy, or another type-specific saving.

See [compiler inference](../compiler-and-language-rules/README.md),
[compound-assignment conversions](../advanced-and-obscure/compound-assignment-conversions.md),
[dynamic declaration compression](../advanced-and-obscure/dynamic-declaration-compression.md),
and [modern language shortcuts](../advanced-and-obscure/modern-language-shortcuts.md).

## Measurement summary

### Combine declarations of the same type

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statements | 16 | 16 |
| Golfed variant | statements | 12 | 12 |
| Saving | | 4 | 4 |

## Entry metadata

- **Entry title:** Declarations and type inference
- **Status:** `syntax-reviewed`
- **Categories:** `declarations-and-types`
- **Mechanisms:** `syntax`, `type-system`
- **Minimum C#:** 3.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`, `program`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/declarations>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/new-operator>
  - <https://learn.microsoft.com/dotnet/csharp/advanced-topics/interop/using-type-dynamic>
