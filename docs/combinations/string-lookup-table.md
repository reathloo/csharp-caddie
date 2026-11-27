# Replace an array-shaped table with a string lookup

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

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

## Related techniques

- [Data packing and lookups](../techniques/data-packing-and-lookups/README.md)
- [Characters and Unicode](../techniques/characters-and-unicode/README.md)
- [Inverse string lookups](../techniques/advanced-and-obscure/inverse-string-lookups.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 29 | 29 |
| Golfed variant | expression | 10 | 10 |
| Saving | expression | 19 | 19 |

## Entry metadata

- **Entry title:** Replace an array-shaped table with a string lookup
- **Status:** `syntax-reviewed`
- **Categories:** `data-packing-and-lookups`, `characters-and-unicode`
- **Mechanisms:** `encoding`, `type-system`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Data Dependent
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/strings/>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/arrays>
