# Reading golfed C#

Golfed C# compresses several operations into expressions and relies heavily on precedence, evaluation order, implicit conversions, and input guarantees.

## Expand before interpreting

When a fragment is difficult to read:

1. Add whitespace without changing tokens.
2. Parenthesize it according to C# precedence.
3. Separate assignments and increments into individual steps.
4. Write the type of every intermediate value.
5. Mark which expressions have side effects.
6. Test the boundary immediately before and after each comparison.

For example:

```csharp
while(i-->0)F(i);
```

uses the old value of `i` for the comparison and decrements before the body observes `i`. It is not the same sequence as testing `--i>0`.

## Distinguish syntax from environment

A name such as `Write` may come from `using static System.Console`, a supplied wrapper, or a custom method. Do not infer that the same source is valid in a standalone `.cs` file.

## Reconstruct the equivalence domain

A compact expression is incomplete documentation. Determine the accepted types, input values, overflow context, culture, source encoding, and observable effects before reusing it.

