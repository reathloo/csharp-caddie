---
title: Collections, LINQ, and method groups
status: syntax-reviewed
categories: [collections-and-linq]
mechanisms: [library, type-system, algorithm]
language-min: "3.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement, function, program]
level: intermediate
applicability: common-constraint
risk: assumption-sensitive
obscurity: familiar
impact: structural
sources: []
---

# Collections, LINQ, and method groups

LINQ can replace whole loops, but method names, lambdas, imports, deferred execution, and materialization are part of the comparison.

## Method group instead of forwarding lambda

```csharp
a.Select(x=>int.Parse(x))
```

can become:

```csharp
a.Select(int.Parse)
```

when overload resolution can select a compatible method. Overloaded methods or incompatible delegate signatures can require the lambda or a cast.

## Use terminal operations directly

If a sequence is already available, `Sum`, `Any`, `All`, `Min`, `Max`, or `Count` can replace manual iteration. Avoid `ToArray()` or `ToList()` when the next operation can consume `IEnumerable<T>` directly.

## `Any` for existence

`values.Any()` can be shorter and stop after the first element. For an array or list, `Length>0` or `Count>0` may use fewer source characters and avoid enumeration machinery.

## Sequence construction

`Enumerable.Range`, `Repeat`, `Zip`, `Skip`, and `Take` can eliminate indexing code when a sequence transformation already uses LINQ. They are usually not competitive against a tiny standalone `for` loop unless they unlock further chained operations.

## Adjacent pairs

```csharp
x.Zip(x.Skip(1))
```

produces adjacent pairs on modern .NET. The source is only appropriate when repeated or deferred enumeration of `x` is safe.

## Collection expressions

C# 12 supports target-typed forms such as:

```csharp
int[]a=[1,2,3];
int[]b=[0,..a,9];
```

The spread creates a new collection. It does not append to an existing array in place.

