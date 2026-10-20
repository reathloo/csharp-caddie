# BigInteger digit-vector dynamic programming

> **Level:** Expert · **Applicability:** Bounded Nonnegative DP · **Risk:** Carry Sensitive · **Obscurity:** Esoteric

A `BigInteger` can be more than a packed constant. Its digits in a deliberately
chosen base can hold an entire dynamic-programming vector. Addition updates all
lanes in parallel, while multiplication or division by the base shifts every
lane at once.

This turns scalar big-integer arithmetic into SIMD-like packed-lane arithmetic
inside one arbitrary-precision value.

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

## Treat the integer as a coefficient vector

The useful abstraction is not “many values inside one number,” but a polynomial
evaluated at `B`:

```text
D = v₀ + v₁B + v₂B² + ...
```

Multiplication by mathematical \(B^k\) moves every coefficient `k` lanes upward.
Integer division by \(B^k\) moves it downward and discards the `k` lowest lanes. Addition
combines corresponding coefficients. More generally, multiplying by

```text
Q(B) = q₀ + q₁B + ... + qᵣBʳ
```

performs a convolution: output lane `i` receives
`q₀vᵢ + q₁vᵢ₋₁ + ... + qᵣvᵢ₋ᵣ`. This is useful only while every resulting
coefficient remains inside its lane. The `BigInteger` operation is ordinary
positional arithmetic; the vector interpretation is a proof supplied by the
golfer, not a feature enforced by the type.

This distinction explains the leverage. Ordinary packing makes storage smaller
but usually pays to unpack each element. Coefficient packing keeps the state in
its encoded form while the transition runs, so one addition or multiplication
can replace a loop over every lane.

## Choose a base from the largest intermediate value

For unsigned independent lanes, the central obligation is:

```text
0 <= vᵢ(t) < B
```

for every reachable lane `i` and every intermediate step `t`, including the
temporary result of a transition. A bound on the final answer is insufficient.
If one update adds `r` shifted copies whose lane bounds are `M₁...Mᵣ`, a simple
safe condition is `B > M₁+...+Mᵣ`. A tighter, transition-specific proof may use
different bounds for different lanes or iterations.

For the parenthesis example, at most `2^30` subsequences exist after 30 input
characters. Every lane count is therefore at most `2^30`, and `B=2^31` leaves
room for the largest reachable value without carrying. The strict inequality
matters: a coefficient equal to `B` is already represented as zero in its lane
plus one in the next.

When a direct global bound is inconvenient, derive one by induction:

1. bound every initialized lane;
2. express one transition as coefficient updates;
3. apply the bound to every source coefficient;
4. prove the resulting maximum is below `B`;
5. repeat for the declared iteration count or establish a closed invariant.

Choosing a much larger base may simplify the proof but can lengthen the base
expression, extraction code, or initializers. Base selection is therefore both
a correctness constraint and a source-cost search.

## Boundary lanes and extraction

Shifts also encode boundary behavior. In the expressions below, let `P` hold
the mathematical power \(B^k\); C#'s `^` operator is XOR, not exponentiation.

- `D*P` introduces `k` zero lanes below the shifted vector;
- `D/P` discards the lowest `k` lanes;
- `(D/P)%B` extracts lane `k` when all lanes are nonnegative and isolated;
- `D%P` retains the lowest `k` lanes as one packed prefix.

Discarding a lane is correct only when the corresponding transition should
leave the modeled state space. In the example, dividing for `)` drops balance
zero contributions, which represent invalid negative balances. If an algorithm
instead needs to wrap, clamp, report, or later restore those values, division is
not the required boundary operation.

You can reserve guard lanes between live lanes when a transition needs temporary
growth. Guard lanes reduce accidental coupling but make shifts and extraction
more expensive, so measure them against simply choosing a larger base.

## Simultaneous transition patterns

The representation is a candidate when the same sparse transition applies to
many lanes. Useful shapes include:

- **retain plus shift:** `D+D*P` for \(P=B^k\), as in choosing or skipping an item;
- **two-sided neighbors:** contributions from `i-1` and `i+1`, when boundary
  loss and temporary growth have proved bounds;
- **sparse convolution:** multiply by a short polynomial in `B` to apply the
  same local stencil across the vector;
- **several independent counters:** place counters in separated lanes when all
  receive compatible additions or shifts;
- **bit lanes:** use powers of two and bitwise operations when the transition is
  Boolean and carries are deliberately suppressed rather than counted.

These are construction patterns, not measured wins on this page. In particular,
generating-function multiplication, subset-sum reachability, and path-count
convolutions require complete-source comparisons before promotion. Their
mathematical fit does not pay the `BigInteger` type, base, initialization, and
decoder costs automatically.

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
- Multiplication by a value other than a power of `B` mixes lanes. That is a
  useful convolution only when the mixed coefficients and their bounds are the
  intended transition.
- Division truncates; discarded low lanes must truly be invalid transitions.
- A modulus applied to the whole `BigInteger` is not automatically a modulus
  applied independently to every lane.
- The `System.Numerics` qualification or import is part of source cost.
- The judge's runtime and memory limit still bound the practical integer size.

Signed lanes need a separate encoding. Ordinary negative coefficients borrow
from higher positional digits, so `%B` and `/B` no longer expose independent
signed values. Possible repairs—biasing every lane, reserving a sign field, or
using separate positive and negative accumulators—add state and must be counted
at full scope.

### Smallest carry counterexample

Let `B=10` and encode two lanes with values nine: `D=99`. The transition
`D+D*B` has formal coefficients `[9,18,9]`, but the integer result is `1089`.
Calling the result `T`, extracting its middle lane with `(T/10)%10` returns
`8`, not `18`; the missing ten carried into the next lane. The polynomial
identity still holds, but the individual base-10 digits no longer equal the
modeled coefficients.

This is why testing only the final lane can hide an invalid representation. A
verification harness should compare every live lane or compare the complete
observable result over a domain that reaches the maximum intermediate values.

## Complete-source break-even

The packed form pays fixed costs for:

- `BigInteger` access through a qualification, import, alias, or inferred value;
- a base and possibly its powers;
- conversion of initial state into the carrier;
- extraction and conversion of the result;
- any masks or guard lanes needed to preserve independence.

It saves repeated costs from:

- the array or collection declaration;
- indexed loops over the state vector;
- direction-sensitive iteration that prevents in-place reuse;
- repeated bounds checks and index arithmetic;
- materialization between transitions.

Compare complete implementations under one measurement profile. A packed
transition can be dramatically shorter in isolation and still lose when only
two or three lanes are needed, when the result requires many separate lane
reads, or when an existing array is already required elsewhere.

## Search procedure

1. Write the scalar lane transition independently of C# syntax.
2. Identify whether it is a sparse shift/add or convolution shared by all lanes.
3. Bound every intermediate coefficient and choose candidate bases.
4. Decide how underflow and overflow lanes should behave.
5. Construct the complete carrier, transition, and result extraction.
6. Compare against arrays, bitsets, scalar recurrence state, and direct formulas.
7. Differentially test all lanes on an exhausted finite domain when feasible;
   otherwise use boundary partitions and deterministic randomized cases.
8. Recount after aliases, imports, casts, and output adaptation are included.

## Why this differs from ordinary packing

Ordinary packing stores values and pays a decoder for each access. Digit-vector
DP keeps the representation packed throughout the computation. One arithmetic
operation replaces an entire loop over the stored fields, so the benefit can
grow with both data size and algorithmic complexity.

It also differs from arbitrary-precision arithmetic used merely to avoid
overflow. Here the positional representation is part of the algorithm: changing
`B`, allowing a carry, or extracting the wrong lane changes the modeled state
even though the `BigInteger` calculation itself remains perfectly valid.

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

That evidence covers the parenthesis transition shown above. The generalized
convolution, guard-lane, and generating-function routes are derived search
patterns, not independently measured wins; each needs its own complete-source
comparison and lane-bound proof.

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
