# High-leverage mechanisms beyond local syntax

This research map tracks mechanisms capable of removing whole literals,
algorithms, or canonicalization phases. It separates demonstrated C# wins from
promising ideas that still need a challenge-sized break-even result.

Readers looking only for already demonstrated techniques should start with the
user-facing [Exceptional leverage](../techniques/exceptional-leverage.md)
showcase. This page continues beyond that evidence boundary into candidates and
experiments.

## Promoted after complete-source tests

| Mechanism | Structural effect | Current evidence |
|---|---|---|
| [Unicode character packing](../techniques/obscure/unicode-character-packing.md) | several payload values per source scalar | compiled; character-score win |
| [Base conversion as decompression](../techniques/obscure/base-conversion-decompression.md) | numeric carrier expands into digit text | compiled; 27-byte win |
| [Runtime metadata as data](../techniques/obscure/runtime-metadata-as-data.md) | framework table replaces embedded literal | compiled; 89-byte win |
| [Equivalent-output search](../techniques/advanced/equivalent-output-search.md) | removes unnecessary canonicalization or computation | tested under explicit contract |
| [Algebraic state encodings](../techniques/obscure/algebraic-state-encodings.md) | transition table becomes modular arithmetic | tested; 42-byte win |
| [BigInteger digit-vector DP](../techniques/obscure/big-integer-digit-vectorization.md) | one integer operation updates a DP vector | tested; 46-byte win |
| [Conservation-law counting](../techniques/obscure/conservation-law-counting.md) | event simulation becomes a potential difference | tested; 12-byte win |

## Seed mining: a program-sized dictionary key

Fix a deterministic generator `G` and search offline for a seed `s` whose
output satisfies the challenge validator:

```text
find shortest s such that valid(G(s,input))
```

The submission stores only the seed and generator. This can compress a large
witness when many outputs are valid—for example a construction, layout,
coloring, or test object. It is usually useless for one exact long target: a
32-bit seed cannot select arbitrary high-entropy output of unlimited size.

For C#, `new Random(seed)` is tempting but environment-sensitive. Microsoft
explicitly does not guarantee that the same seed produces the same sequence
across major .NET versions. Promotion therefore requires:

- a pinned runtime profile;
- the exact `Next`/`NextBytes` call sequence;
- a complete-source win over embedding or constructing the witness;
- validator-based testing across every required input;
- a fallback assessment using a tiny explicit recurrence when portability is
  required.

**Status:** high-potential research candidate, not a portable technique claim.

## Grammar and rewrite-system compression

The full search contract, emitter costs, recurrence domains, and promotion gate
are maintained in
[grammar and recurrence synthesis](grammar-and-recurrence-synthesis.md).

A long structured string may have a short straight-line grammar:

```text
seed + rewrite rules + number of expansion rounds
```

Relevant C# carriers include repeated `Replace`, mutually updated strings,
recursive functions, and table-driven symbol expansion. This goes beyond RLE:
the same nonterminal can represent a long repeated fragment at multiple levels.

Finding the globally smallest grammar is computationally hard. The practical
golf search should therefore compare heuristics:

1. repeated-substring replacement;
2. shared prefixes and suffixes;
3. Re-Pair-style frequent pair replacement;
4. L-system or morphism detection;
5. the emitted C# decoder cost after variable naming and loop syntax.

A grammar that is small on paper can lose in C# because every rule needs
punctuation, storage, and an expansion operation. Promotion requires a measured
complete program, not compression ratio alone.

**Status:** research candidate for large structured output.

## Recurrence and finite-difference synthesis

Treat a fixed sequence as observations and search for a small generator:

- constant finite differences and polynomial recurrences;
- short linear recurrences over integers or a modulus;
- LFSR/bit recurrences for Boolean sequences;
- a simple recurrence plus sparse corrections;
- quotient, remainder, or overflow transitions that encode several steps.

Berlekamp–Massey finds a shortest linear recurrence over a field for an
observed sequence. That mathematical recurrence is only a candidate: C# source
cost includes its coefficients, state initialization, loop, modulus, and output
adaptation. For short golf data, exhaustive search over very small coefficients
and orders may beat a general algorithm.

This extends the existing bounded-state pattern from “retain less history” to
“discover a generator instead of storing the data”.

**Status:** research candidate; integrate into the representation optimizer.

## Radix-spaced bitsets

A bitset normally stores membership at bit `x`. If the final result needs the
number of set positions, spacing the lanes in base `B=2^k` can make the digit
sum recoverable as a remainder modulo `B-1`, provided the count cannot reach
`B` and create carries.

Luke Gustafson's LIS derivation combines three steps:

1. express patience-sorting pile tops as a set;
2. replace the smallest qualifying pile using least-significant-set-bit
   arithmetic; and
3. widen the bitset lanes so the final population count is a base-`B` digit sum
   recoverable modulo `B-1`.

The transferable mechanism is not the published Python expression. Search the
state update, lane spacing, and final statistic together. In C#, exponentiation
is not an operator and arbitrary-width lanes generally require `BigInteger`, so
the carrier and decoder costs may erase the arithmetic saving. Promotion needs
a complete C# comparison and a proof that lane values never carry.

**Status:** source-backed representation hypothesis; no C# saving claimed.

## Streaming constant generators

For a fixed prefix of a mathematical constant, compare a stored literal,
`BigInteger` scaling of a series, and a spigot generator. A spigot keeps a
mixed-radix state and emits digits incrementally. The code.golf reference also
documents buffering for series whose next digit is not immediately stable.

This is useful only when the recurrence, precision bound, buffer, and output
loop are collectively shorter than the literal or direct big-number formula.
The finite truncation must be justified for the requested digit count; an
infinite-series identity alone does not prove the emitted prefix.

**Status:** challenge-family research candidate, especially where arbitrary
precision is unavailable or expensive.

## Library sublanguages as alternate programming languages

Some APIs interpret a compact secondary language:

- regular expressions and replacement templates;
- numeric and date/time format strings;
- composite formatting;
- base conversion;
- parser or splitter delimiters.

The leverage comes when the sublanguage performs several phases at once. A
regex can recognize runs, iterate matches, expose captures, and drive output;
a format string can select padding, precision, signs, and separators without
explicit branches.

Search the entire call shape, not only the pattern. Namespace qualification,
escaping, delegates, culture, and conversion back to the required type can
reverse the win.

**Status:** base conversion is demonstrated with an independent example;
systematic cross-API search remains open.

## Runtime-resource harvesting beyond metadata

The offline scanner design and stability tiers are maintained in
[runtime-oracle search](runtime-oracle-search.md).

Further possible dictionaries include invariant culture tables, Unicode data,
known type/member names, and standardized formatting output. Exception text,
assembly versions, paths, and machine state are lower-quality carriers because
they vary with localization or environment.

The research rule is:

```text
short stable key + adaptation < embedded data + ordinary decoder
```

Every candidate needs a stability tier and target-runtime proof. Do not treat
the local machine as an implicit challenge input.

## Prioritized next experiments

1. Build a scanner for BCL enums and stable names, ranked by recovered-output
   bytes per source character.
2. Add base-2/8/16 expansion candidates to the packing optimizer.
3. Add an output-equivalence field and semantic validator to constructed examples.
4. Search order-1 through order-4 recurrences with small coefficients and
   sparse corrections.
5. Prototype repeated-pair grammar discovery, but score emitted C# rather than
   abstract grammar size.
6. Run seed mining only against challenges with many accepted witnesses and a
   pinned runtime.

Product-state enumeration, type-context search, and validator-aware witness
generation have separate experiment contracts in
[product-state encodings](product-state-encodings.md),
[type-context search](type-context-search.md), and
[validator-aware search](validator-aware-search.md).

## Research sources

- [Microsoft `Convert.ToString`](https://learn.microsoft.com/dotnet/api/system.convert.tostring)
- [Microsoft `Enum.GetNames`](https://learn.microsoft.com/dotnet/api/system.enum.getnames)
- [Microsoft `Random` implementation notes](https://learn.microsoft.com/dotnet/fundamentals/runtime-libraries/system-random)
- [Microsoft `Regex.Replace`](https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace)
- [The Smallest Grammar Problem](https://doi.org/10.1109/TIT.2005.850116)
- [Berlekamp–Massey register synthesis notes](https://www.math.ias.edu/~goresky/pdf/algebraic0.pdf)
- [Stochastic Superoptimization](https://arxiv.org/abs/1211.0557)
- [Luke Gustafson, “Longest increasing subsequence in 51 bytes”](https://www.luke-g.com/longest-increasing-subsequence-in-51-bytes/)
- [code.golf spigot algorithms](https://code.golf/wiki/spigot-algorithms)
