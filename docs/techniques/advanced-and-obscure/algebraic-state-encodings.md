# Algebraic state encodings

> **Level:** Expert · **Applicability:** Small Structured State Space · **Risk:** Proof Intensive · **Obscurity:** Esoteric

A small state machine does not always need a transition table. By renumbering
the states, its operation may become a short arithmetic recurrence.

This is stronger than packing a table: the representation is chosen so that
the table disappears.

## Baseline: encode quaternion transitions as a table

The eight states are `±1`, `±i`, `±j`, and `±k`. The following independently
constructed table uses one digit for every state/input pair.

```csharp
string f(string a){int n=4;foreach(var c in a)n="03211274254334164765563061077052"[4*n+"1ijk".IndexOf(c)]-48;return(n<4?"-":"")+"1kji"[n&3];}
```

The table works, but its 32 payload characters and index decoder dominate the
function.

## Choose a numbering that exposes the group operation

Number the result states as follows:

| `n` | Result |
|---:|---|
| 0, 1, 2, 3 | `-1`, `-k`, `-j`, `-i` |
| 4, 5, 6, 7 | `1`, `k`, `j`, `i` |

For a character `c` from `1ijk`, `c%25` yields `24,5,6,7`. Under the selected
encoding, multiplication can be updated modulo eight by:

```text
n ← n - (c mod 25) × (1 + 2(n mod 2)) mod 8
```

The factor is one for an even state and three for an odd state. This supplies
the sign-changing twist required by noncommutative quaternion multiplication.

## Golfed variant

```csharp
string f(string a){int n=4;foreach(var c in a)n=n-c%25*(n%2*2+1)&7;return(n<4?"-":"")+"1kji"[n&3];}
```

The final `&7` performs reduction modulo eight. The output table is no longer a
multiplication table: it only decodes the final state's sign and basis.

## How to discover an encoding

For a finite state set:

1. enumerate candidate numberings or parameterized encodings;
2. choose a small expression grammar for the transition;
3. compare the expression against the complete transition table;
4. retain the shortest expression for each observable behavior;
5. optimize the final decoder together with the transition;
6. prove the mapping on the full valid domain.

Useful expression families include:

- affine recurrences modulo a small power of two;
- XOR plus one sign bit;
- multiplication by a parity-selected constant;
- rotations and bit permutations;
- a small arithmetic hash followed by a residual lookup;
- redundant encodings that make one expensive transition trivial.

The mathematically most natural numbering is often not the cheapest textual
numbering.

## Broader applications

- small groups, orientations, and rotations;
- finite automata with symmetric transitions;
- board-piece states and direction updates;
- parsers whose transition table has algebraic structure;
- sign/magnitude pairs that can share one modular state;
- cyclic state plus a reflection or parity bit.

## Constraints

- The recurrence is correct only for the declared input alphabet.
- C# remainder and bitwise semantics must be included in the proof.
- A small transition expression can require a longer final decoder.
- State relabeling can complicate inputs, outputs, or accepting-state tests.
- Exhaustive testing is possible for one transition but does not replace a
  proof that repeated composition preserves the intended operation.

## Combination opportunities

- Co-synthesize the character projection, recurrence, and final output table.
- Use low ASCII bits or a modulus as the input symbol map.
- Store sign and basis in different bits of the same state.
- Fold termination or acceptance into a state value already produced by the
  recurrence.

## Related techniques

- [Finite-domain behavior](../../problem-solving/patterns/finite-domain-behavior.md)
- [Packed bitsets](packed-bitset-lookups.md)
- [Search-synthesized hashes](search-synthesized-hash-lookups.md)
- [Numeric-domain abuse](numeric-domain-abuse.md)
- [Bounded recurrence state](../../problem-solving/patterns/bounded-state-recurrences.md)

## Provenance

The arithmetic quaternion encoding was identified from the public model
solutions and explanation in the go/codegolf benchmark. The C# table,
translation, decoder, and validation harness on this page were constructed
independently rather than copied from the Python or JavaScript spellings.

## Verification

The table, arithmetic recurrence, and an independent conventional quaternion
multiplication table were compiled under .NET SDK 10.0.400 and C# 14. All
87,380 strings over `1ijk` of lengths one through eight produced identical
results.
The exact measured snippets are also registered in the central
[verification registry](../../../verification/cases.json) for repeatable
compilation, measurement, and differential execution.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Transition table | function | 141 | 141 |
| Algebraic recurrence | function | 99 | 99 |
| Saving | | 42 | 42 |

## Entry metadata

- **Entry title:** Algebraic state encodings
- **Status:** `tested`
- **Categories:** `advanced-and-obscure`, `algorithmic-transformations`, `data-packing-and-lookups`
- **Mechanisms:** `state-relabeling`, `modular-arithmetic`, `co-synthesis`
- **Minimum C#:** 1.0
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://bjin.github.io/go-codegolf-benchmark/#why/finding-a-different-approach>
  - <https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/09.json>
