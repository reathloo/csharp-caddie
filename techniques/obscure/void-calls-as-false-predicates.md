# Turn `void` calls into always-false LINQ predicates

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Implementation Dependent · **Obscurity:** Esoteric

Roslyn accepts a legacy `is Type` test after some `void` calls even though a
general pattern requires a value. Testing against the static class `GC` can turn
the call into an always-false Boolean predicate and force `Any` to consume the
complete sequence.

## Replace a single-statement `foreach`

Assume LINQ is already imported and `args` is a sequence of strings.

### Baseline

```csharp
foreach(var a in args)Console.WriteLine(a);
```

### Golfed variant

```csharp
args.Any(a=>Console.WriteLine(a)is GC);
```

`Any` invokes the predicate until it returns `true`. `Console.WriteLine(a)`
performs the required side effect, while `is GC` can never succeed because
`System.GC` is static and has no instances. The predicate therefore remains
false and enumeration continues through every element.

The result returned by `Any` is ignored. `GC` is especially useful because its
two-character name is available through `System` and is shorter than ordinary
instance types such as `int`.

## Why this is an exploit-like technique

The general pattern rules require the left operand to designate a value. Roslyn
nevertheless accepts this legacy is-type form for the shown `void` invocation and
reports warnings CS7023 and CS0184 rather than an error. Replacing `is GC` with
the seemingly more general `is{}` is rejected with CS8117 because no value exists
for the property pattern.

Treat this as a compiler behavior tied to a tested environment, not as a portable
semantic promise of every C# implementation or future compiler.

## Boundaries and failure modes

- The sequence must be finite unless the original loop was intentionally infinite.
- The predicate must never become true; otherwise `Any` stops early.
- Deferred pipelines such as `Select` do nothing unless another operation consumes
  them; `Any` matters because it is terminal.
- LINQ import or qualification cost belongs in a complete-program comparison.
- Warnings must not be promoted to errors by the runner.
- Exceptions and side effects from source enumeration and the call occur in normal
  enumeration order, but the extra predicate machinery can affect custom iterators.
- A compiler may reject the `void is Type` form in another version.

## Related techniques

- [Collections and LINQ](../foundations/collections-and-linq.md)
- [Side-effect expression weaving](../advanced/side-effect-expression-weaving.md)
- [Pattern captures as temporaries](../advanced/pattern-captures-as-temporaries.md)
- [Current code.golf C# profile](../../reference/code-golf-platform-profile.md)

## Provenance

The side-effecting `Any` replacement for `foreach` was published by **the
default.** in the C# tips thread. The `is GC` refinement was contributed by
**btnlq** in the discussion and is preserved in the code.golf C# wiki. This
page's exact example and compiler-boundary checks were independently rebuilt.

## Verification

The exact golfed statement was compiled and executed with .NET SDK 10.0.400 and
C# 14. A three-element sequence printed all three elements and returned `false`.
The compiler emitted CS7023 and CS0184 warnings. `is{}` was separately confirmed
to fail with CS8117.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 43 | 43 |
| Golfed variant | statement | 39 | 39 |
| Saving | statement | 4 | 4 |

## Entry metadata

- **Entry title:** Turn `void` calls into always-false LINQ predicates
- **Status:** `environment-dependent`
- **Categories:** `obscure`, `collections-and-linq`, `compiler-and-language-rules`
- **Mechanisms:** `compiler-quirk`, `side-effects`, `terminal-enumeration`, `type-test`
- **Minimum C#:** Observed with C# 14
- **Minimum runtime:** Observed with .NET 10
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://code.golf/wiki/langs/c-sharp>
  - <https://codegolf.stackexchange.com/a/183366>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/warning-waves#cs7023---the-second-operand-of-an-is-or-as-operator-may-not-be-static-type>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/compiler-messages/pattern-matching-warnings>
  - <https://github.com/dotnet/roslyn/blob/main/docs/contributing/Compiler%20Test%20Plan.md#expression-classifications>
