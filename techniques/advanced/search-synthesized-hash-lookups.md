# Search-synthesized hashes for finite-domain lookups

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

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

## Search output classes, not unique input identities

Let `O(x)` be the required output for valid input `x`. A candidate index function
`H` is sufficient when:

```text
H(x) = H(y)  implies  O(x) = O(y)
```

over the declared input domain. `H` does not need to distinguish inputs that
already belong to the same output class. This weaker condition is often much
cheaper than a minimal perfect hash and can reduce both the modulus and the
number of occupied table cells.

The search should therefore begin by partitioning valid inputs by output. Reject
a collision only when it joins different partitions. After a candidate index is
known, assign one stored output to each reachable index and fill unreachable
positions with whichever value has the cheapest literal representation.

This principle also applies beyond strings. Boolean predicates need only two
classes; categorization problems need one class per label; challenges accepting
several equivalent outputs may permit an even coarser partition after the
validator contract is analyzed.

## Try direct retrieval before preserving identity

A perfect hash first preserves which key was supplied and then indexes stored
data. Golf often needs less: only the required observable value on the declared
domain. Search direct functions such as XOR, modular, polynomial, or linear
maps before committing to a separate index and carrier:

```text
key → required value
```

instead of:

```text
key → unique index → stored value
```

This is the static-function or retrieval view used by structures such as
Bloomier filters. Their concrete data structures are normally too expensive for
short C# source, but the distinction is useful: key identity is not part of the
contract unless some later operation observes it.

When input `x` permits an accepted set `A(x)`, a bucket is locally valid only if
the accepted sets of all colliding inputs have a nonempty intersection. Choose
the cheapest common value from that intersection. This shortcut is invalid for
globally coupled outputs—unique labels, paths, schedules, or other cross-item
constraints require the complete validator in the search loop.

## Co-synthesize hash, carrier, and decoder

Minimizing the hash expression alone is the wrong objective. Search the complete
pipeline:

```text
input projection → index expression → carrier → extraction → output adaptation
```

For one index function, compare at least:

- a string indexed by character position;
- a packed integer shifted and masked by the index;
- a bitset for a Boolean result;
- an inverse string searched with `IndexOf`;
- a small arithmetic decoder when outputs follow a progression;
- a generated or runtime-resident table when its acquisition is shorter.

A slightly longer index may produce dense positions and eliminate padding. A
larger modulus may allow an output string with repeated, compressible regions.
A collision-compatible index may make a bitset possible where a multi-value
table was previously required. Retain several complete candidates rather than
committing to the shortest intermediate hash.

Use this source-cost objective:

```text
projection + hash + constants + carrier + extraction + casts + adaptation
```

Include declarations, imports, qualification, repeated use, and required
parentheses at the actual submission scope. Carrier entropy or abstract table
size is not a C# source metric.

## Build a C#-aware candidate grammar

A practical enumerator can combine a deliberately small set of typed fragments:

- `s.Length`, selected characters, and character sums or XORs;
- arithmetic with short constants;
- shifts, masks, remainder, and chained remainder;
- reversible normalization of integer labels by subtracting an origin, removing
  a common power-of-two factor, or multiplying by an odd modular inverse;
- multiply-add recurrences over the input;
- comparisons or conditionals when they remove table dimensions;
- deterministic framework calls only when their full call shape is competitive.

The grammar and cost model must reflect C# rather than abstract syntax-tree
size:

- precedence may remove or require parentheses;
- numeric promotion can add casts or change overflow width;
- a literal's suffix can be necessary for the intended operator;
- `&` and `%` have different domain requirements even when both reduce values;
- a lambda, import, or fully qualified type can dominate a short recurrence;
- Unicode carrier characters have different character and UTF-8-byte costs.

Deduplicate candidates by their behavior vector on the valid domain. For each
vector, retain contextually distinct cheap C# spellings, not merely the tree
with the fewest nodes. A safe search key includes at least static type,
constant-expression status, precedence class, checked context, and behavior
vector. If effects are permitted, it must also retain exceptions, mutations,
termination, and observable I/O. Equal numeric outputs do not make `int`,
`uint`, `long`, and `char` expressions interchangeable inside a parent call.

Keep a small Pareto set when one representative is shorter alone but another
avoids a cast, binds a cheaper overload, or needs fewer parentheses in its
eventual context.

For sparse integer labels, normalize before searching an irreversible hash.
The differences from one chosen origin may share a greatest common divisor or
power-of-two factor. Removing it can turn a sparse mapping into consecutive
indices, eliminate empty table slots, or make a smaller mask sufficient. The
normalization itself must be priced in C#: division may be shorter source than
a multiply/rotate sequence even when the latter is faster machine code.

## Counterexample-guided search

Large finite domains need not be evaluated in full for every generated syntax
tree. A counterexample-guided loop can reduce search cost without weakening the
final evidence:

1. start with boundary and representative inputs;
2. synthesize candidates that satisfy the current sample;
3. test each survivor against the complete declared finite domain;
4. add the first distinguishing input to the sample;
5. repeat until a candidate survives or the search space is exhausted;
6. independently exhaust the final candidate before documenting it as tested.

For non-finite domains, use the same loop with an oracle, boundary partitions,
and deterministic randomized cases, but do not describe the result as globally
equivalent without a proof. Preserve the smallest counterexample for each
attractive failed family; it records the missing domain assumption and prevents
the same false optimization from being rediscovered.

## Solve finite mappings algebraically

Brute-force seed search is not the only construction. For a fixed finite input
set, choose a hash family whose unknown coefficients enter linearly, translate
the required bucket values into equations over a finite field, and solve the
system with modular Gaussian elimination. A bucketed construction can solve
smaller systems and reuse suffix state between buckets.

This changes the search from “try seeds until one happens to work” to “solve
the selected carrier family, then price the emitted decoder and constants”. It
does not guarantee a golf win: rank failure can make the system unsatisfiable,
and a solvable coefficient vector may cost more C# source than a table or
searched recurrence. Promotion requires a measured C# Baseline/Golfed pair over
the complete declared finite domain.

## Counterexample outside the declared domain

The measured expression is intentionally correct only for the eight listed
colors. `cyan` has a code-unit sum of 427, and `427%14` is 7, the same index as
`red`. The Golfed variant therefore returns `A` for `cyan`, while the Baseline's
default arm returns `_`.

This is not a defect under the stated contract; it is the boundary that makes
the compression possible. If arbitrary strings are permitted, the candidate
needs a membership check or a different mapping, and that repair must be
included in the size comparison.

## Complete search protocol

1. Freeze every valid input and its accepted output set.
2. Partition inputs by output equivalence.
3. Choose typed projection and hash grammars that are valid under the target
   overflow, character, and culture rules.
4. Enumerate behavior vectors and discard cross-class collisions.
5. Co-synthesize reachable table positions and compare carrier families.
6. Emit complete C# candidates and let the compiler reject invalid overloads,
   conversions, or tokenizations.
7. Measure characters and UTF-8 bytes at the real submission scope.
8. Exhaust the finite domain and retain counterexamples for rejected families.
9. Re-run the best candidates under the declared compiler and runtime profile.

The output of this process is not proof of optimality unless both the expression
grammar and cost model are complete for the claimed search space. Report the
searched grammar and bounds instead of calling a survivor the shortest possible
C# solution.

## Why ordinary `GetHashCode` is usually unsuitable

Modern string hash codes can vary between processes and runtime configurations. A solution that indexes a table with `s.GetHashCode()` is not reproducible unless the exact execution environment guarantees the required mapping.

A tiny explicit recurrence costs more source but gives deterministic semantics and exposes constants that can be searched.

## Provenance

Acer used a brute-force-discovered `Aggregate` hash in a public C# solution to the “Calculate Bloons RBE” challenge. That solution demonstrates the technique on a larger real mapping. The example on this page was constructed independently and uses different inputs, constants, table contents, and outputs.

Neumann and Goebbert describe compile-time hashing of sparse integer switch
labels, including reversible origin/GCD normalization before perfect hashing.
Their objective is execution speed and table density, not C# source length; the
transfer here is limited to the candidate grammar and must be rescored with the
complete C# carrier.

## Research interpretation

This is conditionally correct superoptimization: equivalence is required only over the valid challenge domain. Research on conditionally correct superoptimization and enumerative bit-vector synthesis provides a systematic basis for searching these expressions rather than guessing them manually.

## Constraints

- Every permitted input must be included in the search and verification set.
- Invalid inputs may collide or fail only when the challenge truly excludes them.
- Arithmetic overflow is part of the hash definition and must be fixed by type and compiler context.
- The table must be measured together with the decoder.
- Culture-dependent normalization and randomized framework hashes require an explicit environment guarantee.
- The search result is only as complete as its typed grammar and source-cost
  model; a missed expression family can contain a shorter solution.
- Empty strings, short strings, and non-ASCII input can invalidate selected
  character positions or arithmetic bounds even when ordinary examples pass.

## Combination opportunities

- Feed the synthesized index into a [packed integer lookup](packed-bitset-lookups.md)
  when the outputs fit fixed-width fields.
- Search an [inverse string lookup](inverse-string-lookups.md) when outputs form
  a denser domain than inputs.
- Apply [ASCII low-bit projections](../obscure/ascii-low-bit-projections.md) before hashing
  only when the input alphabet proves the projection collision-safe.
- Use [algebraic state encoding](../obscure/algebraic-state-encodings.md) when a searched
  transition table can disappear into a recurrence instead of being packed.
- Compare [runtime metadata](../obscure/runtime-metadata-as-data.md) before embedding a
  carrier that the framework already exposes.
- Feed accepted-output sets into
  [validator-aware search](../../research/validator-aware-search.md) when one
  fixed output per input is not required.

## Related techniques

- [Packed integer lookups](packed-bitset-lookups.md)
- [Inverse string lookups](inverse-string-lookups.md)
- [Data packing and lookups](../foundations/data-packing-and-lookups.md)
- [Inverse-map packed combination](../../combinations/inverse-map-packed-lookup.md)

## Verification

The eight-domain example was compiled and executed with .NET SDK 10.0.400 and C# 14. All eight inputs produced `ABCDEFGH` in the declared order.

The co-synthesis and counterexample-guided procedures describe a reproducible
research method; they do not establish that the displayed expression is
globally minimal or that every listed grammar family has been implemented.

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
- **Categories:** `advanced`, `data-packing-and-lookups`, `algorithmic-transformations`
- **Mechanisms:** `search`, `hashing`, `encoding`, `algorithm`
- **Minimum C#:** 3.0
- **Minimum runtime:** .NET 3.5
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://codegolf.stackexchange.com/a/260082>
  - [Magic hashes via modular linear systems](https://lydxn.github.io/posts/fun-with-magic-hashes-in-python/)
  - [Neumann and Goebbert, *Improving Switch Statement Performance with Hashing Optimized at Compile Time*](https://programming.sirrida.de/hashsuper.pdf)
  - <https://theory.stanford.edu/~aiken/publications/papers/oopsla15a.pdf>
  - <https://doi.org/10.1145/3632913>
  - [The Bloomier Filter](https://www.cs.princeton.edu/~chazelle/pubs/soda04.pdf)
  - [Program Synthesis](https://web.eecs.umich.edu/~weimerw/2022-481F/readings/Gulwani17.pdf)
