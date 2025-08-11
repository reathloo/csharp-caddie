# Challenge contracts, correctness, and measurement

Code golf is constrained optimization. A submission must satisfy the observable
contract while minimizing the score chosen by the challenge.

Language, compiler, runtime, wrapper, input guarantees, output format, and score
all change which programs are valid.

## At a glance

| Decide | Record |
|---|---|
| Contract | allowed inputs and observable output |
| Environment | C#, .NET, imports, wrapper, and project settings |
| Scope | expression, statement, function, or program |
| Score | exact characters and UTF-8 bytes |
| Equivalence | assumptions and smallest counterexample |

> [!WARNING]
> A locally shorter expression is not a win until both variants use the same
> scope and satisfy the same declared contract.

## Model the challenge before shortening it

Write the task as four questions:

1. **What inputs are permitted?** Record their types, ranges, shapes, encodings, and any guarantees such as “non-empty” or “ASCII only.”
2. **What must be observed?** This may include exact output text, line endings, ordering, standard error, exit status, or behavior for malformed input.
3. **What execution environment is fixed?** Record the C# language version, .NET runtime, referenced assemblies, implicit usings, entry-point convention, and available wrapper.
4. **What source is counted, and in which unit?** Distinguish an expression, a statement, a function, or a complete program; then identify whether scoring uses bytes, characters, or another measure.

These details form the solution's **contract**. A shorter expression that changes behavior outside the contract is not necessarily invalid; a shorter program that fails on an allowed input or violates the output rules is invalid. Keep those two cases separate.

### Input guarantees are optimization resources

General-purpose code often validates conditions that a challenge guarantees. If the input is guaranteed non-negative, a sign check may be unnecessary. If a string is guaranteed non-empty, indexing its last character may be valid without an empty check. If output is accepted regardless of trailing spaces, a simpler formatting strategy may become possible.

Treat each guarantee as an explicit precondition. Do not silently generalize a specialized solution. For example, for non-negative integers, `x%8` and `x&7` agree because both select the lowest three binary bits. For negative integers they do not: in unchecked two's-complement arithmetic, `-1&7` is `7`, while C# remainder gives `-1%8 == -1`. The bitwise form is therefore only a valid replacement when the input domain or the desired result makes the difference irrelevant.

An assumption should answer three things:

- **Source:** where does the guarantee come from: the challenge statement, an input generator, a platform wrapper, or an observed but undocumented behavior?
- **Use:** which check, conversion, or branch does the guarantee allow the solution to omit?
- **Boundary:** what is the smallest counterexample if the guarantee is removed?

This makes the solution reusable without turning a challenge-specific shortcut into a false general rule.

## Define the measurement scope

The same fragment can have very different costs depending on what the scorer includes. CSharp Caddie's reference profiles use four scopes:

| Scope | Counted source | Useful for |
|---|---|---|
| Expression | The expression alone, without surrounding statement punctuation | Comparing equivalent values or predicates |
| Statement | The complete statement, including required punctuation | Comparing assignments, calls, and control statements |
| Function | The callable submission under a stated signature and calling convention | Function-only challenge sites |
| Program | The complete submitted source file | Standard input/output programs |

Always compare variants at the same scope. A shorter expression may require a longer declaration, import, cast, wrapper, or decoder. A function that relies on a platform-supplied signature cannot be compared directly with a standalone program that must declare its own entry point.

### Environment is part of the source cost

For program submissions, record whether the environment supplies:

- top-level statements or a generated `Main` method;
- implicit or global `using` directives;
- additional assemblies, NuGet packages, or aliases;
- input/output helpers or a function wrapper;
- a fixed target framework and compiler version;
- project settings that affect parsing, overflow, nullable behavior, or available APIs.

These conveniences can save visible characters while still being real parts of the execution contract. If an import is supplied by the platform, say so. If the submission must compile as a complete `.cs` file, count the import when required. Do not infer one platform's prelude from another platform's behavior.

## Characters, bytes, and encoding

ASCII source normally uses one UTF-8 byte per character, so a plain ASCII solution has equal character and byte counts. Unicode breaks that equivalence. Under CSharp Caddie's reference convention, **characters** means Unicode scalar values in the exact snippet, while **UTF-8 bytes** means the number of bytes produced by encoding that snippet as UTF-8 without a byte-order mark. A non-ASCII scalar can take two, three, or four UTF-8 bytes.

The runtime type `char` stores one UTF-16 code unit; that is not the same thing as a source character or a Unicode scalar. Supplementary Unicode characters occupy two UTF-16 code units. A golfing technique that indexes strings or performs arithmetic on `char` values must state whether it works on ASCII, UTF-16 code units, or Unicode scalar values.

The project reference program profile uses UTF-8 without BOM and LF line endings. A challenge platform may normalize line endings or count characters differently. For a platform-specific score, follow the platform's rule and identify it as a separate profile. Do not trim whitespace, normalize Unicode, or remove a final newline during measurement unless the scorer does the same.

### Exact comparison procedure

For a trustworthy length claim:

1. Copy the exact baseline and golfed source, including required punctuation and whitespace.
2. Apply only the normalization that the target scorer documents.
3. Count both characters and UTF-8 bytes when the source contains non-ASCII text; otherwise state that the ASCII counts are equal.
4. Record scope and environment next to the numbers.
5. Recount after combining changes. Local savings do not necessarily reduce the whole submission.

The project distinguishes editorial estimates from programmatically measured values. An untested example can still teach a plausible transformation, but it must not present an estimated count as an exact result.

## Correctness under C# semantics

Golfing changes syntax and sometimes the evaluation behavior. Before treating two forms as equivalent, check the details that ordinary prose tends to hide:

- **Evaluation count and order:** `&&` may skip its right operand; `&` evaluates both sides. Replacing one with the other can add side effects or exceptions.
- **Prefix and postfix results:** `i++` yields the old value; `++i` yields the updated value. In `i-->0`, the comparison uses the old value and the decrement occurs as part of evaluating the condition.
- **Type and overload selection:** a shorter literal or cast can select a different overload, change the result type, or invoke user-defined operators.
- **Overflow context:** integral arithmetic may wrap in an unchecked context and throw in a checked context. Algebraic rewrites must preserve the applicable context.
- **Signed arithmetic:** division truncates toward zero, and the sign of the remainder follows C# rules. Bit masks are not interchangeable with modulo for arbitrary negative values.
- **Empty and boundary values:** `s[^1]` requires an indexable non-empty string. A loop's off-by-one behavior often first appears at zero or one iteration.
- **Culture and formatting:** numeric parsing and formatting may depend on the current culture unless the challenge fixes it or uses culture-invariant behavior.
- **Exceptions and termination:** an exception is not a substitute for a normal exit unless the challenge accepts that process behavior and the runner observes it as required.
- **Output side effects:** writing an extra newline, changing output order, or printing diagnostics can invalidate an otherwise correct value.

Consider the familiar replacement `a=a+1` → `a++`. It is equivalent as a statement when the assignment result is unused and the type's increment semantics match the intended operation. It is not a general expression substitution: `a++` returns the old value, while the assignment expression yields the assigned value. Similarly, compound assignment can evaluate a receiver or index only once and may include an implicit conversion; `x+=y` is not universally interchangeable with `x=x+y` for properties, indexers, overloaded operators, or narrow numeric types.

## Golfed code is not a production style guide

Code golf optimizes submission length under a fixed contract. Production code usually gives substantial weight to maintainability, diagnostics, security, performance, portability, and explicit behavior. A golfed answer may intentionally use short names, rely on narrow input guarantees, combine side effects, or exploit a particular runtime version. Those choices can be useful for studying C# semantics and problem representation, but they should not be copied into general software without restoring the guarantees and clarity that software needs.

For this encyclopedia, preserve enough explanation to make each result inspectable: show the contract, comparison scope, savings, assumptions, and failure boundary. Readability is not the score, but it is how another golfer can verify and reuse the idea.
