# Generate Gray-code traversals algebraically

> **Level:** Intermediate · **Applicability:** Binary State Traversal · **Risk:** Domain Sensitive · **Obscurity:** Uncommon

Binary-reflected Gray code orders bit masks so adjacent values differ in exactly
one bit. Replacing recursive reflection with one XOR expression can remove the
stored sequence, recursion, and explicit reflection logic.

## Recognition signal

Consider this technique when:

- every state is an `n`-bit mask;
- consecutive states should toggle exactly one choice;
- a subset search can update its score from the changed bit;
- an output or lookup needs the reflected Gray-code permutation.

## Baseline

The following independently constructed function follows the recursive
reflection definition. Its declared comparison domain is `0<=n<65536`.

```csharp
int G(int n){int p=1;for(;p<=n;p*=2);p/=2;return p>1?p+G(2*p-1-n):n;}
```

## Golfed variant

```csharp
int G(int n)=>n^n/2;
```

## Transformation

For a nonnegative binary index `n`, shifting right by one aligns every bit with
its predecessor. XOR therefore emits a `1` exactly where adjacent index bits
differ:

```text
G(n) = n XOR floor(n/2)
```

In C#, integer division by two equals the right shift for nonnegative `int`
values. Division binds more tightly than XOR, so `n^n/2` means `n^(n/2)`
without parentheses.

## Why it works

The recursive Gray-code construction prefixes the first half with zero and a
reversed copy with one. The XOR formula produces the same reflection at every
bit boundary. For consecutive indices, `G(n)^G(n+1)` has exactly one set bit,
so a traversal can update only the state component represented by that bit.

## Constraints

- The documented formula uses the standard binary-reflected Gray code.
- The `/2` spelling requires `n>=0`; signed division and arithmetic right shift
  differ for negative odd values.
- The result is a mask, not the position of the changed bit.
- Incremental algorithms must still identify and apply the toggled component.
- A different required state order cannot be silently replaced by Gray order.

## Invariant and equivalence domain

On `0<=n<65536`, the recursive Baseline and algebraic variant return the same
`int`. Across the sequence, every value in the 16-bit domain appears once and
every adjacent pair has Hamming distance one.

The algebraic expression itself is valid for the full nonnegative `int` domain.
The narrower registered domain avoids overflow in the deliberately literal
recursive Baseline's `p*=2` loop.

## Cost ledger

The transformed function removes:

- the power-of-two search;
- recursive reflection;
- the local variable and loop;
- all explicit boundary arithmetic.

It introduces no import, table, allocation, or decoder. If the surrounding
algorithm needs binary order, however, changing to Gray order adds adaptation
cost and is not equivalent.

## Counterexample

For `n=-2`, `n/2` is `-1`, while `n>>1` is also `-1`; the expression produces a
numeric result, but standard Gray-code enumeration is defined here only for
nonnegative indices. More generally, replacing `>>1` by `/2` in signed-domain
code is invalid for negative odd inputs because C# division truncates toward
zero while arithmetic shift rounds downward.

## Combinations

- [Bitwise operations](bitwise-operations.md) supplies masks and set-bit tests.
- [Symmetry and periodicity](symmetry-and-periodicity.md) can reduce a repeated
  Gray-indexed output before traversal.
- [State-role fusion](../obscure/state-role-fusion.md) may let the mask also
  carry the current subset state.
- [Finite-domain behavior](../advanced/finite-domain-behavior.md) can map the
  generated masks directly to a packed output table.

## Measurement summary

The exact functions are registered in the central verifier. Both variants were
compiled with C# 14 on .NET 10 and compared for every `n` from `0` through
`65535`.

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 69 | 69 |
| Golfed variant | function | 20 | 20 |
| Saving | function | 49 | 49 |

## Entry metadata

- **Entry title:** Generate Gray-code traversals algebraically
- **Status:** `tested`
- **Categories:** `foundations`, `algorithmic-transformations`, `bitwise-operations`
- **Mechanisms:** `gray-code`, `xor`, `state-ordering`, `subset-traversal`
- **Minimum C#:** C# 1
- **Minimum runtime:** .NET 1
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** Function
- **Typical impact:** Structural
- **Sources:**
  - [Trystram, *Coding* lecture notes: reflected construction and XOR conversion](https://datamove.imag.fr/denis.trystram/SupportsDeCours/GrayCode.pdf)
  - [Microsoft C# bitwise and shift operators](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators)
  - [Urs Richli's analysis of *Bitshift Variations in C Minor*](https://github.com/ujr/bitfiddle/blob/master/Analysis.md)
