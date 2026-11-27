# Combine an inverse string map with packed output

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

For the guaranteed inputs `N`, `E`, `S`, and `W`, return `2`, `0`, `3`, and
`1`. `IndexOf` converts the symbols to dense indices before the same two-bit
table used by a numeric lookup is decoded.

## Baseline

```csharp
int F(char c)=>c switch{'N'=>2,'E'=>0,'S'=>3,_=>1};
```

## Golfed variant

```csharp
int F(char c)=>114>>2*"NESW".IndexOf(c)&3;
```

## How the combination works

The string is an inverse map: `N`, `E`, `S`, and `W` become indices `0..3`.
Those indices select the two-bit fields `2,0,3,1` from `114`.

This is useful when the input symbols are irregular and subtraction cannot
produce a dense index.

## Boundaries and failure modes

- The input must occur in `"NESW"`; `IndexOf` returns `-1` otherwise.
- Repeated symbols would map to the first occurrence only.
- Input comparison is ordinal and case-sensitive.
- The packed result width must remain two bits.

## Related techniques

- [Inverse string lookups](../techniques/advanced-and-obscure/inverse-string-lookups.md)
- [Packed bitset lookups](../techniques/advanced-and-obscure/packed-bitset-lookups.md)
- [Search-synthesized hashes](../techniques/advanced-and-obscure/search-synthesized-hash-lookups.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 51 | 51 |
| Golfed variant | function | 42 | 42 |
| Saving | function | 9 | 9 |

## Entry metadata

- **Entry title:** Combine an inverse string map with packed output
- **Status:** `syntax-reviewed`
- **Categories:** `combinations`, `data-packing-and-lookups`, `strings-and-text`
- **Mechanisms:** `encoding`, `library`, `bitwise`, `arithmetic`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.string.indexof>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
