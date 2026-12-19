# Extreme-technique research program

The advanced research target is not ordinary minification. It is the discovery of conditionally correct programs whose structure would be unacceptable in production but whose UTF-8 source is shorter for a precisely declared challenge domain.

## Evidence boundary

As of 2026-11-25, code.golf states that other golfers' solution source is not visible. Its leaderboards establish achievable scores, but they cannot establish which technique produced a score. Do not reverse-engineer or claim access to hidden submissions.

Usable evidence sources are:

- public Code Golf Stack Exchange answers and their revision histories;
- solutions and explanations voluntarily published by their authors;
- author repositories with compatible access and clear provenance;
- interviews or contributed examples with explicit attribution preferences;
- the C# specification and official .NET API documentation;
- independently synthesized expressions verified against a declared domain.

The current code.golf environment reports C# 15 on .NET 11, while this repository's checked reference environment is C# 14 on .NET 10. Treat those as separate measurement profiles.

## What research literature contributes

### Conditional superoptimization

Traditional equivalence over every possible input is unnecessarily strong for many golf challenges. Conditionally correct superoptimization searches for a replacement that is equivalent only under explicit input preconditions.

This formalizes common golf moves such as:

- ASCII-only character arithmetic;
- a collision-free hash only over the listed words;
- overflow-dependent arithmetic over a bounded range;
- omitting error handling because invalid inputs are excluded.

### Enumerative and stochastic synthesis

Build a typed grammar of allowed C# expressions, enumerate or mutate candidates, reject those that fail compilation, and compare them over the complete finite domain or a growing counterexample set.

The cost function should be UTF-8 source length, including required casts, imports, declarations, and tables. Runtime cost should have weight zero except for a judge's hard timeout.

Two public competition tools give concrete search operators. `pysearch`
enumerates short expressions and deduplicates them by behavior. `charbrute`
deletes, substitutes, and inserts source characters, biases later mutations
toward positions that previously improved the score, executes each candidate,
and rejects it on the first stored counterexample. These are source-backed
workflow designs; neither establishes a C# saving until the C# grammar,
compiler profile, and complete-source cost are implemented.

A C# port must distinguish checked and unchecked overflow, integer promotions,
floor versus truncating division for negative operands, overload resolution,
and source parentheses. Reusing Python semantics would make the behavior table
unsound.

### Equality saturation

An e-graph can retain many equivalent expressions simultaneously instead of choosing one rewrite order too early. Extract the expression with the lowest C# source cost after applying identities valid for the declared type, overflow context, and input range.

The C# cost model must understand that semantically similar nodes have different textual costs:

- precedence can remove or require parentheses;
- keyword types such as `int` are cheaper than framework names;
- an alias pays once and saves per use;
- overload resolution can remove casts or create ambiguity;
- ASCII and UTF-8 literal costs differ;
- a helper only wins after its complete break-even point.

### What native superoptimizers can and cannot prove

STOKE searches x86-64 instruction sequences stochastically, Souper searches
LLVM IR replacements, and Alive2 verifies LLVM transformations. They contribute
useful search architecture:

- propose candidates in a restricted intermediate language;
- score them independently from correctness;
- use counterexamples to reject false equivalences;
- separate candidate discovery from a stronger verifier.

Their correctness results do not establish C# source equivalence. C# adds
observable exceptions, checked contexts, overload resolution, allocation,
evaluation order, runtime calls, and source-level costs that are absent or
already lowered in x86 or LLVM IR. A native or LLVM replacement may also be
unspellable as shorter C#.

Roslyn supplies the appropriate parser, binder, type information, and compiler
for emitted C# candidates. It is not by itself an equivalence oracle: a syntax
tree rewrite or successful compilation does not prove equal behavior. Caddie
Synth therefore needs a C# observation model and exhaustive finite-domain or
counterexample-guided verification even when a lower-level optimizer inspired
the candidate.

## Planned search engines

### Finite-domain expression enumerator

Target numeric, Boolean, and character functions over small domains. Grammar:

```text
variables, short literals
+ - * / % & | ^ ~ << >> >>>
comparisons, ?:, casts
selected short framework calls
```

Deduplicate candidates by a contextual observation signature rather than output
values alone. At minimum retain static type, constant-expression status,
precedence class, checked context, and output vector. When effects are legal,
also record exceptions, termination, mutation, and observable I/O. Keep a small
Pareto set when different representatives embed more cheaply in different
parents. This avoids pruning an expression that later removes a cast, binds a
shorter overload, or needs fewer parentheses.

### Hash and table co-synthesizer

Search the decoder and packed table together. Permit collisions when all colliding inputs share an output. Optimize:

```text
decoder bytes + table bytes + adaptation bytes
```

Candidate hash components include length, selected characters, sums, XORs, polynomial recurrences, shifts, masks, and chained moduli.

Search direct retrieval functions before requiring a unique index and table.
When several outputs are accepted, bucket inputs only when their accepted sets
have a common representative; globally coupled witnesses require the full
validator.

### State-machine synthesizer

Represent a loop as transitions over a small tuple of integers and search for:

- destructive counters;
- postfix values that serve both output and transition;
- overflow-driven cycles;
- packed transition tables;
- output embedded in iterator expressions;
- exception or sentinel termination.
- algebraic relabelings that turn a transition table into an affine or modular recurrence;
- coupled initialization and output decoding selected together with the transition.

First minimize states under the declared observation model, then search state
assignments. For a finite machine, verify the encoded transition equation over
every state/input pair, closure, initialization, and decoding. Explore mixed
radix, bit-field, and CRT product states only with explicit reachability and
order constraints.

### Literal and representation search

Given a finite table, compare representations:

- string and `IndexOf`;
- UTF-16 character packing;
- integer bit fields;
- base-N digits;
- polynomial values;
- sparse hashes;
- floating-point or decimal bit containers;
- generated sequences plus corrections.
- positional `BigInteger` digits as independently updated DP lanes.

## Candidate hypotheses requiring experiments

These belong in research before promotion to verified technique pages:

- storing 64 bits in a short `double` literal and decoding them through `BitConverter` after decoder break-even;
- storing 96 useful bits in a `decimal` literal and amortizing `decimal.GetBits`;
- exception filters as simultaneous tests, assignments, and control-flow routing;
- array covariance failures as a deliberately generated exception sentinel;
- user-defined implicit conversions that turn required wrapper types into free computation;
- regex replacement callbacks as stateful scanners when the regex also performs tokenization;
- `Span<T>`, `MemoryMarshal`, or unsafe reinterpretation when a supplied wrapper removes their qualification cost;
- constructor, property, or operator side effects when a challenge already requires the containing type;
- culture-specific parsing or formatting only in a judge profile that fixes the culture.

## Cross-language transfer discipline

Foreign-language golf is a hypothesis source, not evidence that the same spelling
or semantics exists in C#. Translate each idea into a language-neutral mechanism:

- assignment while producing a value;
- side-effect sequencing inside one expression;
- digit-vector or packed-table representation;
- loop fusion and coordinate reconstruction;
- failure-driven termination;
- whole-sequence or regex-based transformation;
- exhaustive search over a finite behavior space.

Then compare every plausible C# carrier at complete scope. Static typing, namespace
cost, eager evaluation, UTF-8 source scoring, and missing truthiness frequently
reverse a win that is obvious in Python, JavaScript, Haskell, or a golfing language.

See [Transfer code-golf ideas into C#](../getting-started/cross-language-transfer.md)
for the working translation matrix and rejection checklist.

## Verification ladder

1. `draft`: plausible mechanism or search target captured.
2. `syntax-reviewed`: grammar and type reasoning inspected.
3. `compiled`: exact snippet accepted by the declared compiler.
4. `tested`: differential tests passed over the declared domain and relevant boundaries.
5. `verified`: semantics, measurements, constraints, primary sources, and provenance reviewed.

Finite domains should be exhausted. Larger domains need property-based tests, boundary partitions, and counterexample-guided refinement. A few example inputs are not proof of equivalence.

## Editorial output

Research should produce three different artifacts:

- atomic mechanisms, such as shift-count masking;
- combination patterns, such as a searched hash feeding a packed lookup;
- redacted mechanism studies that preserve evidence and failure boundaries
  without publishing a complete challenge submission.

Public sources should be linked and credited, but their complete submissions
should not be copied into this repository.

## Additional sources

- [Google Code Golf 2025 first-place writeup](https://www.kaggle.com/competitions/google-code-golf-2025/writeups/cgi)
- [Google Code Golf 2025 second-place writeup](https://www.kaggle.com/competitions/google-code-golf-2025/writeups/solution)
- [`charbrute_generic.py`](https://github.com/jailctf-merger-goog-golf/compression/blob/main/options/charbrute_generic.py)
- [STOKE stochastic x86-64 superoptimizer](https://github.com/StanfordPL/stoke)
- [Souper LLVM IR superoptimizer](https://github.com/google/souper)
- [Alive2 LLVM optimization verifier](https://github.com/AliveToolkit/alive2)
- [Roslyn C# compiler and analysis APIs](https://github.com/dotnet/roslyn)
