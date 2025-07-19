# Strings as inverse maps and finite-state encoders

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

A string is not only a table indexed by a number. `IndexOf` turns it into the inverse mapping: a character selects its numeric position.

## Replace a character-to-number switch

### Baseline

```csharp
c switch{'A'=>0,'B'=>1,'C'=>2,_=>-1}
```

### Golfed variant

```csharp
"ABC".IndexOf(c)
```


The order of characters defines the mapping. Reordering the literal can implement any permutation of consecutive result values without changing the decoder.

## Replace a small membership chain

```csharp
c=='A'||c=='B'||c=='C'
```

### Baseline

```csharp
c=='A'||c=='B'||c=='C'
```

### Golfed variant

```csharp
"ABC".Contains(c)
```

The expressions contain 22 and 17 ASCII bytes. The membership form becomes more attractive as the set grows, provided the source characters remain cheap in UTF-8.

## Use the `-1` state deliberately

`IndexOf` returns `-1` when the character is absent. That sentinel can participate directly in later arithmetic, comparisons, or indexing adjustments, potentially removing a separate membership check.

For example, adding one converts the result range from `-1,0,1,2` to `0,1,2,3`, which can feed another packed lookup. Whether this wins depends on the complete downstream expression.

## Encode finite-state transitions

Several state alphabets can be represented as ordered strings:

1. one string maps the input symbol to a compact index;
2. a packed integer or second string maps `(state,inputIndex)` to the next state;
3. a final string maps states to output characters.

This can replace nested switch expressions when the transition table is small and regular enough that decoder reuse outweighs the literals.

## Constraints

- Duplicate characters map to their first occurrence.
- The default search is ordinal for `char` overloads, but string overloads have different options and costs.
- Absence produces `-1`, which can cause an invalid index if used without adjustment.
- Non-ASCII literal characters can cost multiple UTF-8 bytes.
- This maps UTF-16 code units, not arbitrary grapheme clusters.

## Related techniques

- [Strings and text](../strings-and-text/README.md)
- [Data packing and lookups](../data-packing-and-lookups/README.md)
- [Packed integer lookups](packed-bitset-lookups.md)
- [Inverse-map packed combination](../../combinations/inverse-map-packed-lookup.md)

## Verification

The inverse lookup, membership, and packed-follow-up expressions were compiled and executed with .NET SDK 10.0.400.

## Measurement summary

### Replace a character-to-number switch

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 36 | 36 |
| Golfed variant | expression | 16 | 16 |
| Saving | | 20 | 20 |

## Entry metadata

- **Entry title:** Strings as inverse maps and finite-state encoders
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `strings-and-text`, `data-packing-and-lookups`
- **Mechanisms:** `encoding`, `library`, `algorithm`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.string.indexof>
  - <https://learn.microsoft.com/dotnet/api/system.string.contains>
