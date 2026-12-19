# Count events through a conservation law

> **Level:** Expert · **Applicability:** Fixed-Effect Events · **Risk:** Domain Sensitive · **Obscurity:** Obscure

An algorithm may simulate many local events even though every event changes one
global quantity by the same amount. In that case, the difference between the
initial and final quantity can reveal the event count directly.

## Recognition signal

Look for:

- a local action that preserves most of the state;
- a potential, checksum, mass, parity, or weighted sum;
- every counted event changing that potential by a fixed nonzero amount;
- a final state that is already cheap to compute;
- runtime being irrelevant but source needed for simulation being expensive.

The key question is not “how do I detect each event?” but “what does one event
always do to a global invariant?”

## Baseline: simulate decimal carries

For non-negative `int` values whose sum does not overflow, this recursive
function processes one decimal column at a time.

```csharp
int f(int a,int b,int c=0)=>a+b>0?(a%10+b%10+c>9?1:0)+f(a/10,b/10,(a%10+b%10+c)/10):0;
```

## Transformation: compare digit sums

A carry subtracts ten from one output digit and adds one to the next column.
It therefore reduces the total decimal digit sum by exactly nine.

If `s(n)` is the decimal digit sum, the carry count is:

```text
(s(a) + s(b) - s(a+b)) / 9
```

## Golfed variant

```csharp
int s(int n)=>n>0?n%10+s(n/10):0;int f(int a,int b)=>(s(a)+s(b)-s(a+b))/9;
```

The helper is paid once and replaces carry state, column alignment, and the
per-column event test.

## Generalization to another base

In base `B`, one carry replaces `B` units in one position with one unit in the
next. The base-`B` digit sum decreases by `B-1`:

```text
carryCount = (sB(a) + sB(b) - sB(a+b)) / (B-1)
```

This identity counts carries; it does not locate them. It extends cleanly to
two non-negative addends. More addends, signed representations, overflow, or
nonstandard carry rules require a new proof.

## Other potential functions to search

- inversion count when an operation swaps adjacent out-of-order elements;
- total balance when transitions add or remove a fixed contribution;
- parity when only the odd/even number of events matters;
- popcount or digit sum under arithmetic transformations;
- weighted coordinate sums under local moves;
- Euler-characteristic-like quantities for merge/split operations.

The potential need not be preserved. It is useful when its change per counted
event is predictable and no uncounted operation produces the same change.

## Proof checklist

1. Define the potential before and after the computation.
2. Prove the exact delta caused by one counted event.
3. Prove that every potential change comes from such an event.
4. Bound arithmetic so overflow cannot alter the potential.
5. Establish divisibility of the final difference by the event delta.
6. Decide whether only the count or also event positions are required.

## Counterexamples

- Saturating or checked arithmetic can break the digit-sum identity through
  overflow behavior.
- Borrowing in subtraction changes the sign and interpretation of the delta.
- If events have different weights, one scalar potential may not identify
  their count.
- A checksum congruence alone may determine the answer only modulo a number;
  an independent bound is then required to recover the exact value.

## Combination routes

- Use a modular inverse when division by the fixed delta is textually costly
  and the answer is known to lie in one residue range.
- Search a modulus larger than the maximum answer so a congruence determines
  the exact result.
- Let a generated or packed representation supply the final-state potential.
- Combine with [bounded state](../foundations/bounded-state-recurrences.md) when the potential
  still needs a small recurrence.

## Provenance

The go/codegolf “Addition by hand” benchmark highlights the decimal digit-sum
identity and a further Python solution that replaces subtraction and division
with modular arithmetic. The C# functions here were constructed independently
for this encyclopedia and use a smaller bounded integer profile.

## Verification

Both functions were compiled with .NET SDK 10.0.400 and C# 14. They were
compared for all one million pairs `0 <= a,b < 1000`. The declared domain also
requires `a+b` to remain in `int` range.
The exact measured snippets are also registered in the central
[verification registry](../../verification/cases.json) for repeatable
compilation, measurement, and differential execution. Its current harness
reproduces that full million-pair domain and compares the two functions' output
exactly rather than sampling it.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Column simulation | two functions including optional carry state | 86 | 86 |
| Digit-sum invariant | two functions including shared helper | 74 | 74 |
| Saving | | 12 | 12 |

## Entry metadata

- **Entry title:** Count events through a conservation law
- **Status:** `tested`
- **Problem signatures:** `event-count`, `fixed-delta`, `simulation`
- **Categories:** `obscure`, `algorithmic-transformations`, `arithmetic-and-numerics`
- **Mechanisms:** `invariant`, `potential-function`, `conservation-law`
- **Minimum C#:** 3.0
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Algorithm replacing
- **Sources:**
  - <https://bjin.github.io/go-codegolf-benchmark/#why/finding-a-different-approach>
  - <https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/02.json>
