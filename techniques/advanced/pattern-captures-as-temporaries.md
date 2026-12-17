# Bind temporary values inside patterns

> **Level:** Expert · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

A property or `var` pattern can evaluate an expression, bind its result to a new
name, and feed that name into the rest of one expression. This can replace a
block-bodied function whose only purpose is declaring a temporary.

## Capture a non-null result with `is{}n`

### Baseline

```csharp
int F(string s){var n=int.Parse(s);return n*n+n;}
```

### Golfed variant

```csharp
int F(string s)=>int.Parse(s)is{}n?n*n+n:0;
```

The empty property pattern `{}` succeeds for every non-null input. Its trailing
designation declares `n` and stores the already evaluated pattern input. Because
`int.Parse` returns a non-nullable value type, the false arm is unreachable, but
the conditional operator still supplies the value-producing expression shape.

The expression `int.Parse(s)` is evaluated once. Repeating it three times would
be shorter only when the repeated expression plus duplicated behavior is cheaper
and safe.

## One-byte external-state replacement

When an outer temporary exists only to reuse a computed value, the pattern form
can narrowly win:

### Baseline

```csharp
int n;int F(int c)=>(n=c-48)*n;
```

### Golfed variant

```csharp
int F(int c)=>c-48is{}n?n*n:0;
```

This comparison is equivalent only when the baseline's final outer `n` is not
observed. The pattern variable is local to the expression's definite-assignment
region and does not leak state between calls.

## Choose the pattern by null behavior

| Form | Match behavior | Golf use |
|---|---|---|
| `e is{}x` | succeeds only when `e` is non-null | short capture for non-null values |
| `e is var x` | always succeeds, including `null` | capture when null must remain valid |
| `e is T x` | succeeds only for compatible runtime type `T` | combine type test, cast, and binding |

`is{}x` is shorter than `is var x`, but the two are not interchangeable for a
nullable or reference-typed expression that may produce `null`.

## Boundaries and failure modes

- The conditional false arm is still part of type inference and source cost.
- `{}` performs a non-null test; it is not an unconditional capture.
- Pattern variables follow definite-assignment and scope rules.
- User-defined conversions do not run merely because a declaration pattern names
  another type.
- A `void` call cannot be captured with `{}`; it produces compiler error CS8117.
- Compare against an assignment expression too: an existing outer variable can
  make `(n=e)` shorter than introducing a pattern variable.

## Related techniques

- [Pattern matching](../foundations/pattern-matching.md)
- [Side-effect expression weaving](side-effect-expression-weaving.md)
- [Compiler and language rules](../foundations/compiler-and-language-rules.md)
- [Void calls as false predicates](../obscure/void-calls-as-false-predicates.md)

## Provenance

The `is var` temporary technique was published by **the default.** in the C#
tips thread. The shorter non-null `{}` form is also recorded in the code.golf
C# wiki. The comparisons on this page were independently constructed and
tested.

## Verification

Both comparisons were compiled and executed with .NET SDK 10.0.400 and C# 14.
The block and pattern functions were compared for `0`, `1`, `9`, `-3`, and
`123`; the character-arithmetic pair was compared across digit and non-digit
integer values. The attempted `voidCall()is{}` variant was compiled separately
and rejected with CS8117.

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Replace block-local temporary | function | 49 | 43 | 6 |
| Replace unused outer temporary | declarations and function | 31 | 30 | 1 |

## Entry metadata

- **Entry title:** Bind temporary values inside patterns
- **Status:** `tested`
- **Categories:** `advanced`, `pattern-matching`, `compiler-and-language-rules`
- **Mechanisms:** `pattern-capture`, `temporary-elimination`, `definite-assignment`, `expression-shaping`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `expression`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/patterns>
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/patterns/declaration-constant-var-patterns>
  - <https://code.golf/wiki/langs/c-sharp>
  - <https://codegolf.stackexchange.com/a/196282>
