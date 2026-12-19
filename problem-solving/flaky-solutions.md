# Flaky solutions

[C# Caddie](../README.md) · [Problem solving](README.md) · [Cheeses](cheeses.md)

A flaky solution deliberately accepts that some complete judge runs pass and
others fail. It is an acceptance-search objective, not a claim of universal
correctness.

Retain the exact source privately for reproducibility. When a candidate is
private or currently competitive, publish only its score, aggregate results,
failure class, and a non-reconstructable mechanism summary.

## Define the objective first

Keep the last correct Baseline and shorter speculative candidates side by side.
A known counterexample does not disqualify an acceptance-search candidate, but
it identifies the condition whose complete-run frequency must be measured.

Record separately:

- local batch passes and failures;
- a successful online execution;
- whether a score was saved;
- whether it survived a later rejudge.

Inspect the target platform's actual rules and persistence behavior before
claiming a one-time pass is sufficient. This page makes no platform-wide claim
that flaky submissions are permitted or retained.

## Where a flaky saving can come from

| Expensive component | Shorter approximation | Failure to measure |
|---|---|---|
| a rare boundary branch | omit or merge it | runs containing that boundary |
| exact arithmetic or full search | use a bounded or approximate method | missed witnesses, collisions, rounding boundaries |
| tie handling or ordering | assume uniqueness or favorable order | ties and shuffled inputs |
| a broad input domain | cover only a frequent subset | inputs outside that subset |
| variable runtime cost | accept occasional timeout | judge timeout policy and machine variation |
| a valid witness occupies a known fraction of candidates | sample candidates, then verify the sampled witness exactly | no witness sampled within the fixed trial budget |

Distinguish a written task guarantee, a generator invariant, and a property
observed in a sample. A fixed failing case makes the full-run pass probability
zero regardless of random-case accuracy.

## Constructed byte-saving example

### Baseline

```csharp
int f(int x)=>x<0?-x:x;
```

### Flaky Golfed variant

```csharp
int f(int x)=>x;
```

The sources contain 23 and 16 ASCII bytes respectively, a seven-byte saving at
function scope. For inputs restricted to `-1` and `1`, the shorter function
fails exactly on `-1`. No platform acceptance rate was measured for this
constructed comparison.

If the same judge always includes `-1`, the pass probability is zero. If the
contract guarantees positive input, the same shortening is fully correct rather
than flaky. Classification depends on contract and sampling, not syntax.

## Measure complete runs

Let `p` be the probability that the entire submission passes once. With
independent attempts under an unchanged distribution:

```text
P(at least one pass in r attempts) = 1-(1-p)^r
expected attempts until first pass = 1/p, for p>0
```

For `p=0.2`, the expected count is five attempts, but five attempts are not a
guarantee. The probability of at least one pass is 67.23% after five attempts,
89.26% after ten, and 95.60% after fourteen.

Per-case accuracy is different. If a candidate independently passes each of
100 cases with probability `q=0.99`, its complete-run probability is `q^100`,
approximately 36.60%. At `q=0.2`, it is approximately `1.27e-70`. Real cases
can be correlated, so reproduce complete judge-shaped batches instead of
assuming this product model applies.

Retries help only when something relevant changes. Repeating the same
deterministic program on the same failing batch creates no new chance. Record
whether variability comes from generated input, ordering, program randomness,
runtime state, or resource timing.

## Sample a witness, then verify it

Random sampling can replace an expensive deterministic search when candidate
density has a proved lower bound and a sampled candidate can be checked exactly.
If more than half of an interval contains the unique dominating value, one
uniform sample finds that value with probability greater than `1/2`. After `k`
independent samples, the false-negative probability is below `2^-k`.

This does not justify returning an unchecked sample. The compact structure is:

```text
sample candidate → verify candidate exactly → repeat at most k times
```

For code golf, the candidate is useful only when sampling plus verification is
shorter than the removed search or data structure. The implementation must
also declare where randomness comes from, whether the runtime seed is
repeatable, and what happens after all `k` trials fail. The density proof is
problem-specific; observing frequent success in examples is not a substitute.

## Consecutive passes and audits

If acceptance requires `k` independent complete passes in succession, one block
succeeds with probability `p^k`. At `p=0.2`, five consecutive passes have
probability `0.00032` (0.032%). The earlier retry formula applies to at least
one individual pass, not this stronger condition.

A 99%-reliable complete-run candidate passes a 100-run independent audit with
probability `0.99^100`, about 36.60%. A clean audit is evidence, not proof. A
targeted permanent counterexample can reject a deterministic flaw more
efficiently than additional random sampling.

These are derived examples, not claims about a currently deployed judge.

## Preserve the complete failure context

A failure may depend on argument order, preceding arguments, state retained
across cases, batch size, culture, date, seed, or resource limits. Preserve the
complete ordered batch before minimizing it. Delete or reorder cases only while
checking that the failure still reproduces.

Separate wrong answers and deterministic exceptions from timeouts and other
resource failures. Floating-point boundaries require the failing value, numeric
type, rounding operation, and cost of a fix; rarity alone does not establish a
pass rate.

## Experiment workflow

1. Freeze the exact candidate and count its complete source.
2. Record the omitted behavior and measured byte saving.
3. Reproduce fixed cases, random cases, shuffles, process boundaries,
   comparison rules, and time limits.
4. Choose a trial budget before measuring and retain every outcome.
5. Preserve seeds or failing batches and minimize at least one counterexample.
6. Classify each failure as wrong answer, exception, timeout, or compiler rejection.
7. Tune on one sample set and evaluate the final candidate on fresh trials.
8. Record online acceptance separately from local estimates.

Perform bulk probability experiments locally. A low pass rate is not an
instruction to automate unbounded online submissions.

`20/100` is an observed rate, not proof that the underlying probability is
exactly 20%. A report that stops on the first success must disclose that rule
and the total attempts.

## Candidate record

| Field | Record |
|---|---|
| Objective | universal correctness, deterministic cheese, or acceptance search |
| Source and score | private immutable source record; public characters and UTF-8 bytes |
| Baseline | correct alternative and its measured score |
| Shortcut | which work disappears and why this may pass |
| Dependency | guarantee, generator, judge, compiler, runtime, or hypothesis |
| Sampling | generator revision, seed policy, cases and processes per run |
| Result | passed runs / attempted runs, budget, and stopping rule |
| Failure | minimal known input or execution condition |
| Acceptance | local only, online pass, saved score, or rejudge observation |
| Evidence | measured, source-backed, reported, or derived |

## Redacted case study: approximate edit distance

A contributor supplied a private C# Levenshtein candidate and its experiment
record. The source, constants, fixed cases, and reconstruction details are
intentionally excluded because the candidate was reported as the contributor's
current first-place leaderboard entry.

The candidate replaces exact edit-distance dynamic programming with a shorter
single-global-shift approximation. The supplied generator model draws batches
from a fixed 225-word ASCII vocabulary, making all 50,625 ordered word pairs
exhaustible while still requiring complete-batch measurement.

| Observation | Evidence |
|---|---|
| candidate size: 150 characters and 150 UTF-8 bytes | measured in the supplied report; not independently recounted here |
| pair-level matches: 46,319 / 50,625 | measured in the supplied report |
| complete-batch passes: 1,864 / 100,000 | measured in the supplied report |
| observed complete-batch rate: 1.864% | derived exactly from the preceding counts |
| at least one online accepted run | reported by the contributor; not independently verified here |

The case separates pair-level agreement, judge-shaped batch acceptance, and an
online observation. None proves universal correctness. A shorter approximation
recorded zero passes in 100,000 batches because one fixed case always failed.

**Provenance:** private contributor case report reviewed on 2026-12-16. Only
aggregate evidence and the approved high-level mechanism are published.

## Relationship to verification

The central [verification registry](../verification/README.md) compares
Baseline and Golfed behavior exactly. Do not make CI randomly pass, suppress
failures, or retain only successful seeds to present a flaky candidate as
equivalent.

A flaky candidate can be marked `compiled` or experimentally `tested` while
still declaring its failure domain. Evidence status is not a correctness
guarantee; see the [status model](../reference/status-model.md).

## Additional sources

- [Kuan Weihong, “A segment tree problem”: sampling a majority candidate and verifying its frequency](https://kuanwh.com/segment)

## Guide metadata

- **Status:** Methodology; constructed source lengths measured and probability examples derived
- **Scope:** Complete-program acceptance experiments
- **Provenance:** Independently written workflow and contributor-approved redacted case report
- **Last reviewed:** 2026-12-19
- **Limits:** No platform-wide permission, persistent score, or global optimum is asserted
