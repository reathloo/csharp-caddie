# Bit masks, shifts, and bit identities

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Bit operations are valuable when the problem already has binary structure. They are not automatically shorter or equivalent to arithmetic for signed values.


<details>
<summary>On this page</summary>

- [Isolate or clear the lowest set bit](#isolate-or-clear-the-lowest-set-bit)
- [Sign mask](#sign-mask)
- [Modulo by a power of two](#modulo-by-a-power-of-two)
- [Test an unsigned-sized range with a mask](#test-an-unsigned-sized-range-with-a-mask)
- [Packed fields](#packed-fields)
- [`BitOperations`](#bitoperations)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Isolate or clear the lowest set bit

### Baseline

```csharp
x&(~x+1)
```

### Golfed variant

```csharp
x&-x
```

isolates the least significant set bit. The expression depends on two’s-complement arithmetic and has checked-overflow concerns for the minimum signed value.

### Baseline

```csharp
x-(x&-x)
```

### Golfed variant

```csharp
x&(x-1)
```

clears the least significant set bit. A positive power of two has exactly one set bit, which leads to:

```csharp
x>0&&(x&(x-1))==0
```

The positivity guard is necessary because zero otherwise passes the bit test.

## Sign mask

For a 32-bit signed `int`, compare a conditional sign result with an arithmetic sign mask.

### Baseline

```csharp
x<0?-1:0
```

### Golfed variant

```csharp
x>>31
```

produces `0` for non-negative values and `-1` for negative values. This is a sign mask, not a Boolean value.

C# 11 added `>>>` for a logical right shift that fills with zero bits. `>>` and `>>>` differ for negative signed values.

## Modulo by a power of two

For non-negative integers:

### Baseline

```csharp
x%8
```

### Golfed variant

```csharp
x&7
```

has the same result as `x%8`. In this isolated example both expressions contain three ASCII bytes, so the identity is not itself a local saving. It can still enable combinations with masks or remove a longer divisor expression.

For negative values, signed remainder and masking produce different results.

## Test an unsigned-sized range with a mask

For signed integer `x`, compare the explicit inclusive range test with a high-bit mask.

### Baseline

```csharp
x>=0&&x<=7
```

### Golfed variant

```csharp
(x&~7)==0
```

accepts exactly values 0 through 7. The mask leaves only bits above the lowest three; negative values retain high set bits and fail. The upper bound must have the form `2^n-1`, and the source comparison should include required parentheses.

## Packed fields

For an unsigned value `v` in the range `0..65535`, compare quotient/remainder extraction with shifts and masks.

### Baseline

```csharp
v/256;v%256
```

### Golfed variant

```csharp
v>>8;v&255
```

extract the high and low byte. The source cost of packing and decoding must be compared against the array or table it replaces.

## `BitOperations`

`System.Numerics.BitOperations` supplies operations such as population count, leading/trailing zero count, rotations, and power-of-two rounding. These calls can replace longer manual algorithms, but method names, namespace access, and casts to `uint` or `ulong` are part of the measured scope.

On .NET 7 and later, primitive types expose many of the same generic-math operations through much shorter calls such as `int.PopCount(x)` and `int.RotateLeft(x,n)`. See [Generic-math APIs directly on primitive types](../advanced-and-obscure/primitive-generic-math.md).

For small fixed domains, a literal can encode an entire bitset or multi-valued table. See [Packed bitsets and multi-bit lookup literals](../advanced-and-obscure/packed-bitset-lookups.md).

## Boundaries and related techniques

- Signed right shift, unsigned right shift, and division differ for negatives.
- Shift counts are masked by the operand width rather than range-checked.
- Small integral operands are commonly promoted to `int` before the operation.
- Mask-based remainder substitutions require an explicitly bounded domain.

See [numeric-domain abuse](../advanced-and-obscure/numeric-domain-abuse.md),
[primitive generic math](../advanced-and-obscure/primitive-generic-math.md),
and [packed lookups](../advanced-and-obscure/packed-bitset-lookups.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Isolate lowest set bit | expression | 8 | 4 | 4 |
| Clear lowest set bit | expression | 8 | 7 | 1 |
| Produce a sign mask | expression | 8 | 5 | 3 |
| Remainder by eight | expression | 3 | 3 | 0 |
| Test range `0..7` | expression | 10 | 9 | 1 |
| Extract packed bytes | statements | 11 | 10 | 1 |

## Entry metadata

- **Entry title:** Bit masks, shifts, and bit identities
- **Status:** `syntax-reviewed`
- **Categories:** `bitwise-operations`
- **Mechanisms:** `arithmetic`, `encoding`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`
- **Typical impact:** Local
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
  - <https://learn.microsoft.com/dotnet/api/system.numerics.bitoperations>
