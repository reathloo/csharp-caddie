# Common false optimizations

> **Level:** Foundational · **Applicability:** General · **Risk:** Safe · **Obscurity:** Familiar

## `var` is always shorter

`var` and `int` both contain three characters. Type inference helps only when the omitted type is longer or enables another transformation.

## Positive means non-zero

`x>0` replaces `x!=0` only when the equivalence domain excludes negative values.

## Bit masks always replace remainder

`x&7` matches `x%8` for non-negative integral `x`, not for every signed value. It also has the same local ASCII length, so it is not automatically a source saving.

## Right shift always replaces division by two

Signed integer division rounds toward zero. Arithmetic right shift rounds negative odd values differently.

## `&` and `|` are shorter versions of `&&` and `||`

They return the same Boolean truth tables but always evaluate both operands. Exceptions and side effects can change behavior.

## A comma is a general C# operator

C# permits comma-separated statement-expression lists in specific `for` sections and comma-separated elements in other syntax. It does not provide C’s general comma expression.

## Unicode is one byte

A source character can occupy multiple UTF-8 bytes. Visual width, Unicode scalar count, UTF-16 `char` count, and UTF-8 byte count are different units.

## `\x` consumes exactly two digits

C# hexadecimal escapes can consume one to four hexadecimal digits. A following `A` through `F` may become part of the escape.

## LINQ is always shorter than loops

Method names, lambdas, imports, conversion, and materialization can exceed a small `for` loop. LINQ becomes competitive when it replaces substantial structure or chains several transformations.

## A shorter fragment means a shorter program

An alias, decoder, helper, import, cast, or project setting can make the complete measured scope larger. Recount the whole declared scope.

## A compilable transformation is equivalent

Compilation proves syntax and typing, not behavior over the declared domain. Evaluation order, mutation, exceptions, culture, overflow, and empty inputs can still differ.

## Minimal counterexamples

| Claim | Counterexample | What changes |
|---|---|---|
| `x>0` means non-zero | `x=-1` | `x!=0` is true; `x>0` is false |
| `x&7` always equals `x%8` | `x=-1` | results are `7` and `-1` |
| `x>>1` equals `x/2` | `x=-3` | results are `-2` and `-1` |
| `A&B` can replace `A&&B` | `A=false`, `B` throws | only `&` evaluates `B` |
| one source character is one byte | `é` in UTF-8 | one scalar occupies two bytes |

## Related techniques

- [Measurement and correctness](../getting-started/concepts-and-measurement.md)
- [Operators and Boolean logic](../techniques/foundations/operators-and-booleans.md)
- [Bitwise operations](../techniques/foundations/bitwise-operations.md)
- [Characters and Unicode](../techniques/foundations/characters-and-unicode.md)

## Entry metadata

- **Entry title:** Common false optimizations
- **Status:** `syntax-reviewed`
- **Categories:** `pitfalls`
- **Mechanisms:** `syntax`, `arithmetic`, `encoding`, `environment`
- **Minimum C#:** Not specified
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`, `program`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/boolean-logical-operators>
  - <https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction>
