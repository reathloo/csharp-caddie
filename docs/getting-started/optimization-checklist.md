# Optimization checklist

## Contract

- [ ] Declare expression, statement, function, or program scope.
- [ ] Record the input and output domain.
- [ ] Record compiler, runtime, imports, and platform helpers.
- [ ] Decide whether exceptions, side effects, and evaluation order matter.

## Tokens and declarations

- [ ] Remove optional whitespace and braces.
- [ ] Shorten identifiers where their declarations are counted.
- [ ] Compare explicit types with `var`.
- [ ] Combine same-type declarations.
- [ ] Reuse values and assignment results.
- [ ] Compare aliases or static imports only across the complete scope.

## Control flow

- [ ] Compare `for`, `while`, `do`, `foreach`, recursion, and library operations.
- [ ] Test prefix and postfix increments in conditions.
- [ ] Move safe work into a `for` initializer or iterator.
- [ ] Compare `if`/`else` with `?:` or a switch expression.
- [ ] Merge passes only when reordered side effects remain valid.

## Arithmetic and data

- [ ] Use guaranteed ranges to simplify comparisons.
- [ ] Check bit identities and overflow behavior.
- [ ] Compare decimal, hexadecimal, character, and calculated constants.
- [ ] Replace tables with formulas where the decoder is shorter.
- [ ] Compare arrays with strings, delimiters, or packed values.

## C# and .NET

- [ ] Check target typing and type inference.
- [ ] Use method groups when a lambda only forwards its argument.
- [ ] Compare LINQ/BCL calls with manual loops over the complete scope.
- [ ] Use operator precedence to remove only redundant parentheses.
- [ ] Record language/runtime version requirements.

## Validation

- [ ] Recount exact characters and UTF-8 bytes.
- [ ] Test relevant boundaries and counterexamples.
- [ ] State every new constraint.
- [ ] Reject a locally shorter form if the complete measured scope grows.

