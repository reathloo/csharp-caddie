# Modern LINQ operators that erase lambdas and groupings

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

Recent .NET releases added operators whose names are shorter than the selector/grouping pipelines they replace. They matter most when LINQ is already available in the measurement profile.

## Sort by the element itself with `Order`

### Baseline

```csharp
a.OrderBy(x=>x)
```

### Golfed variant

```csharp
a.Order()
```


`Order` requires .NET 7 or later and the default comparer. It does not replace a selector that transforms the key.

## Carry indices with `Index`

### Baseline

```csharp
a.Select((x,i)=>(i,x))
```

### Golfed variant

```csharp
a.Index()
```

The shown expressions contain 22 and 9 ASCII bytes. `Index`, added in .NET 9, returns `(Index, Item)` tuples and removes the index-aware lambda completely.

Tuple element names are `Index` and `Item`; a later deconstruction can rename them without changing the sequence.

## Frequency tables with `CountBy`

### Baseline

```csharp
a.GroupBy(x=>x).Select(g=>(g.Key,g.Count()))
```

### Golfed variant

```csharp
a.CountBy(x=>x)
```


The result elements are `KeyValuePair<TKey,int>`, not value tuples. Code accessing `.Item1` or using tuple-specific patterns must change accordingly.

## Per-key accumulation with `AggregateBy`

Assume `x.K` and `x.V` are `int` properties and the consumer needs key/total pairs as `KeyValuePair<int,int>`.

### Baseline

```csharp
a.GroupBy(x=>x.K).Select(g=>new KeyValuePair<int,int>(g.Key,g.Sum(x=>x.V)))
```

### Golfed variant

```csharp
a.AggregateBy(x=>x.K,0,(n,x)=>n+x.V)
```

`AggregateBy` can replace `GroupBy` followed by a per-group `Aggregate`, `Sum`, or custom loop. It becomes shorter only when the removed grouping pipeline and repeated selector outweigh the longer method name and accumulator lambda.

Unlike `GroupBy`, it does not allocate intermediate group sequences. That runtime distinction is secondary to code golf, but the different result and evaluation shape can affect equivalence.

## Collapse an outer join with `LeftJoin`

Assume `a` and `b` contain objects with compatible `K` keys, and the required
result is a pair for every left item plus each matching or default right item.

### Baseline

```csharp
a.GroupJoin(b,x=>x.K,y=>y.K,(x,g)=>(x,g)).SelectMany(z=>z.g.DefaultIfEmpty(),(z,y)=>(z.x,y))
```

### Golfed variant

```csharp
a.LeftJoin(b,x=>x.K,y=>y.K,(x,y)=>(x,y))
```

.NET 10's `LeftJoin` makes the former `GroupJoin` plus `SelectMany` translation a
single operator. The corresponding `RightJoin` can eliminate the mirrored shape
when the required preserved side is the second sequence.

The result selector still controls the output type. Check nullability, comparer
selection, ordering, repeated keys, and the exact default value for unmatched
elements before treating another outer-join implementation as equivalent.

## Replace ad hoc randomized ordering with `Shuffle`

When the contract accepts any non-cryptographic random permutation rather than a
specific random process, compare:

### Baseline

```csharp
a.OrderBy(_=>Random.Shared.Next())
```

### Golfed variant

```csharp
a.Shuffle()
```

`Shuffle`, added to LINQ in .NET 10, removes the key selector and random-number
source. This is a contract substitution, not exact algorithmic equivalence:
random-key sorting can collide and has a different distribution and consumption
pattern. Use it only when those differences are unobservable under the challenge.

## Other modern structural operators

- `MinBy` and `MaxBy` replace sorting or manual best-item tracking when the item, not just its key, is needed.
- `DistinctBy` removes the `GroupBy(...).Select(g=>g.First())` shape.
- `Chunk` replaces manual fixed-size batching.
- `Append` and `Prepend` can beat a collection expression when the target remains an enumerable and no materialization is required.
- `LeftJoin` and `RightJoin` replace the multi-operator outer-join translation in .NET 10.
- `Shuffle` replaces ad hoc randomized sorting when the contract permits its randomization semantics.

These operators are candidates, not guaranteed wins. Count the lambda, required materialization, and any later access adaptation.

## Related techniques

- [Collections and LINQ](../collections-and-linq/README.md)
- [Functions, lambdas, and method groups](../functions-lambdas-and-recursion/README.md)
- [Algorithmic transformations](../algorithmic-transformations/README.md)
- [ASCII digit fold](../../combinations/ascii-digit-fold.md)

## Verification

`Order`, `Index`, `CountBy`, `LeftJoin`, and `Shuffle` examples were compiled and
executed with .NET SDK 10.0.400. The outer-join pair was compared on matched,
unmatched, and duplicate-key inputs. `Shuffle` was checked for element count and
membership, not for equivalence to random-key sorting.

## Measurement summary

### Sort by the element itself with `Order`

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 15 | 15 |
| Golfed variant | expression | 9 | 9 |
| Saving | | 6 | 6 |

### Frequency tables with `CountBy`

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 44 | 44 |
| Golfed variant | expression | 15 | 15 |
| Saving | | 29 | 29 |

### Outer join with `LeftJoin`

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 92 | 92 |
| Golfed variant | expression | 40 | 40 |
| Saving | | 52 | 52 |

### Random permutation with `Shuffle`

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 34 | 34 |
| Golfed variant | expression | 11 | 11 |
| Saving | | 23 | 23 |

## Entry metadata

- **Entry title:** Modern LINQ operators that erase lambdas and groupings
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `collections-and-linq`
- **Mechanisms:** `library`, `algorithm`, `type-system`
- **Minimum C#:** 10.0
- **Minimum runtime:** .NET 7
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.order>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.index>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.countby>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.aggregateby>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.leftjoin>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.rightjoin>
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.shuffle>
  - <https://learn.microsoft.com/dotnet/core/whats-new/dotnet-9/libraries#linq>
