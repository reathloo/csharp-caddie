# Search-synthesized hashes for finite-domain lookups

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

A golf hash does not need to be secure, stable for unknown values, or collision-free over all strings. It only needs to send the challenge's finite valid inputs to table positions whose outputs are correct.

That weaker requirement turns constants, multipliers, and moduli into a search problem.

## Independently constructed example

Assume the only valid strings are:

```text
red blue green yellow pink purple black white
```

and they map to `A` through `H` in that order.

### Baseline

```csharp
s switch{"red"=>'A',"blue"=>'B',"green"=>'C',"yellow"=>'D',"pink"=>'E',"purple"=>'F',"black"=>'G',"white"=>'H',_=>'_'}
```

For those eight strings, the sum of UTF-16 code units modulo 14 produces the distinct indices:

```text
red=7 blue=4 green=11 yellow=10 pink=0 purple=6 black=5 white=13
```

The outputs can therefore be placed at those positions in one string.

### Golfed variant

```csharp
"E___BGFA__DC_H"[s.Sum(c=>c)%14]
```


The underscore cells are unreachable for the declared domain. They may contain any cheap character compatible with later behavior.

## Search a family, not one formula

A useful family for strings is a small polynomial recurrence:

```csharp
s.Aggregate(0,(h,c)=>k*h+c)*a%m%n
```

Search over small textual constants `k`, `a`, `m`, and `n`. The objective is not merely the smallest collision-free modulus. Minimize the UTF-8 length of the complete decoder plus its table.

Collisions are acceptable when colliding inputs require the same output. This can shrink the table more than insisting on a perfect hash.

Other searchable families include:

- selected character positions, lengths, sums, XORs, and products;
- repeated multiply-add recurrences;
- shifts and masks over selected characters;
- two moduli in sequence when their decimal constants are shorter than one large modulus;
- normalization before hashing, such as case folding through low ASCII bits;
- a hash followed by a packed integer rather than an array or string.

## Why ordinary `GetHashCode` is usually unsuitable

Modern string hash codes can vary between processes and runtime configurations. A solution that indexes a table with `s.GetHashCode()` is not reproducible unless the exact execution environment guarantees the required mapping.

A tiny explicit recurrence costs more source but gives deterministic semantics and exposes constants that can be searched.

## Provenance

Acer used a brute-force-discovered `Aggregate` hash in a public C# solution to the “Calculate Bloons RBE” challenge. That solution demonstrates the technique on a larger real mapping. The example on this page was constructed independently and uses different inputs, constants, table contents, and outputs.

## Research interpretation

This is conditionally correct superoptimization: equivalence is required only over the valid challenge domain. Research on conditionally correct superoptimization and enumerative bit-vector synthesis provides a systematic basis for searching these expressions rather than guessing them manually.

## Constraints

- Every permitted input must be included in the search and verification set.
- Invalid inputs may collide or fail only when the challenge truly excludes them.
- Arithmetic overflow is part of the hash definition and must be fixed by type and compiler context.
- The table must be measured together with the decoder.
- Culture-dependent normalization and randomized framework hashes require an explicit environment guarantee.

## Related techniques

- [Packed integer lookups](packed-bitset-lookups.md)
- [Inverse string lookups](inverse-string-lookups.md)
- [Data packing and lookups](../data-packing-and-lookups/README.md)
- [Inverse-map packed combination](../../combinations/inverse-map-packed-lookup.md)

## Verification

The eight-domain example was compiled and executed with .NET SDK 10.0.400 and C# 14. All eight inputs produced `ABCDEFGH` in the declared order.

## Measurement summary

### Independently constructed example

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 118 | 118 |
| Golfed variant | expression | 32 | 32 |
| Saving | | 86 | 86 |

## Entry metadata

- **Entry title:** Search-synthesized hashes for finite-domain lookups
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `data-packing-and-lookups`, `algorithmic-transformations`
- **Mechanisms:** `search`, `hashing`, `encoding`, `algorithm`
- **Minimum C#:** 3.0
- **Minimum runtime:** .NET 3.5
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://codegolf.stackexchange.com/a/260082>
  - <https://theory.stanford.edu/~aiken/publications/papers/oopsla15a.pdf>
  - <https://doi.org/10.1145/3632913>
