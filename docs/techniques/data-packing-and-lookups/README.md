---
title: Strings as lookup tables and packed data
status: syntax-reviewed
categories: [data-packing-and-lookups, characters-and-unicode, strings-and-text]
mechanisms: [encoding, type-system]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, function, program]
level: advanced
applicability: narrow-special-case
risk: assumption-sensitive
obscurity: obscure
impact: data-dependent
sources: []
---

# Strings as lookup tables and packed data

String literals remove array punctuation and can carry integer data through their UTF-16 code units.

## Direct lookup

```csharp
"ABCDE"[i]
```

returns a `char` and can implicitly provide its numeric value in an integer context. This can replace a fixed `char[]` or a small integer table when the required values map conveniently to code units.

## Delimited string tables

```csharp
"red|green|blue".Split('|')
```

can be shorter than an array initializer as the number of strings grows. The delimiter must not occur in a value unless the encoding accounts for it. Empty fields and allocation behavior also remain part of the semantics.

## Nibble and byte packing

One integer or UTF-16 code unit can hold multiple small values:

```csharp
v>>4
v&15
```

extract two four-bit fields. Similarly, `v>>8` and `v&255` extract two bytes.

Packing wins only when literal and decoder together are shorter than the unpacked representation. A clever encoding that needs a long decoder is not a golf improvement.

## Difference and formula encoding

Regular tables may be represented by:

- a start value plus differences;
- an arithmetic or polynomial formula;
- a base-N integer;
- a small hash or modular mapping;
- repeated prefixes or run lengths.

These are research directions until a concrete table and complete shorter decoder are demonstrated.

## UTF-8 literals

`"ABC"u8` yields a `ReadOnlySpan<byte>` and can provide byte-oriented data without UTF-16 decoding. The `u8` suffix and target APIs are part of the source cost, so this is not automatically shorter than indexing a normal string.

