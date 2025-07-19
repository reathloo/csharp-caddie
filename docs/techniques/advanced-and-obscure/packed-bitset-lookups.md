# Packed bitsets and multi-bit lookup literals

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

An integer literal can serve as a Boolean set, truth table, or small fixed-width lookup table. The decoder can be only a shift and mask.

## Encode set membership as bits

Suppose the accepted values in the domain `0..5` are `0`, `2`, `3`, and `5`. Their bit positions form binary `101101`, which is decimal `45`.

### Baseline

```csharp
x==0||x==2||x==3||x==5
```

### Golfed variant

```csharp
45>>x&1
```

returns `1` for members and `0` for non-members.

When a Boolean is required:

```csharp
(45>>x&1)>0
```

This can replace a chain of equality comparisons when the domain is small enough and numeric `0`/`1` is already useful downstream.

## Pack a multi-valued lookup

The four-value table `[2,0,3,1]` fits in two bits per entry. Compare the array lookup with two-bit extraction from the packed integer.

### Baseline

```csharp
new[]{2,0,3,1}[x]
```

### Golfed variant

```csharp
114>>2*x&3
```

Operator precedence parses this as `(114>>(2*x))&3` without extra parentheses.


The literal is derived as:

```text
2 | (0 << 2) | (3 << 4) | (1 << 6) = 114
```

## General form

For `w` bits per entry and a packed integer `p`:

```csharp
p>>w*i&((1<<w)-1)
```

In real golf code, `w` and the mask are usually constants, allowing the expression to collapse to the previous form.

## Truth-table indexing

Several small numeric or Boolean-like states can be combined into an index, then mapped through a packed literal. This can replace nested conditionals or switch expressions when:

- the input states already exist as small integers;
- every state combination has a fixed small output;
- building the index is cheaper than writing the branches.

C# does not implicitly convert `bool` to `0` or `1`, so packing is less attractive when the inputs begin as Boolean values and require long conversions.

## Constraints

- `x` or `i` must remain in the declared table domain.
- C# masks 32-bit shift counts to five bits and 64-bit counts to six bits. Out-of-range indices can wrap to another position instead of failing.
- Signed right shift propagates the sign bit. Use a non-negative packed literal or an unsigned type when high bits may be set.
- The packed literal’s type can change when it exceeds `int.MaxValue`.
- Include the cost of deriving the index and converting the numeric result to the required output type.

## Combination opportunities

- Store the packed value in a `char` or string when several tables share the same decoder.
- Use a modular or arithmetic index before the shift to exploit symmetry.
- Combine adjacent fields with masks already needed elsewhere in the algorithm.

## Related techniques

- [Bitwise operations](../bitwise-operations/README.md)
- [Inverse string lookups](inverse-string-lookups.md)
- [Synthesized finite-domain hashes](search-synthesized-hash-lookups.md)
- [Packed alphabet combination](../../combinations/packed-alphabet-lookup.md)

## Verification

The membership and two-bit lookup expressions were compiled and executed with .NET SDK 10.0.400 and C# 14. The four decoded values were checked against the source table.

## Measurement summary

### Pack a multi-valued lookup

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | expression | 17 | 17 |
| Golfed variant | expression | 10 | 10 |
| Saving | | 7 | 7 |

## Entry metadata

- **Entry title:** Packed bitsets and multi-bit lookup literals
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `data-packing-and-lookups`, `bitwise-operations`
- **Mechanisms:** `encoding`, `arithmetic`, `algorithm`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Data Dependent
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
