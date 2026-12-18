# Tooling program

[C# Caddie](../README.md) · [Research](README.md) · [Roadmap](../ROADMAP.md)

This program turns repeated golf work into finished, independently useful
tools. It records accepted directions without presenting unimplemented commands
as available features.

## Shared foundation

The existing verifier already measures Unicode code points and UTF-8 bytes,
compiles isolated candidates, and compares observable execution. Future tools
should reuse that evidence core rather than build incompatible counters and
runners.

Every generated candidate record should contain:

- exact complete source;
- characters and UTF-8 bytes;
- compiler, language, runtime, wrapper, and imports;
- search grammar, bounds, and random seed where applicable;
- assumptions and failure boundary;
- compilation and behavioral evidence;
- provenance without publishing current challenge solutions.

## Accepted tool directions

### Caddie CLI

Expose the existing measurement and verification capabilities through a compact
interface for count, compare, and verify. It must distinguish code points from
UTF-16 code units, expose BOM/line-ending hazards, and compare complete
submission scope.

**Finish gate:** documented stable commands, machine-readable output, fixtures
for ASCII and supplementary Unicode, and the existing registry checks routed
through the same measurement implementation.

### Caddie Pack

Generate complete C# carrier/decoder candidates for fixed text and data. Search
raw literals, escaping forms, bit fields, Unicode carriers, base conversion,
delta/RLE/dictionaries, formulas, grammars, recurrences, and runtime oracles.
Return a character/byte Pareto frontier and allow “do not pack” to win.

The objective is always:

```text
carrier + decoder + imports + declarations + use-site adaptation
```

**Finish gate:** several pure codecs, lexical validation, compilation,
round-trip tests, full-source scoring, and a reproducible report. See the
[packing optimizer](packing-optimizer.md).

### Flaky Lab

Run partial-success candidates as complete judge-style experiments. An
experiment declares candidate, oracle or validator, generator, input batching,
process isolation, timeout, seeds, and observation model. Report whole-run pass
counts, fixed failures, uncertainty, retained counterexamples, and a fresh
holdout run.

It must not infer whole-run probability from independent per-case accuracy when
the cases or state are coupled. It should distinguish deterministic cheeses,
fixed bugs, seeded candidates, and genuinely stochastic behavior. Submission
automation is outside the initial scope.

**Finish gate:** reproducible experiment files, fresh-process execution,
deterministic replay, counterexample capture/minimization, holdout separation,
and reports that never label sampled behavior as universal equivalence.

### Caddie Synth

Search typed finite-domain C# expressions, direct retrieval functions,
hash/table layouts, and algebraic state encodings. Cost emitted source rather
than AST size and compile every retained candidate.

Behavior pruning must remain context-aware: static type, constant status,
precedence, checked context, conversions, effects, and selected overload can
make value-equivalent expressions non-interchangeable. State search should
minimize observable states before numbering and co-synthesize initialization,
transition, termination, and decoder.

**Finish gate:** declared grammar and bounds, deterministic replay, exhaustive
finite-domain verification, exact C# cost, retained counterexamples, and at
least one independently constructed complete-source win. See the
[extreme-technique program](extreme-technique-program.md).

### Roslyn source search

A later source-aware optimizer may vary parentheses, literal forms, qualification,
target types, overload contexts, and safe syntax-tree rewrites. Roslyn can
identify syntax and selected symbols, but syntax rewriting does not establish
semantic equivalence. Every candidate still needs compilation and behavioral
verification.

**Priority:** after Pack, Flaky Lab, and the first finite-domain Synth slice.

## Delivery order

1. consolidate count, compare, and verify into one reusable evidence core;
2. build a bounded Caddie Pack vertical slice;
3. build Flaky Lab as a complete experiment runner;
4. build finite-domain Caddie Synth, then hash/state extensions;
5. consider broader Roslyn source search only after measured demand.

Each slice must be useful on its own. Empty commands, unverified generated
source, or placeholder reports do not satisfy a milestone.

## Sources

- [code.golf scoring rules](https://code.golf/about)
- [RegPack, a JavaScript source packer whose short runtime evaluation path does not transfer directly to C#](https://github.com/Siorki/RegPack)
- [Roslyn syntax transformations](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/syntax-transformation)
- [Roslyn semantic analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis)
- [FunSearch evaluator requirements](https://doi.org/10.1038/s41586-023-06924-6)

