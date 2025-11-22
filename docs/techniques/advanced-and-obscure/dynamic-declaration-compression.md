# Compress declarations with `dynamic`

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

`dynamic` can be shorter for reasons unrelated to ordinary dynamic programming:
it can place values of different runtime types in one declaration and replace a
long static return type. The saving buys a semantic change, not mere inference.

## Merge unlike local declarations

Assume the only observable result is the text written by this exact block.

### Baseline

```csharp
int a=1;string s="x";Console.Write(a+s);
```

### Golfed variant

```csharp
dynamic a=1,s="x";Console.Write(a+s);
```

Unlike `var`, `dynamic` is an explicit type and therefore permits several
declarators with different initializer types. The second form pays for the type
keyword once and removes one declaration terminator.

The addition is dynamically bound at runtime. With the shown values it selects
the same integer-plus-string behavior and writes `1x`; a different runtime value
can select another operator or fail with a runtime binder exception.

## Replace a long declared return type

### Baseline

```csharp
DateTime F()=>DateTime.Now;
```

### Golfed variant

```csharp
dynamic F()=>DateTime.Now;
```

This saves one byte because `dynamic` is shorter than `DateTime`. The returned
runtime object is still a `DateTime`, but callers now bind member access and
operators dynamically. This is valid only when the submission contract observes
the value through operations that behave the same under dynamic binding.

## Reuse one slot across phases

A `dynamic` local can later receive a value of another runtime type. That can
remove a second declaration when a variable name does not need to retain one
static meaning across the whole program. Count the complete block: the keyword
cost and later binder adaptations often erase the win.

## Boundaries and failure modes

- `dynamic` is not `var`: overload resolution and member binding move to runtime.
- Extension-method lookup is not dynamically dispatched in the same way as
  ordinary instance-member lookup.
- Generic type inference, range/index operations, operators, and conversions may
  behave differently or fail only when executed.
- A dynamic return type changes the compile-time behavior of every consumer.
- The runtime must provide the C# runtime binder; a restricted platform may not.
- Treat a shared declaration as equivalent only for the documented runtime types
  and subsequent operations.

## Related techniques

- [Declarations and type inference](../declarations-and-types/README.md)
- [Compiler inference and overload resolution](../compiler-and-language-rules/README.md)
- [Break-even aliasing](break-even-aliasing.md)
- [Current code.golf C# profile](../../reference/code-golf-platform-profile.md)

## Provenance

The mixed-declaration mechanism was published by **the default.** in the C#
tips thread. The return-type substitution was published by **Adám**. The
examples and measurements on this page were independently reconstructed and
compiled for this encyclopedia.

## Verification

The mixed declaration and return-type examples were compiled with .NET SDK
10.0.400 and C# 14. The mixed block produced `1x`; additional numeric and string
operations were exercised to confirm runtime binding.

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Merge unlike declarations | statements | 40 | 37 | 3 |
| Shorten `DateTime` return type | function | 27 | 26 | 1 |

## Entry metadata

- **Entry title:** Compress declarations with `dynamic`
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `declarations-and-types`, `compiler-and-language-rules`
- **Mechanisms:** `dynamic-binding`, `declaration-merging`, `type-system`, `environment`
- **Minimum C#:** 4.0
- **Minimum runtime:** .NET Framework 4 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#123-static-and-dynamic-binding>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/types#84-the-dynamic-type>
  - <https://code.golf/wiki/langs/c-sharp>
  - <https://codegolf.stackexchange.com/a/196280>
  - <https://codegolf.stackexchange.com/a/197807>
