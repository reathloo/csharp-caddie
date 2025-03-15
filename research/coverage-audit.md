# Initial concept coverage audit

This audit tracks conceptual coverage of the starting corpus without storing or reproducing supplied planning material.

## Promoted into advanced technique pages

- compound assignment as narrowing conversion and single evaluation;
- primitive generic-math methods for bit and numeric operations;
- modern LINQ operators (`Order`, `Index`, `CountBy`, `AggregateBy`);
- modern language features with structural savings;
- integer bitsets and fixed-width lookup packing;
- inverse string lookups and finite-state encodings;
- complete-program break-even analysis for static imports, type aliases, and cached delegates;
- search-synthesized finite-domain hashes and lookup tables;
- exception-terminated iteration and implicit bounds tests;
- side-effect weaving through Boolean, arithmetic, and loop-header expressions;
- floating sentinels, masked shifts, sign masks, and overflow state machines;
- ASCII low-bit projections for parsing and case folding;
- unsafe pointer walking with terminator-based recursion.

## Covered in foundational technique pages

- declarations, inference, target typing, and collection expressions;
- assignment, prefix/postfix, Boolean operators, and conditional expressions;
- loop headers, empty bodies, loop fusion, and two-dimensional flattening;
- range-dependent arithmetic and common bit identities;
- character arithmetic, Unicode source cost, and escape behavior;
- strings, lookup tables, packing, LINQ, input/output, and formatting;
- lambdas, method groups, recursion, patterns, tokenization, and project configuration;
- common invalid transformations and measurement mistakes.

## Kept as research candidates

These areas need a concrete complete-source win before promotion:

- `BigInteger`, base-N, polynomial, and floating/decimal table packing;
- regular expressions as whole algorithms rather than ordinary text replacement;
- `Span<T>`, `MemoryMarshal`, `BinaryPrimitives`, `CollectionsMarshal`, and unsafe memory reinterpretation;
- custom operators, implicit conversions, and `dynamic` in an already supplied type environment;
- exception filters, unusual runtime exceptions, constructor side effects, and compiler-version quirks;
- source generators, expression trees, reflection, and emitted code;
- de Bruijn-style bit-index mappings versus primitive generic-math APIs.

## Not promoted merely to fill a catalogue

The following familiar APIs may appear in comparisons, but do not deserve standalone advanced pages without a non-obvious shortening result:

- `PadLeft`, `PadRight`, `Trim`, `Replace`, `AddRange`, and `RemoveAt`;
- elementary prime testing and alphabet generation;
- ordinary `Min`, `Max`, `Contains`, and collection mutation;
- basic Regex filtering that is longer than a direct loop or LINQ expression;
- standard control structures already understood by typical C# developers.

## Remaining investigation queue

- determine exact break-even points for packed decoders and repeated multi-stage mappings;
- search .NET 10 APIs for short instance/static calls that replace selector pipelines;
- test C# 14 span overload resolution for call-site savings and semantic hazards;
- construct verified multi-stage state-machine and truth-table case studies;
- compare primitive generic-math calls across `int`, `uint`, `long`, `byte`, and `char`;
- investigate primary constructors and `field` in full class-submission profiles;
- verify culture-free and Unicode-aware alternatives only when they remain source-competitive;
- build a finite-domain expression enumerator with a UTF-8-aware C# cost model;
- co-synthesize hash functions and their lookup-table layouts;
- reconstruct public elite solutions from revision histories without inferring hidden leaderboard source.
