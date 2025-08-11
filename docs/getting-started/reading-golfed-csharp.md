# Reading golfed C#

A short C# program compresses types, values, overload selection, control flow,
and side effects into the same source. Recover those facts in a fixed order before
judging whether the program is correct.

## Four reading passes

| Pass | Question |
|---|---|
| Tokens | What did the compiler actually parse? |
| Types | Which conversions and overloads were selected? |
| State | In what order do values and side effects change? |
| Contract | Does that behavior cover every permitted input? |

> [!TIP]
> Format and parenthesize a scratch copy, but always return to the untouched
> source for byte counting.

## Start from the exact submitted text

First copy the source exactly as submitted. Preserve every token and punctuation mark. Add line breaks and indentation between existing tokens, but do not insert or remove tokens while analyzing it. This creates a readable display without silently changing the program.

Next identify the enclosing form:

- **Expression:** what value or side effect does the expression produce?
- **Statement:** which expressions execute, and in what order?
- **Lambda or function:** what are the parameter and return types, and how is the callable invoked?
- **Top-level program:** which names come from implicit usings, top-level statements, generated code, or the runner?

The same visible text can mean different things under different wrappers. `WriteLine(s)` may be valid inside a program with `using static System.Console;`, but it is not a built-in C# keyword. `Console.WriteLine(s)` needs `System.Console` to be in scope or qualified. The runner's prelude is part of the explanation.

## Parse tokens before assigning meaning

Do not reason from the visual shape of a one-liner. Split it into tokens, mark declarations, and then apply C# grammar and precedence. Parentheses in a scratch copy can make the parse explicit.

For each expression, write down:

1. the static type of each operand;
2. the operator or overload selected;
3. the result type;
4. whether evaluating it changes state, throws, allocates, or performs I/O;
5. whether the result is used, discarded, or returned.

### Example: the post-decrement condition

```csharp
while(i-->0)F(i);
```

The expression parses as `(i--) > 0`. The comparison uses the old value of `i`; the decrement also happens before the loop body. Starting with `i=3`, the condition checks `3>0` and the body sees `i==2`, then checks `2>0` and the body sees `1`, then checks `1>0` and the body sees `0`. The next check uses `0`, decrements to `-1`, and exits. That is not the same iteration sequence as `while(--i>0)`.

This pattern is useful when the old value controls continuation while the decremented value is needed in the body. It is not a free shortening of every comparison: prove the initial value, body-visible value, and exit condition.

### Example: `&&` and `&` are not just different spellings

For booleans, `a&&b` short-circuits: if `a` is false, `b` is not evaluated. Boolean `a&b` evaluates both operands. Replacing `&&` with `&` may save a character, but it can trigger an exception, perform output, or mutate state that was previously skipped. With integral operands, `&` is a bitwise operation and returns an integer, which changes the expression's type and meaning again.

## Reconstruct types and conversions

C# often infers types that are not visible in a golfed fragment. Determine types before applying algebra or choosing an overload.

### `var` is compile-time inference

`var x=...` does not make `x` dynamically typed. The compiler infers one static type from the initializer, then type-checks later uses normally. `dynamic x=...` defers member binding and overload selection until runtime; this can enable unusual operations but often adds source cost and can change exception timing and behavior.

### Literals have types and ranges

An integer literal generally begins as `int` when it fits, with suffixes or context affecting other cases. A character literal has type `char`, and a string literal has type `string`. Small textual changes can therefore alter conversions, overload selection, or numeric promotion. Do not assume `1`, `'1'`, and `"1"` behave alike: they are an integer, a UTF-16 code unit, and a string.

### Assignments and increments produce values

Assignment expressions have a result. `a=b` evaluates to the assigned value; postfix increment evaluates to the old value; prefix increment evaluates to the new value. That distinction matters in a loop header, conditional expression, concatenation, or method argument, even when two forms would have the same final variable state.

Compound assignment deserves separate analysis. `x+=y` evaluates `x` once and includes a conversion back to the type of `x`. The expansion `x=x+y` can evaluate a property receiver or index expression differently and may bind an overloaded operator or conversion differently. For a plain local variable and built-in arithmetic, equivalence may be straightforward; for arbitrary C# expressions, prove it.

## Trace control flow and state

For loops, write their execution order in a table: initializer once, condition, body, iterator, then condition again. For `while`, write condition then body. For `do`, write body before condition. This catches many off-by-one errors faster than reading the line repeatedly.

When expressions are chained with commas in a `for` iterator, read them left to right. When `&&`, `||`, or `?:` is used, account for conditional evaluation. For nested conditional expressions, insert parentheses according to the parse and mark which branch is selected.

Track each mutable variable after every operation. A compact loop may reuse one variable for an index, accumulator, or output buffer. Give each role a temporary name in a scratch explanation, then determine whether assignments in one role affect later uses of another.

## Check lambdas and overload resolution

For each lambda, identify:

- the delegate or expression-tree type expected by the receiving method;
- how parameter types are inferred;
- whether the body is an expression or a statement block;
- whether the body returns a value or only performs a side effect;
- which overload is selected by the method call.

An omitted parameter type does not mean the parameter is dynamically typed. It is usually inferred from the selected delegate type. A lambda that appears to “just call a method” may sometimes be replaced by a method group, but only if the signatures and overloads line up. Optional parameters, generic inference, variance, and return types can prevent that substitution.

Read a fluent LINQ chain from the receiver outward. Establish the element type after each operation, whether the operation is deferred or eager, and whether enumeration happens once or more than once. `Select` transforms elements; `Where` filters them; `Aggregate` carries state; `GroupBy` groups by key but does not mean “group adjacent equal elements.” These semantic details matter when a short library chain replaces a loop.

## Inspect boundaries and exceptional behavior

For every compact expression, find the first value that could break its assumptions:

- zero, one, and the final loop index;
- empty strings and collections;
- negative numbers and values near integer limits;
- a repeated property access with side effects;
- a missing dictionary key or failed parse;
- a string containing non-ASCII or supplementary characters;
- an input whose formatting depends on culture;
- a sequence that exposes deferred enumeration.

An exception-based shortcut needs especially careful scrutiny. Confirm whether the exception is caught, how it affects output and exit status, whether the runner treats it as failure, and whether the challenge contract permits the behavior. A locally observed runtime quirk is not automatically portable across .NET versions.

## Separate language rules from environment behavior

Some behavior follows from C# itself; other behavior comes from the execution profile. Keep these separate when documenting a solution:

- **Language rule:** operator precedence, definite assignment, overload resolution, type inference, or the value of postfix increment.
- **Framework behavior:** a method's semantics, an exception type, enumeration order, or an API introduced in a particular .NET release.
- **Compiler/runtime version:** whether syntax is accepted or a framework API is present.
- **Runner configuration:** implicit usings, top-level program generation, extra references, culture settings, or an input wrapper.
- **Challenge convention:** accepted whitespace, omitted final newline, argument passing, or whether a function-only submission is wrapped.

If a program works only because the runner imports a namespace or provides a helper, document that requirement. It is not a property of standalone C# source.

## A practical de-golfing procedure

When an entry or leaderboard solution is hard to explain, use this sequence:

1. **Copy it exactly.** Keep an untouched original for counting and comparison.
2. **Tokenize it.** Mark identifiers, literals, operators, delimiters, and statement boundaries.
3. **Format without changing tokens.** Add whitespace and line breaks to expose nesting.
4. **Parenthesize expressions.** Make precedence and associativity explicit in a scratch copy.
5. **Annotate types.** Include inferred lambda parameters and overload results.
6. **Expand state changes.** Replace post/pre-increments and assignments with temporary steps in an explanatory version.
7. **Trace representative inputs.** Include ordinary cases and the boundaries implied by the challenge.
8. **Compare with a clear baseline.** State the exact domain where the compact form is equivalent.
9. **Return to the measured source.** Do not count the explanatory version or claim that whitespace removal proves the original behavior.

The purpose is not to make every golfed answer look like production code. It is to recover enough structure to see the mechanism, prove its assumptions, and decide whether it can be reused or combined with another technique.
