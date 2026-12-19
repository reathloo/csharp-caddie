# Initial concept coverage audit

This audit tracks conceptual coverage of the starting corpus without storing or reproducing supplied planning material.

## Promoted into advanced technique pages

- compound assignment as narrowing conversion and single evaluation;
- primitive generic-math methods for bit and numeric operations;
- modern LINQ operators (`Order`, `Index`, `CountBy`, `AggregateBy`);
- modern language features with structural savings;
- integer bitsets and fixed-width lookup packing;
- tested 2:1 BMP and 3:1 CRT Unicode packing for character-counted source;
- built-in base conversion as an ASCII-safe decompressor for digit output;
- runtime metadata as an implicit table for standardized names;
- algebraic relabeling that replaces a finite transition table;
- `BigInteger` digits used as parallel dynamic-programming lanes;
- inverse string lookups and finite-state encodings;
- complete-program break-even analysis for static imports, type aliases, and cached delegates;
- search-synthesized finite-domain hashes and lookup tables;
- exception-terminated iteration and implicit bounds tests;
- side-effect weaving through Boolean, arithmetic, and loop-header expressions;
- floating sentinels, masked shifts, sign masks, and overflow state machines;
- ASCII low-bit projections for parsing and case folding;
- unsafe pointer walking with terminator-based recursion.
- mixed-type declaration compression and long return-type replacement with `dynamic`;
- expression-local temporaries through property-pattern captures;
- Roslyn's implementation-dependent `voidExpression is GC` bridge for terminal LINQ iteration;
- .NET 10 `LeftJoin` and `Shuffle` as structural operator substitutions.
- tuple literals as left-to-right expression sequencing with a selected result;
- remainder precedence as parenthesis-free subtraction on a bounded integer domain.

## Promoted into algorithmic techniques and combination studies

- finite-domain behavior encoded as a packed truth table;
- bounded recurrence history reduced to fixed scalar state;
- intermediate storage removed through pass fusion and streamed output;
- rectangular nested loops linearized through quotient and remainder;
- periodic symmetric lookup data replaced with a canonical formula;
- regex matching, traversal, and rebuilding documented as a reusable transducer research direction;
- terminal LINQ operators used as loop shells with writable lambda state;
- equivalent-output search that removes unnecessary canonicalization;
- conservation-law counting that replaces event simulation with a potential difference.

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
- state-role fusion across input, working representation, visited state, and output;
- `Span<T>`, `MemoryMarshal`, `BinaryPrimitives`, `CollectionsMarshal`, and unsafe memory reinterpretation;
- custom operators and implicit conversions in an already supplied type environment;
- exception filters, unusual runtime exceptions, constructor side effects, and additional compiler-version quirks;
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

- extend the measured packing break-even points to reusable decoders, alternate alphabets, and repeated multi-stage mappings;
- implement the documentation-first packing-optimizer plan only after its measurement and verification profile is fixed;
- search stable BCL metadata as a dictionary and score recovered bytes per source character;
- test grammar/rewrite compression and short recurrence synthesis against complete C# decoder cost;
- use the dedicated grammar/recurrence experiment contract and keep abstract
  compression results separate from emitted C# wins;
- test seed mining only for multi-witness challenges under a pinned runtime profile;
- synthesize weighted statistics, modular substitutions, and separating witnesses identified by the go/codegolf transfer audit;
- co-synthesize initializer, transition, terminal sentinel, and output decoder rather than optimizing each locally;
- search .NET 10 APIs for short instance/static calls that replace selector pipelines;
- test C# 14 span overload resolution for call-site savings and semantic hazards;
- construct verified multi-stage state-machine and truth-table case studies;
- compare primitive generic-math calls across `int`, `uint`, `long`, `byte`, and `char`;
- investigate primary constructors and `field` in full class-submission profiles;
- verify culture-free and Unicode-aware alternatives only when they remain source-competitive;
- build a finite-domain expression enumerator with a UTF-8-aware C# cost model;
- co-synthesize hash functions and their lookup-table layouts;
- retain contextually distinct representatives by type, constant status,
  precedence, effects, and selected overload rather than value vector alone;
- minimize observable automaton states before state assignment and compare
  mixed-radix, bit-field, and CRT product encodings;
- prototype validator-aware witness and deterministic-seed search separately
  from whole-run flaky experiments;
- extract mechanisms from author explanations without reproducing complete submissions.
- find additional complete-program break-even points for `BigInteger` digit
  vectors and regex state machines beyond the tested anchors;
- compare transferable mechanisms from array, functional, dynamic, and golfing languages without assuming their syntax or truthiness model;
- search for more operator substitutions where a higher-precedence operator encodes a
  lower-precedence operation on a proven finite domain.
