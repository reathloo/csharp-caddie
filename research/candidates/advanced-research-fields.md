# Advanced research candidates

These fields are promising, but they are not technique claims until a complete C# example demonstrates a valid source-length benefit.

## Compiler and language interactions

- overload resolution that selects a shorter call shape;
- generic inference that removes type arguments or casts;
- target typing across lambdas, conditionals, collection expressions, and `new`;
- lexical edge cases and minimal token boundaries;
- interactions between tuple sequencing, pattern variables, and expression-local temporaries;
- interactions among checked contexts, constant evaluation, and numeric promotion.
- custom operators and implicit conversions when a challenge already supplies a useful type;
- constructor side effects replacing a separate method call in an already required type.
- compiler-version changes to legacy `voidExpression is Type` behavior.

## Data representation

- `BigInteger` as a packed lookup table;
- collision-free modular or hash-based table replacement;
- base-N encoding with a short decoder;
- UTF-16 and UTF-8 packing break-even points;
- difference, run-length, prefix, and polynomial encoding;
- reuse of existing constants as table seeds.
- grammar-based compression and repeated-pair rewrite systems;
- short recurrence discovery with sparse corrections;

## Library substitution

- regular expressions as complete text algorithms;
- `BitOperations` versus manual bit logic;
- numeric formatting as control-flow replacement;
- spans, memory reinterpretation, and binary primitives;
- APIs whose overloads accept a shorter existing representation.
- stable runtime metadata and formatting tables as implicit dictionaries;
- exception and throw expressions as value/control-flow boundaries;
- complete-source wins for .NET 10 `LeftJoin`, `RightJoin`, and `Shuffle` beyond the verified atomic comparisons.

## Algorithm discovery

- closed forms replacing iteration;
- state reuse across phases;
- loop fusion under precisely characterized effect ordering;
- streamed output replacing stored intermediate results;
- symmetry and modular cycles replacing lookup data;
- transformations that unlock several later local savings.
- search over equivalent accepted outputs, labels, orientations, and witnesses.
- bounded arithmetic identities chosen for precedence, not merely local token count.

## Environment-sensitive techniques

- challenge-platform wrappers and implicit imports;
- interactive C# execution;
- unsafe compilation options;
- compiler-version quirks and bugs;
- project-file features whose cost may or may not be counted.
- seeded runtime generators, only with a pinned implementation and validator.

## Cross-language transfers still requiring C# wins

- `BigInteger` digit vectors and generating-function arithmetic;
- regex callbacks that combine tokenization, state, and replacement;
- source packing in an environment that already supplies compilation or evaluation;
- lazy-list or generator termination translated into accepted C# failure behavior;
- vectorized array-language formulations whose closest C# carrier may be LINQ,
  spans, or packed arithmetic;
- parser-combinator and pattern-matching idioms that eliminate several C# phases,
  rather than merely changing syntax.

