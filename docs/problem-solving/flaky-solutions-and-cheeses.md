# Flaky solutions and cheeses

[C# Caddie](../../README.md) · [Problem signatures](problem-signatures.md)

Caddie supports an explicitly requested acceptance-search objective: obtain a
successful complete judge run while recording failures on other runs. Retain
the exact source privately for reproducibility, but publish only its score,
aggregate results, failure class, and a non-reconstructable mechanism summary
when the candidate is private or currently competitive.
Universal correctness and one successful submission are distinct objectives.

## Working vocabulary

These are working definitions for this repository, not universal platform rules.

| Term | Meaning | Example |
|---|---|---|
| Flaky solution | Outcome varies across allowed inputs or execution conditions; some complete runs pass and others fail | omit a rare boundary case that random tests sometimes miss |
| Cheese | Exploit a task, generator, judge, or runtime property to remove source | use a fixed generator bound to eliminate general parsing |
| Deterministic cheese | The shortcut always works within the identified environment or domain | a fixed finite mapping covers every generated input |
| Probabilistic cheese | The shortcut needs favorable sampling or execution | assume a random input lacks an expensive exceptional case |
| Compiler-dependent technique | Depends on a specific accepted compiler behavior | the documented `void is GC` predicate |

A cheese need not be flaky. Conversely, an ordinary bug can produce flaky
acceptance without providing a useful shortening idea. Record the bytes saved
and the mechanism that makes the candidate worth investigating.

## Choose the objective explicitly

Keep the last correct Baseline and retain shorter speculative variants alongside
it. In acceptance-search mode, a known counterexample does not automatically
disqualify a candidate: it identifies the condition under which that candidate
loses. Measure how often a complete judge-like run encounters that condition.

The result report should lead with the shortest useful candidate for the chosen
objective, its exact score, and its observed pass count. Include the reliable
alternative and its cost when available. Do not silently replace a user's
acceptance-search objective with a requirement that every run pass.

Inspect the target platform's actual rules and persistence behavior before
claiming a one-time pass is sufficient. A passing run, a saved score, and a score
that survives later rejudging are separate observations. This guide makes no
general claim that every platform permits every cheese or retains every pass.

## Search opportunities

| Expensive source component | Candidate shortcut | Failure to measure |
|---|---|---|
| a rare boundary branch | omit or merge it | runs containing that boundary |
| general parsing | assume the generator's common width or separators | other valid encodings |
| full search or exact arithmetic | bound the search or use a shorter approximation | missed witnesses, collisions, rounding boundaries |
| tie handling or ordering | assume uniqueness or a favorable order | ties or shuffled inputs |
| broad input domain | cover only a frequent subset with a small lookup | inputs outside that subset |
| output adaptation | exploit documented comparison behavior | exact comparison, changed whitespace handling |
| portability scaffolding | depend on the pinned runtime/compiler | another version or configuration |

Distinguish a written task guarantee from a generator invariant and from a
property merely observed in a few samples. The latter is a hypothesis until
measured. Include fixed tests: a permanently failing fixed case makes the
full-run success probability zero, however favorable the random cases look.

## Where the byte savings come from

Count the exact source component removed and any added randomness, lookup
decoder, imports, or output adaptation. Report the resulting complete-source
difference separately from measured acceptance results.

For example, consider this deliberately constructed function comparison.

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
function comparison.

If the same judge always includes `-1`, the chance becomes zero. If the task
instead guarantees positive input, the same shortening is fully correct rather
than flaky. Classification depends on the contract and sampling, not syntax.

## Measure complete runs, not individual cases

Let `p` be the probability that the entire submission passes once. With
independent attempts under an unchanged distribution:

```text
P(at least one pass in r attempts) = 1-(1-p)^r
expected attempts until first pass = 1/p, for p>0
```

For `p=0.2`, the expected count is five attempts, but five attempts are not a
guarantee. The chance of at least one pass is 67.23% after five attempts,
89.26% after ten, and 95.60% after fourteen. These are derived probabilities,
not measurements of a real submission.

Per-case accuracy is a different quantity. If a candidate independently passes
each of 100 cases with probability `q=0.99`, its full-run probability is only
`q^100`, approximately 36.60%. At `q=0.2`, it is approximately `1.27e-70`.
Real generator cases can be correlated, so measure whole batches directly
instead of assuming the product model applies.

Retries help only if something relevant changes. Running the same deterministic
program on the same failing batch again does not create another chance. Record
whether variability comes from generated input, input ordering, program
randomness, or runtime behavior. Correlated seeds and cached tests invalidate
the simple independent-attempt calculation.

## Consecutive passes and later challenges

An acceptance-search objective depends on what constitutes acceptance. If a
judge requires `k` independent complete passes in succession, one such block
succeeds with probability `p^k`. At `p=0.2`, five consecutive passes have
probability `0.00032` (0.032%). The earlier `1-(1-p)^r` formula applies to
at least one individual pass, not to this stronger requirement.

Repeated checking also has limits. A genuinely 99%-reliable full-run candidate
passes a 100-run independent audit with probability `0.99^100`, about 36.60%.
Thus a clean audit is evidence, not proof of correctness. A targeted permanent
counterexample can reject a deterministic flaw much more efficiently than
additional random sampling.

These are hypothetical judge designs, not claims that code.golf currently
requires consecutive passes or provides a particular challenge feature.
Community proposals and deployed rules must be tracked separately. Nor does an
individual participant's preferred threshold establish community consensus.

## Preserve the complete failure context

A failure need not belong to one argument in isolation. It may depend on that
argument's position, preceding arguments, state retained across cases, or the
number of arguments in a process. Preserve the complete ordered batch before
minimizing it. Delete or reorder arguments only while checking that the failure
still reproduces; a single-case reduction can accidentally remove the cause.

Record relevant environment state as well: runtime version, culture, date/time,
random seed, and resource limits. A time-dependent candidate can pass today and
fail later on identical inputs. Replaying a saved batch alone will not detect
every environmental dependency.

Separate wrong answers and deterministic exceptions from resource failures.
A timeout caused by a busy machine is different evidence from a reproducible
wrong result. Record both; follow the actual judge's timeout policy when
estimating acceptance. Do not silently exempt timeouts because a proposed audit
scheme might do so.

Floating-point boundary failures deserve their own diagnosis. An apparently
rare error may reflect representational precision rather than deliberate
randomness. Capture the first failing value, numeric type, rounding operation,
and the cost of a fix. Neither rarity nor an AI-generated probability estimate
establishes a reliable pass rate without a specified input distribution.

## Experiment workflow

1. Freeze the exact candidate source and count its complete submission bytes.
2. Record the omitted behavior and the expected source saving.
3. Reproduce the full judge structure: fixed cases, random cases, shuffles,
   multiple process invocations, comparison rules, and time limits.
4. Choose a trial budget before measuring. Keep every failure as well as every
   success; report `passes / total complete runs`.
5. Preserve seeds or failing input batches so failures can be reproduced.
6. Minimize at least one counterexample and classify the failure: wrong answer,
   exception, timeout, or compiler rejection.
7. After tuning on one sample set, estimate the final candidate on fresh trials.
   Trying many candidates and reporting only the luckiest training result
   overstates the evidence.
8. Record online acceptance separately from local estimates. Keep dated evidence
   of the source, score, and any later rejudge result.

Perform bulk probability experiments locally. A low estimated pass rate is not
an instruction to automate unbounded online submissions; platform load and
submission limits are separate constraints on an attempt budget.

`20/100` is an observed rate of 20%, not proof that the underlying probability
is exactly 20%. `1/1` is one success and offers little information about
reliability. A report that stops on the first success should disclose that
stopping rule and the total attempts; use a fixed trial budget for a more useful
rate estimate.

## Candidate record

| Field | Record |
|---|---|
| Objective | universal correctness, deterministic cheese, or acceptance search |
| Source and score | private immutable source record; public characters and UTF-8 bytes |
| Baseline | correct alternative and its measured score |
| Shortcut | which work disappears and why this may pass |
| Dependency | task guarantee, pinned generator, judge, compiler, or hypothesis |
| Sampling | generator revision, seed policy, cases and processes per run |
| Result | passed runs / attempted runs, trial budget, stopping rule |
| Failure | minimal known input or execution condition |
| Acceptance | local only, online pass, saved score, or rejudge observation |
| Evidence | measured, source-backed, reported, or derived |

## Redacted case study: approximate edit distance

A contributor supplied a private C# Levenshtein candidate and its experiment
record. The source, constants, fixed cases, and reconstruction details are
intentionally excluded because the candidate was reported as the contributor's
current first-place leaderboard entry.

The candidate replaces exact edit-distance dynamic programming with a shorter
single-global-shift approximation. The supplied generator model draws complete
judge batches from a fixed 225-word ASCII vocabulary. This makes all 50,625
ordered word pairs exhaustible while still requiring batch-level measurement.

The supplied report contains these results:

| Observation | Evidence |
|---|---|
| candidate size: 150 characters and 150 UTF-8 bytes | measured in the supplied report; not independently recounted here |
| pair-level matches: 46,319 / 50,625 | measured in the supplied report |
| complete-batch passes: 1,864 / 100,000 | measured in the supplied report |
| complete-batch observed rate: 1.864% | derived exactly from the preceding counts |
| at least one online accepted run | reported by the contributor; not independently verified here |

The case establishes three separate quantities: pair-level agreement,
judge-shaped batch acceptance, and an online acceptance observation. None of
them proves universal correctness. It also demonstrates a decisive rejection
test: a shorter approximation variant recorded zero passes in 100,000 batches
because one fixed case always failed. Random-case accuracy cannot overcome a
permanent fixed counterexample.

**Provenance:** private contributor case report reviewed on 2026-12-16. Only
the aggregate evidence and approved high-level mechanism are published.

## Relationship to the equivalence registry

The central [verification registry](../../verification/README.md) compares
Baseline and Golfed behavior exactly. Keep that contract intact. A deliberately
flaky candidate should have an experiment record with all successes and failures;
do not make CI randomly pass, suppress failures, or retain only passing seeds
to pretend the candidate is equivalent.

A compiler build can be marked `compiled` and a probabilistic experiment can be
marked `tested`, while still explicitly identifying the candidate as flaky.
Evidence status is not a correctness guarantee. See the
[status model](../reference/status-model.md).

## Existing anchors

- [`void` predicates](../techniques/advanced-and-obscure/void-calls-as-false-predicates.md)
  illustrate a compiler dependency, not inherently a random failure.
- [Exception termination](../techniques/advanced-and-obscure/exception-terminated-iteration.md)
  depends on what a judge observes after output.
- [Equivalent-output search](patterns/equivalent-output-search.md) uses genuinely
  accepted output freedom and can remain correct for every permitted input.

## Research observations

The following public evidence was reviewed on 2026-12-15. It demonstrates
practical opportunities and limits, without claiming a measured flaky C# record.

- **A reported one-byte cheese win:** code.golf issue #2691 reports a
  JavaScript Proximity Grid workaround at 125 bytes versus a 126-byte solution
  described by the reporter as legitimate. The report says the workaround
  depended on build-specific runtime data and needed resubmission after runtime
  changes. These sizes are reported evidence; the source was not published in
  the issue and was not independently reproduced here.
  [Issue #2691](https://github.com/code-golf/code-golf/issues/2691)
- **The platform can remove the opportunity:** the linked fix removed JavaScript
  file-I/O functions and was merged on July 13, 2026. The issue's proposed
  workload increase was not the title or mechanism of the merged fix. This
  supports recording environmental dependencies and dates rather than assuming
  a successful cheese remains available.
  [Merged PR #2692](https://github.com/code-golf/code-golf/pull/2692)
- **A pass is not necessarily a saved score:** code.golf's About page states
  that unauthenticated submissions are executed and checked but are not saved
  to the leaderboard. Online success and score persistence are distinct even
  before considering future test changes.
  [code.golf About](https://code.golf/about)

The private workaround was not reproduced. The C# example above establishes
a seven-byte source shortening, with no measured leaderboard acceptance rate.

## Guide metadata

- **Status:** Methodology; source lengths measured, probability examples derived, external byte saving reported
- **Scope:** Complete-program acceptance experiments
- **Provenance:** Requested acceptance-search workflow for C# Caddie; independently written explanations
- **Last reviewed:** 2026-12-16
- **Limits:** No platform-wide permission, persistent score, or global optimum is asserted
