# A systematic C# code-golf workflow

Code golf is a search problem. Move from a correct, measured baseline toward
shorter representations while preserving the challenge contract.

## The working loop

```text
specify → solve → measure → transform → challenge assumptions → verify → repeat
```

Keep one previous valid candidate. When a combined rewrite fails, this makes the
broken assumption easier to isolate.

> [!TIP]
> Start with the largest structural cost. Algorithm, representation, input, and
> output changes usually save more than punctuation.

## 1. Extract the complete contract

Before writing code, reduce the challenge statement and platform rules to a compact specification:

- **Input:** number of values, types, range, shape, separators, encoding, and guaranteed properties.
- **Output:** exact values, order, formatting, trailing whitespace, line endings, and whether extra output is forbidden.
- **Allowed behavior:** exceptions, undefined or implementation-dependent behavior, time limits, and side effects.
- **Submission form:** expression, function, statement, or whole program; entry-point and wrapper rules.
- **Environment:** compiler/runtime version, imports, referenced libraries, implicit usings, and project settings.
- **Score:** bytes, characters, tokens, or another exact measure; identify source normalization.

Separate stated guarantees from guesses. A leaderboard result, locally successful run, or observed runner quirk is not itself a guarantee unless the challenge or platform makes it one.

## 2. Build a correct baseline

Write the simplest solution whose behavior you can explain. Use descriptive temporary names and explicit steps at this stage. The baseline helps in two ways: it provides a behavioral reference, and it exposes the actual operations that may be removed or represented differently.

Annotate the baseline with the job of each step: parse, validate, transform, update state, emit output. For a sequence problem, identify exactly which state belongs to an iteration and when the next state is computed. For a predicate, write down the full truth table or input domain. For a formatter, list separators and boundary cases.

Then choose a comparison scope. If the challenge takes a complete program, include declarations, imports, input, and output in the count. If it accepts only an expression, do not charge the expression for a wrapper the platform provides—but document that wrapper.

## 3. Establish the score before changing code

Count the exact baseline under the target platform's rules. Record:

| Field | Example value |
|---|---|
| Scope | `program` |
| Language/runtime | C# 14 / .NET 10 |
| Source encoding | UTF-8 without BOM |
| Characters | Unicode scalar values |
| UTF-8 bytes | byte count of the exact encoded source |
| Platform helpers | top-level statements; listed implicit usings |

This avoids false wins caused by counting only the interesting expression or comparing against a baseline with different imports. For ASCII source the two counts normally match. If Unicode appears, measure both independently.

## 4. Find the dominant cost

Do not start by shaving one punctuation mark from a tiny expression. Locate where the complete submission spends its source:

- repeated control-flow scaffolding;
- parsing or formatting;
- declarations and type names;
- repeated constants or lookup data;
- multiple passes over the same input;
- defensive checks excluded by the challenge's guarantees;
- a verbose algorithm that has a shorter mathematical representation.

Ask whether the dominant work is necessary in the same form. Can the algorithm change? Can state be encoded differently? Can a single pass replace two? Can the output be streamed? Can a built-in operation replace a loop? Can a loop be expressed by a recurrence or a closed form? A major representation change often matters more than a shorter spelling of the same operation.

## 5. Search across layers

Explore candidates in a deliberate order. The order is a thinking aid, not a rule that every challenge must follow.

### Algorithm and decomposition

- Reframe the task as counting, mapping, folding, filtering, searching, or generating a sequence.
- Look for invariants, periodicity, symmetry, monotonicity, or a closed form.
- Merge passes or avoid materializing intermediate data.
- See whether a reverse computation, complement, or sentinel removes a special case.
- Compare a direct solution with a precomputed representation when the input domain is small.

### Data representation

- Compare arrays, strings, character codes, packed integers, delimiters, and formulas.
- Consider whether a table can be represented as transitions, ranges, or arithmetic.
- Include the decoder cost: a compact constant is not useful if unpacking it costs more than the table.
- For bit packing, prove bit order, width, sign, and index bounds.

### C# and .NET semantics

- Compare explicit types, `var`, target typing, inferred lambda parameters, and overload resolution.
- Inspect prefix/postfix values, assignment results, operator precedence, and implicit conversions.
- Compare `if`, `?:`, pattern matching, short-circuit operators, loop headers, recursion, and library calls.
- Search the available framework version for a method whose semantics align with the operation. A modern API can be shorter, but its availability and overload must be part of the environment.
- Check whether a lambda can become a method group, or whether a supplied type/import/wrapper removes boilerplate.

### Assumptions and unusual mechanisms

- Try narrowing the solution to the actual guaranteed domain.
- Inspect exception paths, enumeration behavior, numeric wraparound, and evaluation order as possible golf mechanisms—but only if they are valid under the challenge rules.
- Investigate compiler or runtime quirks as environment-specific candidates, not universal C# techniques.
- Ask what a less conventional API or type was designed to do, and whether that behavior can serve a different role with a smaller complete expression.

## 6. Make one conceptual change at a time

When exploring, change one idea at a time and preserve the prior candidate. Otherwise, if a combined rewrite fails, it becomes hard to identify which assumption or semantic detail caused it.

A small candidate log is enough:

| Candidate | Change | Length | Domain/assumption | Result |
|---|---|---:|---|---|
| Baseline | direct loop | measured | full stated domain | reference |
| A | post-decrement loop condition | measured | same domain | valid / invalid |
| B | packed lookup | measured | input bounded to table | valid / invalid |
| A+B | combine both changes | measured again | intersection of assumptions | final comparison |

Record failed variants too when their failure teaches a reusable boundary. “Tried bitwise parity” is not enough; say whether it failed because of negative inputs, overflow, side effects, or simply because the full source became longer.

## 7. Compare complete variants, not local fragments

For each candidate, ask:

- Is the transformation valid for every allowed input?
- Does it preserve output formatting, exception behavior, and observable side effects?
- Did it introduce a declaration, cast, import, decoder, or new project requirement?
- Is the measured scope identical to the baseline?
- Does the candidate depend on a newer language/runtime API or a site-specific prelude?
- Does it save bytes after all those costs are included?

For example, replacing a repeated expression with an alias can shorten each use while increasing the file by the alias declaration. Likewise, replacing a loop with LINQ can remove braces but add a lambda, method name, and intermediate result. Only the whole measured submission decides.

## 8. Check behavior at the boundaries

List the cases most likely to expose a wrong golf. Depending on the task, these often include:

- empty input and the smallest non-empty input;
- zero, one, negative values, and values adjacent to a threshold;
- repeated or unique characters;
- the largest allowed value and arithmetic overflow boundaries;
- supplementary Unicode characters or invalid encodings;
- a culture with different decimal separators;
- side-effecting expressions and repeated property/indexer access;
- final iteration, final separator, and trailing newline behavior.

When a formal or automated verification phase is available, turn these into executable cases and compare candidate output with a reference. In an editorial Phase 1 example, do not imply that compilation or testing happened if it did not: label syntax review, compilation, and behavioral verification distinctly.

## 9. Combine techniques and remeasure

Once individual transformations are understood, combine compatible ones. A type change may enable shorter arithmetic; the new arithmetic may permit a different loop; the loop may change which value can be reused. Combinations are often where local techniques produce a larger structural gain.

After every combination, re-check the contract and recount the complete source. Interactions can invalidate assumptions: a changed evaluation order may duplicate a side effect, a different inferred type may select another overload, or a packed representation may make a decoder necessary.

Use the [combinations index](../combinations/README.md) for examples that document multi-technique transformations and their complete accounting.

## 10. Stop on evidence, not intuition

Keep a candidate only if it is both valid and shorter under the actual score. “Looks shorter,” “uses a clever API,” or “has fewer lines” are not measurements. A candidate may remain interesting even if it loses; record it as a failed idea when the reason is informative.

Before treating a result as final, make sure another reader can recover:

1. the exact source being scored;
2. the contract and environment it relies on;
3. the count and scope;
4. the reasoning for correctness;
5. the boundary where the transformation stops being valid.

That record turns a one-off trick into a reusable technique rather than an unexplained string of tokens.

### Keep evidence classes separate

During a deep solution search, label important claims by how they are known.
This prevents a leaderboard observation or plausible derivation from being
reported as a reproduced result.

| Marker | Evidence class | Appropriate claim |
|---|---|---|
| **M** | measured locally | exact source count, compiler result, test output, or local timing |
| **S** | backed by an identified source | platform rule, generator guarantee, runtime configuration, or API semantics |
| **R** | reported but not reproduced | leaderboard score, another golfer's result, or an external experiment |
| **D** | derived from stated premises | invariant, proof step, bound, or constructed counterexample |

Record the source version and line or section for **S**, the environment and
method for **M**, and the missing reproduction explicitly for **R**. A derived
claim becomes stronger only when its premises are sourced and its conclusion
has been checked against boundary cases. The markers are working notation; a
finished entry may express the same distinctions in prose.

The [Topological Sort autopsy](../combinations/topological-sort-peeling-autopsy.md)
uses all four classes while keeping the reproduced 141-byte program separate
from an uninspected 135-byte leaderboard result.
