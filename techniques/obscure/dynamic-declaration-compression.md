# Compress declarations and phase-typed state with `dynamic`

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

`dynamic` can shorten source for reasons unrelated to ordinary dynamic
programming. It can merge declarations whose initializers have unrelated
runtime types, replace a long static type name, or let one storage slot change
type between algorithm phases. Every saving moves some binding from compile
time to runtime, so the complete consumer chain is part of the equivalence
proof.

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

Unlike `var`, `dynamic` is an explicit type and can introduce several
declarators in one declaration even when their initializer values have
different runtime types. The Golfed variant pays for the type keyword once and
removes one declaration terminator.

The addition is dynamically bound when executed. For the documented runtime
values, the binder selects integer-plus-string behavior and writes `1x`. A
different value can select another operator or throw a runtime binder exception.

## Replace a long declared return type

### Baseline

```csharp
DateTime F()=>DateTime.Now;
```

### Golfed variant

```csharp
dynamic F()=>DateTime.Now;
```

The returned object remains a `DateTime`, but the declared return type seen by
callers is dynamic. The local one-character saving is valid only when all
callers observe operations whose runtime binding matches the original static
program. A public API contract, overload choice, generic inference, or
reflection-visible signature can make the forms observably different.

## Reuse one slot across algorithm phases

A golf program often needs one representation only until a phase boundary:

```text
counter → selected token → output accumulator
```

With static types, a type change usually requires another declaration, a cast,
or a common carrier such as `object`. A `dynamic` local can instead receive the
next phase's value. This becomes competitive when it removes enough repeated
type names, variable names, or adaptation expressions to pay for `dynamic` and
the later binding shape.

Treat this as **phase-typed state**, not as permission to mix arbitrary values.
For every assignment phase, record:

1. the exact runtime type entering the phase;
2. each member, indexer, conversion, and operator subsequently invoked;
3. the runtime type produced by those operations;
4. the point at which the next phase replaces the value.

The intersection of those facts is the equivalence domain. Merely observing
that the program compiled is insufficient because a dynamic failure is delayed
until the affected path executes.

No separate size claim is made for this pattern on this page. Its break-even is
whole-program specific and must include every consumer changed by the dynamic
declaration.

## What binding moves to runtime

When an operation has a dynamic operand or receiver, the generated call site
records the operation and the runtime binder resolves it for the actual runtime
types. This can change more than the declaration.

| Operation | Possible source leverage | Equivalence question |
|---|---|---|
| binary or unary operator | omit casts or share one state slot | does the same operator and result type bind for every reachable type? |
| ordinary member call | one variable can expose different members by phase | does every reachable receiver provide the member with compatible arguments? |
| indexer | defer element/index conversion | which runtime indexer is selected, and what type does it return? |
| conversion | postpone a long explicit/static conversion | can conversion fail or choose a user-defined conversion? |
| overload call | defer overload selection to runtime | would the static argument type have selected another overload? |
| return consumption | avoid a long declared return type | do later calls, inference, or signatures depend on that type? |

This delayed choice is occasionally the mechanism that removes source, but it
is also the main correctness risk.

## Overload steering is not free equivalence

Suppose a method has overloads for `int`, `long`, and `string`. A statically
typed argument selects an overload at compile time. Passing a dynamic argument
turns the call into a dynamically dispatched operation whose overload is chosen
from the runtime type.

That can remove an otherwise required cast, but it can also change:

- numeric promotion and return type;
- optional-parameter or `params` selection;
- user-defined conversion use;
- exception behavior when two candidates remain ambiguous;
- which subsequent extension or instance members are available.

Therefore document the selected signature for every runtime type in the
challenge domain. Do not describe a shorter dynamic call as equivalent merely
because one example reached the intended overload.

## Extension methods remain a hard boundary

Extension-method lookup is a compile-time operation over the receiver's static
type and imported namespaces. A dynamic receiver does not gain extension
methods through ordinary dynamic member lookup. For example, changing a
sequence receiver to `dynamic` can turn a previously valid extension-syntax
call into a runtime binder failure because the runtime type has no matching
instance member.

Possible repairs—calling the static declaring type directly, adding a cast, or
restoring a static receiver—often erase the original saving. Include that
adapter before accepting the candidate.

## Operators and result-type drift

Dynamic binding follows the operators available for the runtime operand types.
The result can change type between phases:

- arithmetic may promote to a wider numeric type;
- string concatenation can replace numeric addition once one operand is a
  string;
- user-defined operators may return an unrelated type;
- compound assignment can change the stored runtime type; unlike a statically
  typed compound assignment, it need not convert the result back to the
  operand's previous runtime type;
- a comparison can throw when no applicable operator exists.

This drift can sometimes be useful: one expression both transforms the value
and moves it into the next phase. It must still be traced through every later
consumer, especially indexing, shifts, and overload calls where the exact
numeric type matters.

## Break-even method

Compare complete candidates rather than the keyword alone:

```text
dynamic declaration
+ adapters required by dynamic consumers
+ any forced static calls or casts
< separate declarations
+ repeated long static types
+ phase-transfer code
```

The first documented example wins because `dynamic a=1,s="x";` replaces two
complete declarations. The return-type example wins by only one character and
is correspondingly fragile: a single cast at a call site reverses it.

## Counterexamples and false wins

### `dynamic` is not shorter `var`

```csharp
var n=1;
dynamic n=1;
```

The second spelling is four characters longer before it provides any structural
benefit. It becomes a candidate only when declaration merging, a long static
type, changing phase types, or removed adapters recover that cost.

### Static extension syntax can disappear

A statically typed sequence may compile with `xs.Select(...)`; a dynamic
receiver can fail because `Select` is an extension method rather than an
instance member. The smallest repair can be longer than retaining the original
static type.

### Same printed value does not prove the same call

Two overloads can print identical output for one input while differing in
return type, overflow behavior, culture, or later member availability. Test the
complete downstream behavior, not only the first visible value.

## Combination routes

- Combine phase-typed state with [side-effect expression weaving](../advanced/side-effect-expression-weaving.md)
  only after fixing the runtime type at each evaluation point.
- [Tuple expression sequencing](../advanced/tuple-expression-sequencing.md) can order a
  final use of the old runtime type before assigning the next phase's value.
- A [pattern capture](../advanced/pattern-captures-as-temporaries.md) is safer when the goal
  is only to name one repeated expression without changing its static type.
- [Compound assignment conversions](../advanced/compound-assignment-conversions.md) may
  already provide the narrowing conversion that a dynamic candidate was meant
  to avoid.
- [Break-even aliasing](../advanced/break-even-aliasing.md) can freeze one overload in a
  delegate; that is almost the opposite of deferring its selection with
  `dynamic`.

## Verification

The two measured comparisons were compiled with .NET SDK 10.0.400 and C# 14.
The mixed block produced `1x`; additional numeric and string operations were
exercised to confirm runtime binding. The phase-typed-state and overload
sections are analysis procedures, not separately measured shortening claims.

## Provenance

The mixed-declaration mechanism was published by **the default.** in the C#
tips thread. The return-type substitution was published by **Adám**. The
examples and measurements on this page were independently reconstructed and
compiled for this encyclopedia.

## Measurement summary

### Merge unlike declarations

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statements | 40 | 40 |
| Golfed variant | statements | 37 | 37 |
| Saving | statements | 3 | 3 |

### Replace the declared return type

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 27 | 27 |
| Golfed variant | function | 26 | 26 |
| Saving | function | 1 | 1 |

## Entry metadata

- **Entry title:** Compress declarations and phase-typed state with `dynamic`
- **Status:** `compiled`
- **Categories:** `obscure`, `declarations-and-types`, `compiler-and-language-rules`
- **Mechanisms:** `dynamic-binding`, `declaration-merging`, `phase-typed-state`, `overload-resolution`, `environment`
- **Minimum C#:** 4.0
- **Minimum runtime:** .NET Framework 4 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`
- **Typical impact:** Local; structural only when several declarations or adapters disappear
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#123-static-and-dynamic-binding>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/types#84-the-dynamic-type>
  - <https://learn.microsoft.com/dotnet/csharp/advanced-topics/interop/using-type-dynamic>
  - <https://code.golf/wiki/langs/c-sharp>
  - <https://codegolf.stackexchange.com/a/196280>
  - <https://codegolf.stackexchange.com/a/197807>
