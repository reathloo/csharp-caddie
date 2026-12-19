# ASCII low-bit projections as parsers and case folders

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

ASCII was arranged so several useful classifications and conversions appear directly in its low bits. When the challenge guarantees ASCII, masks can replace parsing or case normalization.

## Decimal digit value

For characters `'0'` through `'9'`, compare subtraction with projection to the low nibble.

### Baseline

```csharp
c-'0'
```

### Golfed variant

```csharp
c-48
```

returns zero through nine. The subtraction is one character shorter than `c-'0'`.

### Alternative candidate (same local length)

```csharp
c&15
```

This also returns zero through nine for the guaranteed ASCII digits and can combine more naturally with other masks. It has the same local length as `c-48`, so use it when the surrounding expression benefits from the low-nibble form.

It is not a general digit parser. Many nondigit characters have the same low nibble.

## Encode subtraction inside remainder precedence

For every integer `c` in the half-open interval `48<=c<96`, `c%48` equals
`c-48`. ASCII decimal digits are a particularly useful subset of that interval.
The replacement becomes shorter when the result is immediately multiplied,
because `%` and `*` share multiplicative precedence while subtraction needs
parentheses.

### Baseline

```csharp
(c-48)*k
```

### Golfed variant

```csharp
c%48*k
```

For digit input, both expressions multiply the digit value by `k`. The saving
does not come from `%` being shorter than `-`; it comes from deleting the
parentheses around the lower-precedence subtraction.

The general identity is `x%q==x-q` for positive integers constrained by
`q<=x<2*q`. It fails below `q`, at `2*q`, for a wider domain, and needs separate
reasoning for negative operands because C# remainder keeps the dividend's sign.

## Case-insensitive alphabet position

For ASCII `A`–`Z` and `a`–`z`, compare a conditional case normalization with a low-bit projection.

### Baseline

```csharp
c>='a'?c-96:c-64
```

### Golfed variant

```csharp
c&31
```

returns `1` through `26` for both cases. The simpler baseline `c-64` only works for uppercase input.

Zero-based indexing can use:

```csharp
(c&31)-1
```

or keep the one-based value and place a dummy element at lookup position zero when that produces a shorter complete expression.

## Fold ASCII case through bit 5

### Baseline

```csharp
c>='A'?(char)(c+32):c
```

### Golfed variant

```csharp
(char)(c|32)
```

maps ASCII uppercase letters to lowercase and leaves lowercase letters unchanged.

### Baseline

```csharp
c>='a'?(char)(c-32):c
```

### Golfed variant

```csharp
(char)(c&95)
```

maps lowercase letters to uppercase and leaves uppercase letters unchanged.

The casts are required when a `char` result is needed because binary arithmetic on `char` produces `int`. If the next operation already accepts an integer code or uses it as an index, omit the cast.

## Projection instead of validation

These expressions project bit patterns; they do not validate the input class. That distinction is often beneficial in code golf:

- if the input contract already guarantees ASCII letters, validation is wasted source;
- if several invalid characters are permitted to share a result, projection collisions may be harmless;
- if invalid characters require rejection, a mask alone is insufficient.

## Combination opportunities

- Feed `c&31` directly into a string or packed-integer lookup.
- Hash words case-insensitively by accumulating projected letter values.
- Combine `c&15` with a multiply-add parser.
- Replace a parenthesized bounded subtraction with `%` when a following
  multiplication or division exposes the precedence saving.
- Search masks and offsets together with a finite-domain hash instead of assuming the conventional conversion is shortest.
- When a surrounding expression needs a `char`, compare an ordinary integer mask with a narrow compound assignment. The measured [`b&='G'` chain](compound-assignment-conversions.md#preserve-a-narrow-type-through-a-chained-mask) masks space and digits `'1'..'5'` while returning a `char` value.

## Related techniques

- [Characters and Unicode](../foundations/characters-and-unicode.md)
- [Bitwise operations](../foundations/bitwise-operations.md)
- [Packed integer lookups](../advanced/packed-bitset-lookups.md)
- [Packed alphabet combination](../../combinations/packed-alphabet-lookup.md)
- [Compound-assignment conversions](compound-assignment-conversions.md)

## Verification

Digit projection, case-insensitive alphabet positions, and upper/lower ASCII
folding were compiled and executed over representative boundary characters
with .NET SDK 10.0.400 and C# 14. The remainder substitution was compared with
the subtraction form for every ASCII digit and multipliers from `-5` through
`5`; counterexamples outside the stated interval were also checked.

## Provenance

The `%48` digit-subtraction technique was published by **VisualMelon** in the
C# tips thread. The domain proof, measurements, and tests here were independently
reconstructed.

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Decimal digit value | expression | 5 | 4 | 1 |
| Multiply a decimal digit value | expression | 8 | 6 | 2 |
| Case-insensitive alphabet position | expression | 16 | 4 | 12 |
| Fold ASCII to lowercase | expression | 21 | 12 | 9 |
| Fold ASCII to uppercase | expression | 21 | 12 | 9 |

## Entry metadata

- **Entry title:** ASCII low-bit projections as parsers and case folders
- **Status:** `compiled`
- **Categories:** `obscure`, `characters-and-unicode`, `bitwise-operations`
- **Mechanisms:** `encoding`, `bitwise`, `parsing`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Data Dependent
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/char>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#12134-remainder-operator>
  - <https://codegolf.stackexchange.com/a/119610>
