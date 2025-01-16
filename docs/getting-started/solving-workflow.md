# A solving workflow

## 1. Write down the contract

Record the input domain, output format, allowed environment, and measurement scope. Guaranteed properties are resources: positivity, fixed lengths, ASCII-only input, or non-empty sequences can remove otherwise necessary checks.

## 2. Find a correct baseline

Start with a solution whose behavior you understand. It need not be production-ready, but its assumptions must be explicit enough to compare later variants.

## 3. Challenge the algorithm

Ask whether the problem can be represented differently:

- Can a loop become a formula?
- Can two passes merge?
- Can a table become arithmetic?
- Can state be reused?
- Can output be streamed instead of stored?

## 4. Reshape control flow

Compare loops, conditional expressions, early exits, recursion, library operations, and calculations in loop headers. Preserve evaluation order and side effects when the contract observes them.

## 5. Exploit C# semantics

Inspect implicit conversions, target typing, operator precedence, prefix/postfix values, method groups, patterns, and available overloads.

## 6. Compress data representation

Compare arrays, strings, packed characters, numeric constants, formulas, and delimited data. Include the decoder cost.

## 7. Combine compatible techniques

Local transformations interact. A reused variable may enable a shorter loop; a changed type may remove one cast but require another. Re-measure the entire declared scope after every combination.

## 8. Attack the assumptions

Try zero, negatives, empty input, maximum values, overflow boundaries, non-ASCII text, side-effecting operands, and alternate cultures when relevant.

## 9. Keep a transformation history

Record the baseline and meaningful intermediate forms. The path explains the reasoning and prevents a final compact answer from hiding the useful ideas.

