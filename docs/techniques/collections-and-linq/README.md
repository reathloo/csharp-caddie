# Collections, LINQ, and method groups

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Familiar

LINQ can replace whole loops, but method names, lambdas, imports, deferred execution, and materialization are part of the comparison.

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
- **Sources:** None recorded.
