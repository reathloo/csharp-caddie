# Pack an alphabet-indexed lookup into one integer

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

Map the guaranteed input characters `A`, `B`, `C`, and `D` to `2`, `0`, `3`,
and `1`. A character offset supplies the table index; two bits per result fit
the complete table in the integer `114`.

## Baseline

```csharp
int F(char c)=>c switch{'A'=>2,'B'=>0,'C'=>3,_=>1};
```

## Golfed variant

```csharp
int F(char c)=>114>>2*(c-65)&3;
```

## How the combination works

1. `c-65` maps `A..D` to `0..3`.
2. Multiplication by two selects a two-bit field.
3. Right shift moves that field to the low bits.
4. `&3` discards every other packed result.

The low-to-high two-bit fields of `114` are `2,0,3,1`.

## Boundaries and failure modes

- The function is equivalent only for `A`, `B`, `C`, and `D`.
- Other characters do not follow the switch expression's fallback behavior.
- A changed output table requires recomputing the packed integer.
- Signed shift behavior is harmless here because `114` is positive.

## Related techniques

- [Character arithmetic](../techniques/characters-and-unicode/README.md)
- [Packed bitset lookups](../techniques/advanced-and-obscure/packed-bitset-lookups.md)
- [Data packing and lookups](../techniques/data-packing-and-lookups/README.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 51 | 51 |
| Golfed variant | function | 31 | 31 |
| Saving | function | 20 | 20 |

## Entry metadata

- **Entry title:** Pack an alphabet-indexed lookup into one integer
- **Status:** `syntax-reviewed`
- **Categories:** `combinations`, `data-packing-and-lookups`, `characters-and-unicode`
- **Mechanisms:** `encoding`, `bitwise`, `arithmetic`, `control-flow`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
