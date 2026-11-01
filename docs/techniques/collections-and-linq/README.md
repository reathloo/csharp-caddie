# Collections, LINQ, and method groups

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Familiar

LINQ can replace whole loops, but method names, lambdas, imports, deferred execution, and materialization are part of the comparison.


<details>
<summary>On this page</summary>

- [Method group instead of forwarding lambda](#method-group-instead-of-forwarding-lambda)
- [Use terminal operations directly](#use-terminal-operations-directly)
- [`Any` for existence](#any-for-existence)
- [Sequence construction](#sequence-construction)
- [Adjacent pairs](#adjacent-pairs)
- [Collection expressions](#collection-expressions)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Method group instead of forwarding lambda

### Baseline

```csharp
a.Select(x=>int.Parse(x))
```

### Golfed variant

```csharp
a.Select(int.Parse)
```

when overload resolution can select a compatible method. Overloaded methods or incompatible delegate signatures can require the lambda or a cast.

## Use terminal operations directly

If a sequence is already available, `Sum`, `Any`, `All`, `Min`, `Max`, or `Count` can replace manual iteration. Avoid `ToArray()` or `ToList()` when the next operation can consume `IEnumerable<T>` directly.

## `Any` for existence

For an `IEnumerable<T>` whose enumeration is finite and side-effect-free, test whether it contains any element:

### Baseline

```csharp
values.Count()>0
```

### Golfed variant

```csharp
values.Any()
```

`Any()` stops after the first element. If `values` is an array or list, its `Length` or `Count` property may still be shorter. The extension methods also depend on LINQ being in scope.

## Sequence construction

`Enumerable.Range`, `Repeat`, `Zip`, `Skip`, and `Take` can eliminate indexing code when a sequence transformation already uses LINQ. They are usually not competitive against a tiny standalone `for` loop unless they unlock further chained operations.

At the specialist end, a terminal operator can be selected for its enumeration,
writable lambda parameter, short-circuit point, or accumulator rather than its
nominal aggregate. See [LINQ terminal operators as loop shells](../advanced-and-obscure/linq-terminal-operators-as-loop-shells.md)
for the complete-source break-even and empty-input hazards.

## Adjacent pairs

### Baseline

```csharp
Enumerable.Range(1,x.Length).Select(i=>(x[i-1],x[i]))
```

### Golfed variant

```csharp
x.Zip(x.Skip(1))
```

produces adjacent pairs on modern .NET. The source is only appropriate when repeated or deferred enumeration of `x` is safe.

## Collection expressions

C# 12 supports target-typed forms. Compare an array initializer with a collection expression when the target type is already declared:

### Baseline

```csharp
int[]a=new[]{1,2,3};
```

### Golfed variant

```csharp
int[]a=[1,2,3];
```

For a spread, `int[]b=[0,..a,9]` creates a new array containing the prefix, all elements of `a`, and the suffix. It does not append to an existing array in place. Compare it with the complete construction needed for the target type and available language version.

For newer operators that remove selectors and grouping pipelines, see [Modern LINQ operators](../advanced-and-obscure/modern-linq-operators.md).

An implementation-dependent extreme case can even adapt a `void` side effect to
an always-false `Any` predicate. See [`void` calls as false predicates](../advanced-and-obscure/void-calls-as-false-predicates.md) before reusing that compiler quirk.

## Boundaries and related techniques

- Deferred pipelines may enumerate a source later or more than once.
- `Any()` and `Count()>0` differ on infinite or side-effecting sequences.
- Method groups depend on overload resolution and the expected delegate type.
- Collection expressions require a target type and may allocate a new collection.

Related entries cover [functions and method groups](../functions-lambdas-and-recursion/README.md),
[modern LINQ operators](../advanced-and-obscure/modern-linq-operators.md),
[side-effecting terminal enumeration](../advanced-and-obscure/void-calls-as-false-predicates.md),
and an [ASCII digit fold](../../combinations/ascii-digit-fold.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Forwarding lambda to method group | expression | 25 | 19 | 6 |
| Existence through `Any` | expression | 16 | 12 | 4 |
| Adjacent pairs | expression | 53 | 16 | 37 |
| Target-typed collection expression | statement | 20 | 15 | 5 |

## Entry metadata

- **Entry title:** Collections, LINQ, and method groups
- **Status:** `syntax-reviewed`
- **Categories:** `collections-and-linq`
- **Mechanisms:** `library`, `type-system`, `algorithm`
- **Minimum C#:** 3.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/linq/>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.any>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.zip>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions>
