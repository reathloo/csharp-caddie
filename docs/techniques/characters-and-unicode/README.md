# Character arithmetic and Unicode source costs

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Advanced continuations: [ASCII low-bit projections as parsers and case folders](../advanced-and-obscure/ascii-low-bit-projections.md) and [Unicode character packing](../advanced-and-obscure/unicode-character-packing.md).

C# `char` values are 16-bit UTF-16 code units and implicitly convert to several numeric types.


<details>
<summary>On this page</summary>

- [ASCII digit conversion](#ascii-digit-conversion)
- [Character literals as integer constants](#character-literals-as-integer-constants)
- [Escape forms](#escape-forms)
- [Unicode layers](#unicode-layers)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## ASCII digit conversion

### Baseline

```csharp
c-'0'
```

### Golfed variant

```csharp
c-48
```


Both require `c` to be an ASCII digit when the intended result is 0 through 9. `char.GetNumericValue` has broader Unicode semantics and is not equivalent.

For a line containing exactly one ASCII digit, parsing the line is the general form:

### Baseline

```csharp
int.Parse(Console.ReadLine())
```

### Golfed variant

Reading the first character and subtracting its code point combines input and conversion:

```csharp
Console.Read()-48
```

This is equivalent only when the line contains exactly one ASCII digit and the program does not need the unread line terminator later. It does not parse multi-digit, signed, or whitespace-prefixed numbers.

## Character literals as integer constants

### Baseline

```csharp
int n=65;
```

### Golfed variant

```csharp
int n='A';
```

sets `n` to the UTF-16 value 65. A non-ASCII character literal can look shorter than a decimal constant while using more UTF-8 source bytes.

## Escape forms

Regular C# literals support short control escapes such as `\0`, `\n`, `\r`, `\t`, and, from C# 13, `\e`. Compared with a Unicode escape, a short escape is often the golfed form:

### Baseline

```csharp
"\u000A"
```

### Golfed variant

```csharp
"\n"
```

Hex escape `\x` consumes one to four hexadecimal digits, which can make a following hexadecimal-looking character part of the same escape. Fixed-width `\u` avoids that ambiguity at a larger source cost.

## Unicode layers

Keep three different units separate:

- UTF-8 bytes in the source file;
- Unicode scalar values in the source text;
- UTF-16 code units stored by `string` and `char` at runtime.

A scalar value outside the Basic Multilingual Plane occupies two `char` positions in a .NET string and four bytes in UTF-8 source.

## Boundaries and related techniques

- ASCII arithmetic does not validate that a character belongs to the expected range.
- `char` represents one UTF-16 code unit, not a complete grapheme or scalar value.
- Escape spellings can change token boundaries and source byte counts.
- Non-ASCII identifiers or literals may be fewer characters but more bytes.

See [ASCII low-bit projections](../advanced-and-obscure/ascii-low-bit-projections.md),
[Unicode character packing](../advanced-and-obscure/unicode-character-packing.md),
[strings and text](../strings-and-text/README.md), and the
[ASCII digit-fold combination](../../combinations/ascii-digit-fold.md).

## Measurement summary

### ASCII digit conversion

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 5 | 5 |
| Golfed variant | expression | 4 | 4 |
| Saving | | 1 | 1 |

## Entry metadata

- **Entry title:** Character arithmetic and Unicode source costs
- **Status:** `syntax-reviewed`
- **Categories:** `characters-and-unicode`
- **Mechanisms:** `type-system`, `encoding`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`
- **Typical impact:** Data Dependent
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/char>
  - <https://learn.microsoft.com/dotnet/csharp/programming-guide/strings/>
  - <https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction>
