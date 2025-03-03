# Advanced research candidates

These fields are promising, but they are not technique claims until a complete C# example demonstrates a valid source-length benefit.

## Compiler and language interactions

- overload resolution that selects a shorter call shape;
- generic inference that removes type arguments or casts;
- target typing across lambdas, conditionals, collection expressions, and `new`;
- lexical edge cases and minimal token boundaries;
- pattern variables as expression-local temporaries;
- interactions among checked contexts, constant evaluation, and numeric promotion.
- custom operators and implicit conversions when a challenge already supplies a useful type;
- `dynamic` declarations whose reduced static syntax outweighs runtime-binding costs;
- constructor side effects replacing a separate method call in an already required type.

## Data representation

- `BigInteger` as a packed lookup table;
- collision-free modular or hash-based table replacement;
- base-N encoding with a short decoder;
- UTF-16 and UTF-8 packing break-even points;
- difference, run-length, prefix, and polynomial encoding;
- reuse of existing constants as table seeds.

## Library substitution

- regular expressions as complete text algorithms;
- `BitOperations` versus manual bit logic;
- numeric formatting as control-flow replacement;
- spans, memory reinterpretation, and binary primitives;
- APIs whose overloads accept a shorter existing representation.
- exception and throw expressions as value/control-flow boundaries.

## Algorithm discovery

- closed forms replacing iteration;
- state reuse across phases;
- loop fusion under precisely characterized effect ordering;
- streamed output replacing stored intermediate results;
- symmetry and modular cycles replacing lookup data;
- transformations that unlock several later local savings.

## Environment-sensitive techniques

- challenge-platform wrappers and implicit imports;
- interactive C# execution;
- unsafe compilation options;
- compiler-version quirks and bugs;
- project-file features whose cost may or may not be counted.

