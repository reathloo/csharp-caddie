# Grammar and recurrence synthesis

[C# Caddie](../README.md) · [Research](README.md) · [Packing optimizer](packing-optimizer.md)

Fixed output and fixed tables should not be treated only as literals waiting
for a generic compressor. A shorter C# program may generate them from a
straight-line grammar, a recurrence, or a simple generator plus sparse
corrections. This page defines the search space and evidence required before
such a candidate becomes an encyclopedia technique.

## Contract first: prefix or generator?

Two superficially similar tasks have different proof obligations:

- **fixed payload:** only the exact required finite prefix must match;
- **variable input:** the generator must be correct for every permitted length
  or index.

A recurrence fitted to 100 observed terms is sufficient for a fixed 100-term
payload when those terms are checked. It does not establish the continuation.
For a variable-length challenge, exhaust the declared finite domain or prove
the recurrence and its arithmetic domain.

## Straight-line grammars

For one fixed string, the relevant grammar is acyclic and produces exactly one
output. Nonterminals name reusable fragments; the start symbol expands to the
payload. This is different from designing a general parser or context-free
language.

Useful candidate generators include:

- repeated-pair replacement such as Re-Pair;
- SEQUITUR-style hierarchical repetition;
- longest repeated substring replacement;
- shared prefix and suffix extraction;
- morphisms or L-system-like repeated rewrites;
- exhaustive enumeration of very small grammars;
- a grammar plus a short literal tail or sparse patch list.

The smallest grammar problem is computationally hard, so a tool must report the
best emitted candidate within its declared search families and limits, not “the
smallest grammar”. Different heuristics must compete because abstract grammar
size is not C# source size.

## Emit C#, not an abstract compression score

Price every generated candidate as:

```text
start carrier
+ rule literals
+ markers and escaping
+ Replace, loop, recursion, or table syntax
+ state and termination
+ output adaptation
```

`String.Replace` returns a new string and replaces all matching occurrences.
In a chain, later calls observe text produced by earlier calls. Rule order is
therefore part of the decoder, and markers must be proven safe against the
terminal alphabet and earlier expansions.

Compare several C# emitters for the same abstract grammar:

- chained `Replace` calls;
- one loop over packed rule pairs;
- destructive updates of two strings;
- recursive expansion of a small rule table;
- direct emission that avoids materializing the final string.

A grammar with fewer symbols can lose because it needs more quotes, commas,
variables, or escaping.

## Recurrence families

Search bounded families whose emitted updates are cheap:

- constant finite differences and polynomial sequences;
- affine recurrences with small coefficients;
- short linear recurrences over an explicitly chosen field;
- XOR/LFSR recurrences for bit sequences;
- quotient, remainder, or overflow-driven transitions;
- a simple recurrence plus a packed correction mask;
- a transition whose old value is output while its new value becomes state.

The full cost is:

```text
seeds + coefficients + modulus + update + loop + output + corrections
```

Berlekamp–Massey finds the shortest linear feedback shift register for an
observed sequence over a field. It does not find the shortest C# program, prove
an integer continuation, or directly apply to unchecked `int` overflow modulo
`2^32`, which is a ring rather than a field.

For golf-sized data, exhaustive search over low order and small textual
coefficients may beat a general recurrence algorithm. Rank candidates by emitted
source and retain the algebraic domain used by the search.

## Failure boundaries

- A marker occurs in the terminal alphabet.
- Rule order expands a marker too early or more than once.
- Overlapping fragments make the intended expansion ambiguous.
- Unicode markers improve character count but worsen UTF-8 bytes.
- Expansion overshoots the required payload length.
- A recurrence matches the training prefix but fails on a permitted later term.
- Coefficients or state overflow under a different numeric type or checked
  context.
- A formula, symmetry, runtime oracle, or direct literal beats the entire
  decoder.

## Experiment pipeline

1. Freeze payload, scoring metric, and whether continuation matters.
2. Measure raw literal, formula, packing, grammar, and recurrence baselines.
3. Generate candidates in several grammar and recurrence families.
4. Emit complete C# for every candidate before ranking it.
5. Reject lexical hazards, marker collisions, and unsupported arithmetic.
6. Compile under the declared profile.
7. Compare exact output bytes for the required domain.
8. Return a character/UTF-8-byte Pareto frontier and preserve losing
   break-even points.

## Promotion gate

This remains a research direction until an independently constructed complete
C# Baseline/Golfed pair demonstrates a saving. A compression ratio, a smaller
abstract grammar, or a fitted recurrence alone is not evidence of a source win.

## Sources

- [Charikar et al., *The Smallest Grammar Problem*](https://doi.org/10.1109/TIT.2005.850116)
- [Nevill-Manning and Witten, *Identifying Hierarchical Structure in Sequences*](https://arxiv.org/abs/cs/9709102)
- [Larsson and Moffat, *Off-line Dictionary-Based Compression*](https://doi.org/10.1109/5.892708)
- [Massey, *Shift-Register Synthesis and BCH Decoding*](https://crypto.stanford.edu/~mironov/cs359/massey.pdf)
- [Microsoft `String.Replace`](https://learn.microsoft.com/dotnet/api/system.string.replace)

