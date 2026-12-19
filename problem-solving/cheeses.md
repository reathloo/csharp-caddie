# Cheeses

[C# Caddie](../README.md) · [Problem solving](README.md) · [Flaky solutions](flaky-solutions.md)

A cheese removes source by exploiting a specific challenge, generator, judge,
runtime, or accepted-output property instead of solving a more general problem.
It can be completely deterministic inside its declared environment.

## Working vocabulary

These are repository definitions, not universal platform terminology.

| Term | Meaning |
|---|---|
| Deterministic cheese | always works inside the identified domain or environment |
| Probabilistic cheese | needs favorable sampling or execution conditions |
| Judge exploitation | depends on comparison, persistence, timeout, exit, stderr, or rejudge behavior |
| Generator shortcut | relies on a property of the actual generated domain that is narrower than the visible problem |
| Runtime cheese | depends on a pinned compiler, framework, localization, metadata table, or process environment |

A cheese need not be flaky. Conversely, an ordinary bug can cause flaky
acceptance without removing a meaningful amount of source.

## Search opportunities

| General work in the baseline | Possible shortcut | Evidence required |
|---|---|---|
| general parsing | assume a fixed separator, width, or generator encoding | generator source or exhaustive generated domain |
| broad input support | cover the complete finite judged subset | authoritative domain and exhaustive comparison |
| canonical output construction | emit any validator-accepted representative | validator or comparison source |
| portability scaffolding | depend on one pinned compiler or runtime | exact accepted environment and version |
| explicit data table | reuse stable framework metadata | documented or measured table stability |
| graceful termination | rely on accepted exception or exit behavior | stdout, stderr, exit, and judge policy |
| expensive rare branch | omit it when random batches may miss it | complete-run measurements; classify as probabilistic |

Always distinguish:

1. a written challenge guarantee;
2. an invariant proved from generator or validator source;
3. an environment property measured under a pinned version; and
4. a pattern merely observed in examples.

Only the first three can support a deterministic cheese. The fourth remains a
hypothesis until measured.

## Judge exploitation

Judge behavior is part of the effective contract only when it has been inspected
and dated. Check:

- exact output comparison and accepted alternatives;
- whitespace, order, stderr, exit status, and exception handling;
- fixed cases versus regenerated cases;
- seed reuse, caching, batching, and process lifetime;
- timeouts and resource-failure treatment;
- whether a pass is saved and whether later rejudging can remove it.

A passing execution, a saved leaderboard score, and a score that survives a
future rejudge are separate observations. Do not infer persistence from one
successful run.

## Cost and failure ledger

Count the exact source removed and everything the shortcut introduces:

```text
removed general work
- added lookup, seed, decoder, import, cast, or output adaptation
= complete-source saving
```

Record the smallest condition that invalidates the cheese: a changed generator
bound, additional fixed case, different locale, framework update, stricter exit
checking, or a validator change. Environmental dependencies need a date and
version rather than a statement that they worked locally.

For probabilistic cheeses, use the complete-run experiment method in
[Flaky solutions](flaky-solutions.md). Per-case accuracy is not a substitute for
batch acceptance.

## Evidence record

| Field | Record |
|---|---|
| Shortcut | which general work disappears |
| Dependency | guarantee, generator, validator, judge, compiler, or runtime |
| Source | authoritative page, source revision, or measured environment |
| Complete saving | Baseline and Golfed score at identical scope |
| Failure boundary | smallest known contract or environment change that breaks it |
| Acceptance | local output, online pass, saved score, or rejudge observation |
| Evidence class | measured, source-backed, reported, or derived |

## Related established techniques

- [Equivalent-output search](../techniques/advanced/equivalent-output-search.md) uses genuine
  validator freedom and can remain correct for every permitted input.
- [Runtime metadata as data](../techniques/obscure/runtime-metadata-as-data.md)
  can replace embedded strings under a pinned, stable runtime.
- [`void` calls as false predicates](../techniques/obscure/void-calls-as-false-predicates.md)
  demonstrate compiler dependence rather than random failure.
- [Exception-terminated iteration](../techniques/obscure/exception-terminated-iteration.md)
  requires explicit analysis of observable termination behavior.

## Source-backed observations

The following public evidence was reviewed on 2026-12-15:

- **Reported one-byte cheese:** code.golf issue #2691 reports a JavaScript
  Proximity Grid workaround at 125 bytes versus a 126-byte solution described
  by the reporter as legitimate. It depended on build-specific runtime data and
  required resubmission after runtime changes. The source was not published and
  was not independently reproduced here.
  [Issue #2691](https://github.com/code-golf/code-golf/issues/2691)
- **The platform removed the opportunity:** the corresponding fix removed
  JavaScript file-I/O functions and was merged on July 13, 2026. This supports
  dating environmental dependencies instead of assuming they persist.
  [Merged PR #2692](https://github.com/code-golf/code-golf/pull/2692)
- **A pass is not necessarily saved:** code.golf states that unauthenticated
  submissions are executed and checked but are not stored on the leaderboard.
  [code.golf About](https://code.golf/about)

## Guide metadata

- **Status:** Methodology with reported external evidence
- **Scope:** Contract-, generator-, judge-, and environment-specific shortcuts
- **Provenance:** Independently written definitions and source-backed public observations
- **Last reviewed:** 2026-12-17
- **Limits:** No platform-wide permission, persistent score, or general legality is asserted
