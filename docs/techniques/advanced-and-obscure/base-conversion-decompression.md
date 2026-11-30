# Base conversion as a decompressor

> **Level:** Expert · **Applicability:** Structured Digit Data · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

A numeric literal can be the compressed carrier while a framework conversion
expands it into the required digit string. This is stronger than spelling the
same number differently: the output representation can be several times longer
than the source literal.

## Expand hexadecimal source into binary output

Consider a 63-character alternating bit string.

### Baseline

```csharp
Console.Write("101010101010101010101010101010101010101010101010101010101010101");
```

### Golfed variant

```csharp
Console.Write(Convert.ToString(0x5555555555555555,2));
```

The hexadecimal literal carries four output bits per digit. `Convert.ToString`
acts as the decoder and emits the unprefixed base-two representation.

The leading hexadecimal digit is nonzero, so no required leading binary zero
is lost. This matters: ordinary numeric conversion does not preserve an
arbitrary fixed width.

## Why this can beat Unicode packing for bytes

Both snippets are ASCII. Their character and UTF-8-byte counts are therefore
identical. Unlike raw Unicode packing, the hexadecimal carrier does not pay
three or four UTF-8 bytes per source scalar.

The tradeoff is a fixed decoder cost. For the exact complete-program forms
above:

- the raw wrapper costs 18 characters plus one character per output bit;
- the generated form costs 54 characters for this 16-digit carrier;
- the tested 63-bit output saves 27 characters and 27 bytes.

Different carriers and contexts have different thresholds. If the surrounding
algorithm already needs the numeric value or `Convert`, the effective fixed
cost can be lower.

## Available built-in bases

The signed integer overloads of `Convert.ToString(value,toBase)` accept only:

```text
2, 8, 10, 16
```

That limited alphabet is still useful for:

- binary pictures, masks, cellular rows, and truth-table output;
- hexadecimal output derived from a cheaper decimal or binary literal;
- converting a compact bit carrier into textual digits;
- negative values when the required result matches the overload's two's-
  complement representation.

For arbitrary bases, a manual `%b` and `/=b` decoder or `BigInteger` may be
necessary. Include its declarations, reversal strategy, and import cost before
claiming a win.

## Search every equivalent carrier

For a required digit sequence, compare:

1. raw string;
2. binary, decimal, and hexadecimal C# literals;
3. a signed value whose conversion supplies a useful fixed-width pattern;
4. direct bit extraction when the consumer needs values rather than text;
5. Unicode packing for a character-counted profile;
6. a formula or recurrence that removes the stored data entirely.

The shortest numeric spelling is not necessarily the shortest complete
program. A longer carrier can enable a much shorter decoder or avoid a type
suffix.

## Constraints and failure modes

- Leading zeroes disappear during numeric conversion.
- `Convert.ToString` supports signed integral overloads, not an arbitrary-
  precision `BigInteger` overload with a base argument.
- Negative values in nondecimal bases use a two's-complement representation;
  overload width affects the result.
- A literal outside `long` range can change type or fail overload resolution.
- Base conversion generates digits only; separators and custom alphabets add
  adaptation cost.
- If the data is consumed numerically, converting it to text may be the wrong
  representation even when the output example looks shorter.

## Combination opportunities

- Feed the generated digit string directly into output instead of materializing
  an array.
- Use a bit carrier with a packed finite-state or truth-table decoder.
- Search a signed carrier whose implicit leading one-bits remove padding logic.
- Apply output-equivalence freedom before choosing the bit pattern.

## Related techniques

- [Unicode character packing](unicode-character-packing.md)
- [Packed bitsets](packed-bitset-lookups.md)
- [Strings as packed data](../data-packing-and-lookups/README.md)
- [Representation strategies](../../problem-solving/representation-strategies.md)
- [Equivalent-output search](../../problem-solving/patterns/equivalent-output-search.md)

## Provenance

The public base-conversion challenge was used as a discovery source for treating
conversion as decompression. The hexadecimal carrier, complete C# programs,
break-even analysis, measurements, and tests on this page were independently
constructed for CSharp Caddie.

## Verification

Both complete programs were compiled and executed with .NET SDK 10.0.400 and
C# 14. Their 63-byte outputs were compared byte for byte. Source was measured
as UTF-8 without BOM and without a trailing newline.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Raw binary string | program | 81 | 81 |
| Hex carrier plus conversion | program | 54 | 54 |
| Saving | | 27 | 27 |

## Entry metadata

- **Entry title:** Base conversion as a decompressor
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `data-packing-and-lookups`, `formatting`
- **Mechanisms:** `encoding`, `library-substitution`, `representation`
- **Minimum C#:** 1.0
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Large for long digit strings
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.convert.tostring>
  - <https://codegolf.stackexchange.com/questions/69155/base-conversion-with-strings>
