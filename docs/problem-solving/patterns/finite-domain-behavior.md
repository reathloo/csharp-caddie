# Replace computation with finite-domain behavior

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

When every valid input belongs to a small known set, the required behavior can
often be stored directly. The shortest program may encode the function rather
than execute the original decision process.

## Recognition signal

Consider this pattern when:

- the complete valid domain can be enumerated;
- outputs are Boolean or drawn from a small alphabet;
- several inputs share the same output;
- invalid inputs are excluded by the challenge contract.

## Baseline

Assume the valid domain is exactly `0..7` and the required output vector is
`1,0,1,1,0,0,1,0`.

```csharp
int F(int x)=>x switch{0=>1,1=>0,2=>1,3=>1,4=>0,5=>0,6=>1,7=>0,_=>0};
```

## Transformation

Treat the output vector as the low eight bits of an integer. Bits `0`, `2`,
`3`, and `6` are set, so the literal is:

```text
1 + 4 + 8 + 64 = 77
```

Shift the selected bit into the low position and mask it.

## Golfed variant

```csharp
int F(int x)=>77>>x&1;
```

## Invariant and equivalence domain

For every permitted `x` in `0..7`, bit `x` of `77` equals the corresponding
switch result. The expressions are not equivalent outside that domain. C# masks
`int` shift counts, so negative values and values at least `32` do not behave
like a conventional out-of-range table lookup.

The principle generalizes:

- one bit per input for Boolean results;
- several bits per input for small integers;
- a string character per input when code units match the outputs;
- a hash or inverse map when the raw input is not already a dense index.

## Cost ledger

The switch arms, separators, and default branch disappear. The replacement pays
for one literal, a shift, and a mask. Larger output alphabets require wider
fields and can reintroduce casts or larger literals.

## Counterexample

For `x=32`, the golfed expression shifts by an effectively masked count and
returns bit zero again. The baseline returns its default value. The domain
constraint is therefore part of the algorithm, not editorial decoration.

## Combination routes

- Precede the lookup with a symmetry or modular reduction.
- Co-synthesize a hash and packed table when inputs are strings or sparse values.
- Feed a numeric `0`/`1` directly into arithmetic to avoid a Boolean conversion.
- Compare a string before assuming an integer literal is cheapest.

## Related techniques

- [Packed bitsets](../../techniques/advanced-and-obscure/packed-bitset-lookups.md)
- [Inverse string lookups](../../techniques/advanced-and-obscure/inverse-string-lookups.md)
- [Search-synthesized hashes](../../techniques/advanced-and-obscure/search-synthesized-hash-lookups.md)
- [Representation strategies](../representation-strategies.md)

## Verification

Both functions were compiled with .NET SDK 10.0.400 and C# 14 and compared for
all eight permitted inputs. Values outside the domain were checked separately to
confirm the documented failure boundary.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 69 | 69 |
| Golfed variant | function | 22 | 22 |
| Saving | function | 47 | 47 |

## Entry metadata

- **Entry title:** Replace computation with finite-domain behavior
- **Status:** `tested`
- **Problem signatures:** `finite-domain`, `small-output-alphabet`, `repeated-results`
- **Categories:** `problem-solving`, `algorithmic-transformations`, `data-packing-and-lookups`
- **Mechanisms:** `truth-table`, `bitset`, `domain-restriction`, `representation`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators>
  - <https://doi.org/10.1145/3632913>
