# Sequence expressions through a tuple field

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

C# has no general comma operator, but a tuple literal evaluates its elements
from left to right. Naming the final element `o` and selecting `.o` turns that
order into a compact expression-sequencing device:

```csharp
(first,o:result).o
```

`first` is evaluated for its effects, then `result` is evaluated and returned.
This can replace a block body or carry an expression-local temporary.

## Perform an effect before returning a value

Assume `A` returns a value and has the required side effect, while `B` returns
the function result.

### Baseline

```csharp
int F(int x){A(x);return B(x);}
```

### Golfed variant

```csharp
int F(int x)=>(A(x),o:B(x)).o;
```

The first tuple element is not selected, but evaluating the tuple still invokes
`A(x)` before `B(x)`. The named second element avoids the longer `.Item2`.

## Combine sequencing with a pattern temporary

Assume `A(x)` computes a value that must be reused twice.

### Baseline

```csharp
int F(int x){var y=A(x);return B(y,y);}
```

### Golfed variant

```csharp
int F(int x)=>(A(x)is{}y,o:B(y,y)).o;
```

The first element both evaluates `A(x)` and binds its non-null result to `y`.
The second element can then use `y`; selecting `.o` makes that element the
function result. For a result that may be null, compare `is var y`, which is
longer but always matches.

## Why the tuple is more than grouping

Parentheses alone can contain only one C# expression. A tuple permits multiple
comma-separated element expressions, guarantees their left-to-right evaluation,
and yields a value whose chosen field can escape. In golf, the tuple is used as
a sequencing carrier rather than as data intended for later storage.

The compiler may eliminate the temporary tuple construction, but runtime speed
or allocation is irrelevant to the source-length claim. The semantic requirement
is the evaluation order and the selected final value.

## Boundaries and losing cases

- Every tuple element must have a type. A plain `void` invocation cannot be an
  element; bridging it with `is GC` is possible on tested Roslyn versions but
  made the simple `Console.Write` comparison longer than a block.
- Exceptions in the first element prevent evaluation of later elements, just as
  they do in the corresponding sequence of statements.
- The first expression's value is constructed into the tuple semantically even
  when it is otherwise unused; observable value-type or conversion behavior must
  still match.
- Pattern scope and definite-assignment rules determine whether a captured name
  is available to the later element.
- `.o` only wins because the field was explicitly named `o`; unnamed access is
  `.Item2`.
- Compare `&&`, `||`, `?:`, assignment expressions, and loop headers. They can
  sequence effects more cheaply when their value and short-circuit behavior fit.

## Related techniques

- [Side-effect expression weaving](side-effect-expression-weaving.md)
- [Pattern captures as temporaries](pattern-captures-as-temporaries.md)
- [Void calls as false predicates](../obscure/void-calls-as-false-predicates.md)
- [Compiler and language rules](../foundations/compiler-and-language-rules.md)

## Provenance

The tuple-field sequencing technique and its pattern-binding combination were
published by **the default.** in the C# tips thread. The examples, measurements,
and behavioral comparisons here were independently reconstructed.

## Verification

Both comparisons were compiled and executed with .NET SDK 10.0.400 and C# 14.
For inputs `-2`, `0`, and `5`, the block and tuple variants returned the same
values and produced the same tracked side effects. A `Console.Write` plus
`is GC` tuple candidate was also compiled; it was rejected as a shortening
because it measured 46 characters versus the 42-character block.

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Effect before result | function | 31 | 30 | 1 |
| Bind and reuse a temporary | function | 39 | 37 | 2 |

## Entry metadata

- **Entry title:** Sequence expressions through a tuple field
- **Status:** `tested`
- **Categories:** `advanced`, `compiler-and-language-rules`, `pattern-matching`
- **Mechanisms:** `tuple-evaluation`, `expression-sequencing`, `pattern-capture`, `side-effects`
- **Minimum C#:** 7.0
- **Minimum runtime:** .NET Framework 4.7 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `expression`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#1286-tuple-literals>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/types#83112-eliding-intermediate-tuple-creation>
  - <https://codegolf.stackexchange.com/a/203962>
