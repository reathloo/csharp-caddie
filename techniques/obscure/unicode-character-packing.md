# Unicode character packing

> **Level:** Expert · **Applicability:** Long Embedded Data · **Risk:** Encoding Sensitive · **Obscurity:** Esoteric

Unicode packing stores several small input values in one source-code scalar.
It can be a major optimization on a **character-counted** leaderboard. It is
usually a regression when the same submission is scored as UTF-8 bytes.

This distinction is the whole technique: fewer visible or counted characters
does not imply fewer encoded bytes.

## Decide which score matters first

On code.golf, the bytes leaderboard measures the UTF-8 encoding while the chars
leaderboard counts Unicode code points. A supplementary character therefore
counts as one character but four UTF-8 bytes. At runtime, .NET stores that same
scalar as two UTF-16 `char` values.

For ordinary C# golf, character and byte counts are usually equal because most
source is ASCII. ASCII occupies exactly one UTF-8 byte per code point. Packing
is one of the important cases where that convenient equality stops holding.

| Layer | Unit relevant to packing |
|---|---|
| character score | Unicode scalar values in the submitted source |
| byte score | UTF-8 bytes in the submitted source |
| C# runtime string | UTF-16 code units |

Never use `string.Length`, `char` iteration, or visual width as a substitute
for either source score.

The same single visible source symbol can therefore have very different costs:

| Source symbol | Code point | Character score | UTF-8 bytes | C# `string.Length` |
|---|---:|---:|---:|---:|
| `A` | `U+0041` | 1 | 1 | 1 |
| `é` | `U+00E9` | 1 | 2 | 1 |
| `漢` | `U+6F22` | 1 | 3 | 1 |
| `😀` | `U+1F600` | 1 | 4 | 2 |

This is why a string full of CJK-looking carriers can be excellent for a chars
submission and poor for a bytes submission. The chars scorer sees one code
point per carrier. UTF-8 still pays three bytes for each BMP carrier, and .NET
sees one UTF-16 code unit. A supplementary carrier pays four UTF-8 bytes and
becomes two `char` values at runtime.

### Literal-only example

Packing pairs of ASCII bytes changes the payload as follows:

| Payload | Character score | UTF-8 bytes | Runtime `Length` |
|---|---:|---:|---:|
| `ABCDEF` | 6 | 6 | 6 |
| `䉁䑃䙅` | 3 | 9 | 3 |

The packed payload halves the character count but increases the UTF-8 byte
count by 50 percent. Including the two quotation marks gives the same result in
source terms: `"ABCDEF"` costs 8 chars / 8 bytes, while `"䉁䑃䙅"` costs 5 chars /
11 bytes. This comparison deliberately excludes the decoder; a complete
submission wins later than its literal does.

The carrier must appear as the raw scalar. Writing the first carrier as the
escape `\u4241` costs six ASCII characters and six bytes instead of one
character and three bytes, so it destroys the character-count advantage.

### Three values in one supplementary scalar

A supplementary scalar can carry enough information for three values from a
restricted alphabet. At the literal level, three ASCII payload characters can
become one source code point:

```text
ABC  →  one packed supplementary scalar
```

That is a 3-to-1 character reduction, but the UTF-8 payload changes from three
bytes to four. At runtime, the packed scalar is a surrogate pair, so ordinary
`foreach(char c in s)` observes two values rather than one. A scalar-aware
decoder such as `EnumerateRunes()` is required, and its source cost is why this
stronger packing needs a longer payload before it wins.

> [!IMPORTANT]
> Always measure three stages separately: the unpacked payload, the packed
> payload, and the complete source including its decoder. Only the last stage
> determines whether the submission is actually shorter.

## Pack two bytes into one UTF-16 code unit

For two input bytes `a` and `b`, store:

```text
p = a | b << 8
```

The six ASCII characters `ABCDEF` become the three BMP characters `䉁䑃䙅`
when the low byte is decoded first.

### Baseline

```csharp
Console.Write("ABCDEF");
```

### Packed variant

```csharp
foreach(var c in"䉁䑃䙅")Console.Write((char)(c&255)+""+(char)(c>>8));
```

The tiny example loses because its decoder dominates. The carrier becomes
useful only when enough data shares that decoder.

For the exact forms above, excluding the literal payload:

- the baseline wrapper costs 18 characters;
- the packed wrapper and decoder cost 64 characters;
- an even `n`-byte ASCII payload therefore costs `n+18` versus `n/2+64`;
- packing first wins at 94 payload characters.

This threshold belongs to this output form, not to 2:1 packing in general.
Reusing the decoded data, consuming the bytes without concatenation, or
receiving part of the wrapper from the platform changes it.

### Why it normally loses bytes

For two printable ASCII bytes, the packed value is at least `0x2020`, so its
raw source character uses three UTF-8 bytes. Two one-byte ASCII source
characters have become three bytes even before paying for the decoder.

### Chinese characters are not a special compression format

CJK glyphs often appear in packed strings because many packed 16-bit values
land in those Unicode blocks. Their meaning and visual form provide no extra
capacity. A BMP CJK scalar normally costs three UTF-8 bytes, exactly like many
other BMP scalars in the same numeric range.

Choose carrier values for recoverable bits, valid C# lexing, and measured
encoding cost—not because a particular writing system looks dense on screen.

## Pack three ASCII values with CRT

The Chinese remainder theorem can encode three bounded residues in one integer
while keeping the decoder to independent remainder operations.

For the source range `U+0020..U+007F`, first use the residue `x-32`, which
lies in `0..95`. Ordinary printable ASCII ends at `U+007E` and therefore uses
only `0..94`. Choose pairwise-coprime moduli:

```text
97, 98, 99
```

Their product is:

```text
97 × 98 × 99 = 941094
```

That is below Unicode's maximum scalar value. CRT supplies one value `p` such
that:

```text
p % 97 = a-32
p % 98 = b-32
p % 99 = c-32
```

The decoder restores the three characters with `p%i+32` for `i=97..99`.
For example, `ABCDEF` packs into two source scalars:

### Baseline

```csharp
Console.Write("ABCDEF");
```

### Packed variant

```csharp
using System.Text;foreach(var r in"󥯦󥯩".EnumerateRunes())for(int i=97;i<100;i++)Console.Write((char)(r.Value%i+32));
```

`EnumerateRunes()` is essential here. Most CRT results are outside the Basic
Multilingual Plane; iterating the string as `char` would split each packed
scalar into two surrogate code units and corrupt the residues.

For this exact complete-source shape, an `n`-character payload divisible by
three costs `n+18` characters unpacked and `n/3+113` characters packed. It
first wins at `n=144`. Dynamic languages can cross the threshold earlier when
they expose code-point iteration and evaluation with shorter syntax.

A direct base-95 representation can also fit three printable ASCII values in
one scalar because `95³=857375`. It decodes through repeated `%95` and `/=95`.
In the tested output loop, that mutation made the payload-independent C#
wrapper 119 characters rather than the CRT wrapper's 113. This is not a
universal ranking; it demonstrates why the encoder and shortest available
decoder must be searched together.

## Independent audit of the supplied reference

The supplied TIO fragment was decoded independently using TIO's documented
URL format: URL-safe Base64 followed by raw DEFLATE. The payload is a Python 3
packer, not a C# implementation. It:

- accepts source values from 32 through 127;
- subtracts 32 and processes groups of three;
- solves the residues with moduli 97, 98, and 99;
- emits short decoders for several dynamic languages.

The arithmetic is sound for complete groups: the moduli are pairwise coprime,
every permitted residue is smaller than its modulus, and their product fits
below `U+10FFFF`.

The reference is a proof of the compression idea, not a universal safe packer.
Its grouping logic does not encode the length of a final one- or two-character
group, while its decoders emit three values per packed scalar. It also does
not reject a CRT result that falls in the surrogate range or creates an unsafe
source-literal character. Those checks are required for a reliable generator.

## What can actually be packed in C#

### Strong target: embedded data

Packing is practical for:

- fixed output text;
- lookup tables and alphabets;
- compact state-transition data;
- repeated numeric values with a small known domain;
- data consumed directly by the decoding loop.

The decoder must be counted together with the carrier. A packed literal is not
a win merely because the literal itself is shorter.

### Weak target: the whole C# program

Languages with a short `eval` can unpack source text and execute it. Ordinary
C# submissions have no comparable built-in evaluator. Loading Roslyn or
constructing a runtime compiler normally costs far more than the saved source.

Whole-program source packing is therefore relevant only when the challenge
environment already provides compilation or evaluation. For normal C# golf,
pack constants and representations, not the program that decodes them.

## Safety checks for a packer

A generator must reject or deliberately handle all of these cases:

1. **Incomplete final groups.** A 3:1 decoder always emits three values. Pad
   only when extra output is allowed; otherwise store or encode the true length.
2. **Surrogate results.** Values `U+D800..U+DFFF` are not Unicode scalar values
   and cannot appear as valid UTF-8 source characters.
3. **C# lexical hazards.** Quotes, backslashes, newlines, control characters,
   and line-separator characters can terminate or alter a literal.
4. **Invisible and bidirectional characters.** A compiler may accept some
   awkward scalars that make review, copying, or display unsafe.
5. **Normalization and transport.** NFC/NFD conversion, lossy clipboard paths,
   or an editor encoding change can silently modify the payload.
6. **Wrong iteration unit.** BMP 2:1 data can be read as `char`; supplementary
   3:1 data must be read as Unicode scalar values.
7. **Negative or out-of-domain values.** The modulus proof is valid only for
   the alphabet used to construct the residues.

The shortest valid candidate is not necessarily the most robust source file.
Keep the unpacked generator input and an output-equivalence test outside the
submission.

## Choosing an encoding

| Situation | First candidate | Reason |
|---|---|---|
| byte-scored ASCII submission | raw text or bit/integer packing | raw Unicode packing normally expands UTF-8 |
| character-scored long byte data | 2:1 BMP packing | simple `char` decoder |
| character-scored long printable ASCII | 3:1 CRT | stronger density after a larger decoder |
| small or irregular values | bit fields or base-N | avoids paying a general text decoder |
| structured data | formula, delta, RLE, or dictionary | exploiting structure can beat fixed-ratio packing |

Packing belongs late in the representation search. First ask whether the table
can disappear through a formula, symmetry, generation, or a smaller alphabet.

## Related techniques

- [Strings as lookup tables and packed data](../foundations/data-packing-and-lookups.md)
- [Character arithmetic and Unicode source costs](../foundations/characters-and-unicode.md)
- [Packed bitsets](../advanced/packed-bitset-lookups.md)
- [Representation strategies](../../problem-solving/representation-strategies.md)
- [Packing optimizer research plan](../../research/packing-optimizer.md)

## Provenance

The supplied TIO fragment and public packing references were used to identify
the CRT mechanism and its cross-language context. The C# carriers, decoder
comparisons, break-even calculations, safety analysis, and executable examples
on this page were independently constructed for CSharp Caddie.

## Verification

Two complete .NET console programs were built for each experiment: one with
raw ASCII and one with a packed literal and decoder. Their output files were
compared byte for byte.

- 2:1 corpus: the 62-character ASCII alphabet repeated twice, 124 output bytes.
- 3:1 corpus: the same alphabet repeated three times, 186 output bytes.
- Reference environment: .NET SDK 10.0.400, C# 14, UTF-8 source without BOM.

The tests establish the shown implementations and measurements. They do not
claim that these decoder spellings are globally shortest.

## Measurement summary

| Experiment | Raw source | Packed source | Character saving | UTF-8-byte saving |
|---|---:|---:|---:|---:|
| 2:1, 124-byte corpus | 142 chars / 142 bytes | 126 chars / 250 bytes | 16 | -108 |
| 3:1 CRT, 186-byte corpus | 204 chars / 204 bytes | 175 chars / 360 bytes | 29 | -156 |

Negative byte savings mean that the packed source is larger.

## Entry metadata

- **Entry title:** Unicode character packing
- **Status:** `compiled`
- **Categories:** `obscure`, `characters-and-unicode`, `data-packing-and-lookups`
- **Mechanisms:** `encoding`, `number-theory`, `representation`
- **Minimum C#:** 1.0 for 2:1; `Rune` enumeration requires a compatible modern .NET runtime
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Large for character scoring; usually negative for UTF-8 byte scoring
- **Sources:**
  - <https://code.golf/about>
  - <https://code.golf/wiki/langs/python>
  - <https://code.golf/wiki/langs/ruby>
  - <https://code.golf/wiki/langs/cpp>
  - <https://codegolf.stackexchange.com/questions/287822/extract-source-from-tio-link>
  - <https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction>
  - <https://learn.microsoft.com/dotnet/api/system.text.stringenumerableextensions.enumeraterunes>
  - <https://www.unicode.org/versions/Unicode17.0.0/UnicodeStandard-17.0.pdf>
