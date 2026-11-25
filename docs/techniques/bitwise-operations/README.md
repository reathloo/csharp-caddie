---
title: Bit masks, shifts, and bit identities
status: syntax-reviewed
categories: [bitwise-operations]
mechanisms: [arithmetic, encoding]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement, function]
level: advanced
applicability: narrow-special-case
risk: assumption-sensitive
obscurity: uncommon
impact: local
sources: []
---

# Bit masks, shifts, and bit identities

Bit operations are valuable when the problem already has binary structure. They are not automatically shorter or equivalent to arithmetic for signed values.

## Isolate or clear the lowest set bit

```csharp
x&-x
```

isolates the least significant set bit. The expression depends on two’s-complement arithmetic and has checked-overflow concerns for the minimum signed value.

```csharp
x&(x-1)
```

clears the least significant set bit. A positive power of two has exactly one set bit, which leads to:

```csharp
x>0&&(x&(x-1))==0
```

The positivity guard is necessary because zero otherwise passes the bit test.

## Sign mask

For a 32-bit signed `int`:

```csharp
x>>31
```

produces `0` for non-negative values and `-1` for negative values. This is a sign mask, not a Boolean value.

C# 11 added `>>>` for a logical right shift that fills with zero bits. `>>` and `>>>` differ for negative signed values.

## Modulo by a power of two

For non-negative integers:

```csharp
x&7
```

has the same result as `x%8`. In this isolated example both expressions contain three ASCII bytes, so the identity is not itself a local saving. It can still enable combinations with masks or remove a longer divisor expression.

For negative values, signed remainder and masking produce different results.

## Test an unsigned-sized range with a mask

For signed integer `x`, the expression:

```csharp
(x&~7)==0
```

accepts exactly values 0 through 7. The mask leaves only bits above the lowest three; negative values retain high set bits and fail. The upper bound must have the form `2^n-1`, and the source comparison should include required parentheses.

## Packed fields

For a `char` or other integer value `v` containing two bytes:

```csharp
v>>8
v&255
```

extract the high and low byte. The source cost of packing and decoding must be compared against the array or table it replaces.

## `BitOperations`

`System.Numerics.BitOperations` supplies operations such as population count, leading/trailing zero count, rotations, and power-of-two rounding. These calls can replace longer manual algorithms, but method names, namespace access, and casts to `uint` or `ulong` are part of the measured scope.

