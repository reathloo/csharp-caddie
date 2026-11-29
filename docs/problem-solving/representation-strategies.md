# Representation strategies

Representation work asks whether the data can be made cheaper before the code
that processes it is shortened.

## Choose by data shape

| Data shape | First representations to compare |
|---|---|
| Boolean membership | bitset, character class, predicate |
| small dense integers | string code units, packed integer fields |
| many inputs sharing outputs | inverse string lookup, grouped hash |
| arithmetic progression or cycle | formula, difference sequence, modular state |
| repeated text fragments | delimiter table, shared prefix, generated text |
| large fixed finite table | searched hash, base-N packing, generated sequence |
| long embedded text under character scoring | 2:1 BMP or 3:1 CRT Unicode packing |
| long base-2/8/16 digit text | numeric literal plus built-in base conversion |
| standardized names or labels | runtime enum/type/format metadata |
| small transition system with symmetry | algebraic state numbering before a table |
| bounded nonnegative DP vector | base-B digits of one `BigInteger` |

## Count the carrier and decoder together

Use complete-source cost:

```text
representation cost
+ decoder cost
+ required declarations or imports
+ adaptation cost at every use
```

A shorter literal is not a win when its decoder and casts cost more than the
removed data. Conversely, a decoder can become profitable when it is reused or
when the new representation removes branches and loop state as well.

## A practical comparison order

1. Formula or generated sequence — no table is usually the strongest result.
2. String or direct indexed literal — cheap syntax and simple access.
3. Inverse mapping — useful when many inputs share the same output.
4. Packed integer or bitset — useful for narrow values and Boolean tables.
5. Synthesized hash — useful only on a precisely bounded domain.
6. `BigInteger`, polynomial, floating, or decimal packing — research candidates
   until the complete decoder wins.

## Questions that prevent false wins

- Are values characters, numeric code units, or arbitrary integers?
- Is source scored in characters or UTF-8 bytes?
- Does signedness change shifts, masks, division, or remainder?
- Are collisions allowed when colliding inputs share an output?
- Does every access require a cast or qualification?
- Can the representation be consumed directly by output or another operation?

## Continue by mechanism

- [Strings and packed data](../techniques/data-packing-and-lookups/README.md)
- [Packed bitsets](../techniques/advanced-and-obscure/packed-bitset-lookups.md)
- [Inverse string lookups](../techniques/advanced-and-obscure/inverse-string-lookups.md)
- [Search-synthesized hashes](../techniques/advanced-and-obscure/search-synthesized-hash-lookups.md)
- [ASCII projections](../techniques/advanced-and-obscure/ascii-low-bit-projections.md)
- [Unicode character packing](../techniques/advanced-and-obscure/unicode-character-packing.md)
- [Base conversion as decompression](../techniques/advanced-and-obscure/base-conversion-decompression.md)
- [Runtime metadata as data](../techniques/advanced-and-obscure/runtime-metadata-as-data.md)
- [Algebraic state encodings](../techniques/advanced-and-obscure/algebraic-state-encodings.md)
- [BigInteger digit-vector DP](../techniques/advanced-and-obscure/big-integer-digit-vectorization.md)
- [Finite-domain behavior](patterns/finite-domain-behavior.md)

For a complete comparison, record rejected representations as well as the
winner. Their break-even points are reusable knowledge.
