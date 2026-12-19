# Packing optimizer research plan

This plan defines a future tool for finding **complete-source** packing wins in
C#. The repository remains documentation-first; this page does not claim that
an optimizer has been implemented.

## Research question

Given a C# submission, a measurement profile, and a set of behavior-preserving
data representations, can a search tool produce the shortest verified source
candidate rather than merely the smallest encoded payload?

The objective function must include:

```text
carrier + decoder + escaping + imports + declarations + use-site adaptation
```

Characters and UTF-8 bytes are separate objectives. A candidate can win one
and lose the other.

## Candidate pipeline

```text
exact baseline
  → locate eligible literals or tables
  → generate representation candidates
  → generate matching decoders
  → reject lexical and Unicode hazards
  → compile
  → compare behavior
  → measure exact submitted source
  → retain the Pareto frontier
```

The unchanged baseline is always a candidate. If no transformation beats it,
the correct result is “do not pack”.

## Measurement profile

Every run needs an explicit profile:

- counted scope: expression, function, or complete program;
- score: Unicode scalars, UTF-8 bytes, or both;
- source encoding, BOM, and line-ending rules;
- supplied imports, wrapper, and entry point;
- compiler, language version, runtime, and permitted packages;
- valid input domain and accepted output flexibility.

Without this profile, break-even claims are not reproducible.

## Initial codec set

### Reference candidates

- unchanged raw literal;
- direct string lookup;
- integer or `char` fields with shifts and masks.

### Character-score candidates

- 2:1 byte-to-BMP packing;
- 3:1 printable-ASCII CRT packing;
- base-N digits stored as Unicode scalars;
- shared decoder across several literals.

### Library-decoder candidates

- base-2, base-8, and base-16 expansion through `Convert.ToString`;
- stable enum or type metadata when it exactly replaces embedded names;
- format strings that generate padding, signs, separators, or repeated shape;

### Structure-aware candidates

- delta and zigzag encoding;
- run-length encoding;
- dictionary and shared-prefix encoding;
- bitsets and fixed-width fields;
- generated arithmetic or periodic sequences.
- `BigInteger` base digits used as simultaneously updated state lanes.

Huffman or arithmetic coding should enter only after simpler codecs because
their model and decoder overhead are usually too large for golf-sized inputs.

## Source-aware compression search

The two Google Code Golf 2025 writeups document a stronger objective than
compressing the shortest raw program. Their tooling searched transformations
whose *compressed submission* became shorter, including variable renaming and
deliberately increasing repetition. The first-place writeup also describes a
dynamic program that re-encodes a compressed payload against an existing
Huffman tree while charging source-literal escaping costs.

For a C# optimizer, this yields testable rules:

- minimize the emitted carrier plus decoder, not the uncompressed input;
- include delimiter, backslash, control-character, and source-encoding costs in
  each encoded symbol's weight;
- allow a longer raw candidate to survive when its encoded result is shorter;
- search identifier assignments against final encoded size when identifiers
  remain in the compressed payload; and
- retain the unchanged source because compression has a measurable break-even
  point and ordinary C# supplies no short general-purpose `eval`.

The writeups report that their Python wrapper became competitive around 200
bytes in that specific competition environment. That threshold is reported
Python evidence, not a C# break-even claim.

Luke Gustafson's first-place retrospective independently makes the same
objective concrete. The compressor charged escape sequences in the Python
source representation, searched stronger DEFLATE encodings, and renamed
variables according to the final compressed result. Once compression won,
repetition could become cheaper than a locally shorter raw spelling. Its
reported roughly 200-byte crossover is again specific to Python's short
`zlib` plus `exec` wrapper and Latin-1 source option; C# has no corresponding
general evaluator in the ordinary submission profile.

The associated first-place repository at commit
`9a5d156eabdc35732688751c091bf57277f70c21` exposes a more precise carrier
search. It parses the compressor's dynamic Huffman trees, enumerates literal
and LZ77 back-reference transitions, and uses dynamic programming whose state
includes the partially emitted byte and the previous source byte. The edge
cost charges escapes caused by NUL, newline, backslash, and the chosen quote
delimiter. It also compares multiple DEFLATE levels and quote delimiters and
leaves files below the measured packing win uncompressed.

That design transfers directly to Caddie Pack's architecture even though its
Python wrapper does not: decoder state must contain every fact that changes the
future *source spelling cost*, not only decompressor state. For a C# literal,
the analogous state includes literal form, delimiter/quote runs, backslashes,
control characters, and UTF-8 width.

The public bronze-medalist repository makes several search operators directly
inspectable at commit `7d6078149963948828617011fdc017b92bc0e684`:

- it compares the unchanged program with several DEFLATE/Zopfli encodings;
- it prices escaped control bytes and alternative string delimiters rather than
  ranking the raw compressed stream alone;
- it tries short harmless prefixes and suffixes because extra uncompressed
  bytes can still produce a shorter encoded literal;
- it permutes one-character identifiers, preferring characters already common
  in the source, and ranks the final compressed submission.

These are not raw-source C# golfing rules. They transfer only when the declared
score is compressed size or when a C# carrier already embeds compressed data
and pays the literal's escaping cost. A future Caddie Pack experiment can still
test the last three operators on fixed data: search padding, compressor input,
delimiter, and emitted decoder together, then allow the original literal to
win. No C# saving is claimed until such a complete candidate compiles and
round-trips under the target profile.

Luke G's variable-rate Unicode packer supplies a second source-aware model: a
dynamic program chooses among packing transitions because greedily maximizing
payload density does not necessarily minimize the resulting source. His UTF-8
capacity analysis concerns score-unit limits; a C# implementation still needs
to price UTF-16 literal semantics, scalar validity, escaping, and its decoder.

## Practical priority by method

| Method | Promising input shape | Main C# cost or failure mode | Priority |
|---|---|---|---|
| fixed bit fields | small integers with known widths | masks, shifts, signedness | high |
| 2:1 Unicode | long byte data under character scoring | expands printable ASCII in UTF-8 | high for chars |
| 3:1 CRT or base-N | long restricted alphabets under character scoring | `Rune` iteration and scalar hazards | high for chars |
| delta encoding | ordered values with small differences | first value and accumulation state | medium-high |
| run-length encoding | long or repeated runs | count delimiters and expansion loop | medium |
| dictionary/shared prefix | repeated long fragments | indices and join logic | medium |
| `BigInteger` base-N | many digits and an already cheap numeric decoder | type/import and division overhead | experimental |
| Huffman | highly skewed data with an implicit or reusable tree | tree/model normally erases the payload win | low |
| arithmetic coding | very long data with a reusable model | large stateful decoder | very low |
| packed source plus runtime evaluation | an environment that already supplies evaluation | ordinary C# has no short `eval` | environment-only |

This ranking is a search order, not a claim that a codec always wins. Formula
generation, symmetry, or a synthesized finite-domain map should be tested
before generic compression.

## Unicode and lexical validator

Before compilation, reject candidates containing:

- surrogate code points;
- unescaped literal delimiters or backslashes;
- raw newlines and forbidden control characters;
- scalars changed by the configured normalization policy;
- bidi controls or invisible formatting characters unless explicitly allowed;
- an incomplete group that the decoder cannot distinguish;
- code-point iteration decoded accidentally as UTF-16 `char` iteration.

The report should explain each rejection. Silent filtering would make the
search hard to audit.

## Verification contract

For every retained candidate:

1. write the exact generated source using UTF-8 without BOM;
2. compile it with the declared compiler profile;
3. run the baseline and candidate across the declared test domain;
4. compare raw output bytes, exit behavior, and required side effects;
5. independently count source scalars and UTF-8 bytes;
6. store the generator parameters and decoder variant.

Finite domains should be exhausted. Larger domains need boundary cases,
randomized differential tests, and challenge-specific examples. Compilation
alone proves syntax, not equivalence.

## Search output

Return a small Pareto set rather than one ambiguous winner:

| Candidate | Characters | UTF-8 bytes | Decoder | Verification |
|---|---:|---:|---|---|
| raw baseline | exact | exact | none | baseline |
| best character score | exact | exact | named codec | passed/failed |
| best byte score | exact | exact | named codec | passed/failed |

Also report break-even length, assumptions, rejected hazards, and the first
counterexample for any failed candidate.

## Implementation stages

1. Build the exact dual-unit source measurer and profile format.
2. Add pure encoders/decoders for raw, 2:1, 3:1 CRT, and fixed-width packing.
3. Add lexical/scalar validation and round-trip property tests.
4. Generate complete C# candidates from explicit literal inputs.
5. Compile and differentially execute candidates in an isolated harness.
6. Add structure-aware codecs and decoder-expression search.
7. Compare outputs through a Pareto frontier and emit a reproducible report.

Do not begin with automatic rewriting of arbitrary C# syntax. Explicit data
inputs make correctness, source accounting, and failure reporting tractable.

## Open research questions

- Which decoder shapes are shortest for output, indexing, and repeated reuse?
- Can safe BMP-only residue systems approach 3:1 density without `Rune` cost?
- When does a shared decoder make several individually losing literals win?
- Can a solver co-design moduli, alphabet offsets, and a C# decoder?
- Which challenge platforms preserve unusual source scalars byte for byte?
- How often does a formula or synthesized hash dominate every packed carrier?

## Sources and starting points

- [Unicode character packing technique](../techniques/obscure/unicode-character-packing.md)
- [code.golf scoring rules](https://code.golf/about)
- [Python 2:1 and 3:1 packers](https://code.golf/wiki/langs/python)
- [Ruby packing variants](https://code.golf/wiki/langs/ruby)
- [.NET character encoding introduction](https://learn.microsoft.com/dotnet/standard/base-types/character-encoding-introduction)
- [`Encoding.GetByteCount`](https://learn.microsoft.com/dotnet/api/system.text.encoding.getbytecount)
- [`Rune`](https://learn.microsoft.com/dotnet/api/system.text.rune)
- [Google Code Golf 2025 first-place writeup](https://www.kaggle.com/competitions/google-code-golf-2025/writeups/cgi)
- [Google Code Golf 2025 second-place writeup](https://www.kaggle.com/competitions/google-code-golf-2025/writeups/solution)
- [Public bronze-medalist compressor and search repository](https://github.com/xsot/google-code-golf-2025/tree/7d6078149963948828617011fdc017b92bc0e684)
- [Compression search implementation](https://github.com/xsot/google-code-golf-2025/blob/7d6078149963948828617011fdc017b92bc0e684/C_compression.py)
- [First-place compressor repository at the inspected commit](https://github.com/Seek64/NeurIPS-Code-Golf-2025/tree/9a5d156eabdc35732688751c091bf57277f70c21)
- [Escape-aware DEFLATE re-encoder](https://github.com/Seek64/NeurIPS-Code-Golf-2025/blob/9a5d156eabdc35732688751c091bf57277f70c21/reencoder.py)
- [Luke G: code-golf articles](https://www.luke-g.com/code-golf-articles/)
- [Luke Gustafson: Google Code Golf 2025, part 2 — source-aware compression](https://www.luke-g.com/the-2025-google-code-golf-championship-part-2/)
