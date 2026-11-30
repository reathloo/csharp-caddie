# Strings as lookup tables and packed data

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

Advanced continuations: [packed bitsets and multi-bit lookup literals](../advanced-and-obscure/packed-bitset-lookups.md), [inverse string lookups](../advanced-and-obscure/inverse-string-lookups.md), [Unicode character packing](../advanced-and-obscure/unicode-character-packing.md), and [search-synthesized finite-domain hashes](../advanced-and-obscure/search-synthesized-hash-lookups.md).

String literals remove array punctuation and can carry integer data through their UTF-16 code units.


<details>
<summary>On this page</summary>

- [Direct lookup](#direct-lookup)
- [Delimited string tables](#delimited-string-tables)
- [Nibble and byte packing](#nibble-and-byte-packing)
- [Difference and formula encoding](#difference-and-formula-encoding)
- [UTF-8 literals](#utf-8-literals)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Direct lookup

### Baseline

```csharp
new[]{65,66,67}[i]
```

### Golfed variant

```csharp
"ABC"[i]
```

returns a `char` and can implicitly provide its numeric value in an integer context. This can replace a fixed `char[]` or a small integer table when the required values map conveniently to code units.

## Delimited string tables

### Baseline

```csharp
new[]{"red","green","blue"}[i]
```

### Golfed variant

```csharp
"red|green|blue".Split('|')[i]
```

can be shorter than an array initializer as the number of strings grows. The delimiter must not occur in a value unless the encoding accounts for it. Empty fields and allocation behavior also remain part of the semantics.

## Nibble and byte packing

One integer or UTF-16 code unit can hold multiple small values. For a non-negative `v` whose low byte is the desired field:

### Baseline

```csharp
v/16;v%16
```

### Golfed variant

```csharp
v>>4
v&15
```

extract two four-bit fields. Similarly, `v>>8` and `v&255` extract two bytes.

Packing wins only when literal and decoder together are shorter than the unpacked representation. A clever encoding that needs a long decoder is not a golf improvement.

## Difference and formula encoding

### Baseline

```csharp
new[]{3,6,9,12}[i]
```

### Golfed variant

```csharp
3*(i+1)
```

Regular tables may also be represented by:

- a start value plus differences;
- an arithmetic or polynomial formula;
- a base-N integer;
- a small hash or modular mapping;
- repeated prefixes or run lengths.

These are research directions until a concrete table and complete shorter decoder are demonstrated.

## UTF-8 literals

### Baseline

```csharp
"ABC"[i]
```

### Golfed variant

```csharp
"ABC"u8[i]
```

`"ABC"u8` yields a `ReadOnlySpan<byte>` and can provide byte-oriented data without UTF-16 decoding. The examples return different static types (`char` versus `byte`); for ASCII content they carry the same numeric values when consumed as integers, but they are not interchangeable for general Unicode text. The `u8` suffix and target APIs are part of the source cost, so this is not automatically shorter than indexing a normal string.

## Boundaries and related techniques

- A string lookup is suitable only when `char` values match the required outputs.
- Packed fields require proven widths, index bounds, and signedness.
- Delimited text pays a decoder cost and may allocate through `Split`.
- A formula must reproduce every table entry in the declared domain.

See [inverse string lookups](../advanced-and-obscure/inverse-string-lookups.md),
[packed integer tables](../advanced-and-obscure/packed-bitset-lookups.md),
[Unicode character packing](../advanced-and-obscure/unicode-character-packing.md), and
[synthesized finite-domain hashes](../advanced-and-obscure/search-synthesized-hash-lookups.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Numeric array to string lookup | expression | 18 | 8 | 10 |
| Delimited table | expression | 30 | 30 | 0 |
| Formula instead of progression table | expression | 18 | 7 | 11 |
| UTF-8 literal for ASCII values | expression | 8 | 10 | -2 |

## Entry metadata

- **Entry title:** Strings as lookup tables and packed data
- **Status:** `syntax-reviewed`
- **Categories:** `data-packing-and-lookups`, `characters-and-unicode`, `strings-and-text`
- **Mechanisms:** `encoding`, `type-system`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`, `program`
- **Typical impact:** Data Dependent
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/strings/>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/reference-types#the-string-type>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/reference-types#the-span-type>
