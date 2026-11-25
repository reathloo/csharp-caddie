---
title: Replace an array-shaped table with a string lookup
status: syntax-reviewed
categories: [data-packing-and-lookups, characters-and-unicode]
mechanisms: [encoding, type-system]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, function]
level: advanced
applicability: narrow-special-case
risk: assumption-sensitive
obscurity: obscure
impact: data-dependent
sources: []
---

# Replace an array-shaped table with a string lookup

## Replace the array representation

### Baseline

```csharp
new[]{'A','B','C','D','E'}[i]
```

### Golfed variant

```csharp
"ABCDE"[i]
```

The string removes element separators, repeated quotes, and array construction syntax.

## Combined mechanisms

- a string is already indexable;
- indexing yields `char`;
- `char` can participate in numeric expressions through implicit conversion;
- consecutive or carefully selected code units can encode a compact table.

## Constraints

- The required result must be compatible with `char` or its numeric value.
- `string` indexing addresses UTF-16 code units, not general Unicode grapheme clusters.
- Non-ASCII literal characters can cost multiple UTF-8 bytes in source.
- Packing several fields adds masks or shifts whose source cost must be included.

## Extension: delimited strings

When values are strings rather than characters, a delimiter plus `Split` can beat an array initializer only after the repeated array syntax exceeds the call and delimiter costs.

