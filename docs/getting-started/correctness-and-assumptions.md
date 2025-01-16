# Correctness and assumptions

Code golf removes guarantees until only the guarantees required by the challenge remain. That makes assumptions part of the solution rather than incidental comments.

## Common assumption classes

- **Range:** non-negative integers may permit `x>0` where the original used `x!=0`.
- **Type:** `char` arithmetic depends on UTF-16 code units; it is not general Unicode scalar processing.
- **Side effects:** `&` evaluates both Boolean operands while `&&` may skip the second.
- **Overflow:** arithmetic identities can fail or throw in checked contexts.
- **Shape:** `s[^1]` assumes a non-empty indexable value.
- **Culture:** parsing and formatting can vary with the current culture.
- **Environment:** implicit usings or a function wrapper can change the counted source.

## A useful entry must show failure

A counterexample teaches more than a vague warning. If `x&7` is presented as a replacement for `x%8`, show that the equivalence is restricted and explain a value for which signed remainder semantics differ.

## Shorter is conditional

Avoid “always shorter.” Prefer statements such as:

> In the shown ASCII statement, the variant saves two UTF-8 bytes when `a` is already declared and the expression result is unused.

This wording is longer than the code because the constraints are the knowledge being preserved.

