# Fuse passes and stream results

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

An intermediate collection is unnecessary when each produced value is consumed
once, in the same order, and no later step needs the complete collection. Moving
the consumer into the producing pass can remove storage and an entire traversal.

## Recognition signal

Consider this pattern when:

- one loop fills a collection and the next only enumerates it;
- output is the only consumer of generated values;
- a pipeline materializes data solely for the next stage;
- the producer and consumer have compatible ordering and failure behavior.

## Baseline

Assume `n` is already available and the required output includes one trailing
space after every square.

```csharp
var a=new int[n];for(int i=0;i<n;i++)a[i]=i*i;foreach(var x in a)Console.Write(x+" ");
```

## Transformation

The array is not part of the observable result. Each square can be written at
the moment it is produced, so the allocation, indexed assignment, and second
enumeration disappear.

## Golfed variant

```csharp
for(int i=0;i<n;i++)Console.Write(i*i+" ");
```

## Invariant and equivalence domain

For each non-negative `n`, both snippets write the squares of `0` through
`n-1` in ascending index order with the same separators. Both evaluate `i*i`
once per output and use the same `int` arithmetic.

Streaming is valid because no operation observes the array identity, length,
mutability, or contents after generation. If a later step needs the values
again or needs their count before output begins, the array may carry required
state rather than accidental storage.

## Effect-order audit

Pass fusion changes time as well as source:

- output begins before all values have been generated;
- an exception at index `k` leaves the first `k` values already written;
- producer and consumer side effects now alternate;
- mutations of shared state become visible earlier.

Those differences are irrelevant only when the challenge contract cannot
observe them.

## Cost ledger

The transformed form removes the array declaration, allocation, assignment,
second loop header, and iteration variable `x`. It does not add a decoder or
helper. This is why structural deletion usually matters more than compressing
the original two loops independently.

## Counterexample

If output must occur only after every square has been computed successfully,
streaming changes partial-output behavior when an exception occurs. Likewise,
sorting, reversing, revisiting, or indexing the completed values invalidates the
one-pass replacement unless those operations are fused too.

## Combination routes

- Move output into the iterator section when that makes the body empty.
- Fold separator state into the loop counter or output expression.
- Destroy recurrence state after writing its outgoing value.
- Fuse parsing, transformation, and output only after checking evaluation order.

## Related techniques

- [Algorithmic transformations](../../techniques/algorithmic-transformations/README.md)
- [Input and output](../../techniques/input-and-output/README.md)
- [Side-effect expression weaving](../../techniques/advanced-and-obscure/side-effect-expression-weaving.md)
- [Reverse digits while writing](../../combinations/reverse-digits-while-writing.md)

## Verification

Both snippets were embedded in equivalent output-capture harnesses, compiled
with .NET SDK 10.0.400 and C# 14, and compared for every `n` from `0` through
`30`.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statements | 86 | 86 |
| Golfed variant | statement | 43 | 43 |
| Saving | same observable task | 43 | 43 |

## Entry metadata

- **Entry title:** Fuse passes and stream results
- **Status:** `tested`
- **Problem signatures:** `stored-intermediate`, `multiple-passes`, `output-only-consumer`
- **Categories:** `problem-solving`, `algorithmic-transformations`, `input-and-output`
- **Mechanisms:** `pass-fusion`, `streaming`, `storage-elimination`, `effect-order`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>
  - <https://learn.microsoft.com/dotnet/api/system.console.write>
