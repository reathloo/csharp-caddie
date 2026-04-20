# BigInteger digit-vector dynamic programming

> **Level:** Expert · **Applicability:** Bounded Nonnegative DP · **Risk:** Carry Sensitive · **Obscurity:** Esoteric

A `BigInteger` can be more than a packed constant. Its digits in a deliberately
chosen base can hold an entire dynamic-programming vector. Addition updates all
lanes in parallel, while multiplication or division by the base shifts every
lane at once.

This turns scalar big-integer arithmetic into a compact form of SIMD within a
register.

## Baseline: update an array of parenthesis balances

Count the nonempty balanced subsequences of a string of at most 30 parentheses.
`d[i]` is the number of subsequences whose current balance is `i`.

```csharp
int f(string s){var d=new int[31];d[0]=1;foreach(var c in s)if(c<')')for(int i=29;i>=0;i--)d[i+1]+=d[i];else for(int i=0;i<30;i++)d[i]+=d[i+1];return d[0]-1;}
```

Descending and ascending iteration are required to avoid consuming a state
that the same character has just created.

## Pack the vector into base-B digits

Represent the vector by:

```text
D = d[0] + d[1]B + d[2]B² + ...
```

Choose `B=2³¹`. A length-30 input has at most `2³⁰` total subsequences, so no
lane can carry into its neighbor.

- retaining `D` represents skipping the current character;
- `D*B` shifts every balance upward for choosing `(`;
- `D/B` shifts every balance downward for choosing `)`;
- adding the shifted copy updates every DP lane simultaneously;
- `D%B` extracts the zero-balance lane.

## Golfed variant

```csharp
int f(string s){System.Numerics.BigInteger d=1,B=1L<<31;foreach(var c in s)d+=c<')'?d*B:d/B;return(int)(d%B)-1;}
```

The subtraction removes the empty subsequence. `c<')'` distinguishes `(` from
`)` only because the input alphabet is guaranteed to contain exactly those two
characters.

## General construction

For a DP vector `v` with nonnegative bounded entries:

1. choose a base strictly larger than every possible lane value;
2. encode lane `i` as the coefficient of `B^i`;
3. translate index shifts into multiplication or division by powers of `B`;
4. translate lane-wise addition into integer addition;
5. mask or take a remainder to extract required lanes;
6. prove that no intermediate operation creates a carry or borrow.

This works because positional arithmetic performs the same operation on every
coefficient until carries couple adjacent digits.

## Promising applications

- subset-sum and knapsack counts over small bounded totals;
- automaton-state counts;
- path counts by height, balance, or residue;
- polynomial coefficient updates;
- bounded convolution-like transitions;
- several counters that receive the same shifted contribution;
- Boolean reachability when lanes are separated far enough for bit operations.

## Carry and sign hazards

- `B` must exceed every intermediate lane value, not only the final answer.
- Negative coefficients cause borrows and invalidate independent lanes.
- Multiplication by a value other than a power of `B` can mix lanes.
- Division truncates; discarded low lanes must truly be invalid transitions.
- A modulus applied to the whole `BigInteger` is not automatically a modulus
  applied independently to every lane.
- The `System.Numerics` qualification or import is part of source cost.
- The judge's runtime and memory limit still bound the practical integer size.

## Why this differs from ordinary packing

Ordinary packing stores values and pays a decoder for each access. Digit-vector
DP keeps the representation packed throughout the computation. One arithmetic
operation replaces an entire loop over the stored fields, so the benefit can
grow with both data size and algorithmic complexity.

## Related techniques

- [Packed bitsets](packed-bitset-lookups.md)
- [Base conversion as decompression](base-conversion-decompression.md)
- [Bounded recurrence state](../../problem-solving/patterns/bounded-state-recurrences.md)
- [Pass fusion and streaming](../../problem-solving/patterns/pass-fusion-and-streaming.md)
- [Packing optimizer research plan](../../../research/packing-optimizer.md)

## Provenance

The go/codegolf “Parenthesis sequence (hard)” solutions exposed the packed
digit-vector mechanism in several languages. This C# implementation, base
bound, array baseline, and test harness were constructed independently.

## Verification

Both functions were compiled with .NET SDK 10.0.400 and C# 14. They were
compared exhaustively on all 131,071 parenthesis strings of lengths zero
through sixteen, then on 10,000 deterministic random strings of length 30.
The exact measured snippets are also registered in the central
[verification registry](../../../verification/cases.json) for repeatable
compilation, measurement, and differential execution.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Array DP | function | 158 | 158 |
| Packed `BigInteger` DP | function | 112 | 112 |
| Saving | | 46 | 46 |

The packed count includes the fully qualified `System.Numerics.BigInteger`
type, so it does not assume a free import.

## Entry metadata

- **Entry title:** BigInteger digit-vector dynamic programming
- **Status:** `tested`
- **Categories:** `advanced-and-obscure`, `algorithmic-transformations`, `data-packing-and-lookups`
- **Mechanisms:** `digit-vector`, `dynamic-programming`, `packed-arithmetic`
- **Minimum C#:** 3.0
- **Minimum runtime:** .NET Framework 4.0 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Algorithm and state compression
- **Sources:**
  - <https://bjin.github.io/go-codegolf-benchmark/#problems/32>
  - <https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/32.json>
  - <https://learn.microsoft.com/dotnet/api/system.numerics.biginteger>
