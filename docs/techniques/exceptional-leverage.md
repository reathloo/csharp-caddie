# Exceptional leverage

This page is the short list of CSharp Caddie's most unusual, structurally
powerful techniques. These are not ordinary syntax shortcuts. Each highlighted
mechanism can remove a table, loop, data structure, algorithmic phase, or large
literal when its constraints match the challenge.

> [!IMPORTANT]
> The measurements below use different scopes and cannot be ranked as one
> leaderboard. A function saving is not directly comparable with an expression
> or complete-program saving. Follow the linked entry before reusing a result.

## Proven structural wins

| Mechanism | What disappears | Demonstrated result | Evidence |
|---|---|---:|---|
| [Runtime metadata as data](advanced-and-obscure/runtime-metadata-as-data.md) | embedded names or lookup data | 152 → 63 bytes, program | `compiled` |
| [Search-synthesized hashes](advanced-and-obscure/search-synthesized-hash-lookups.md) | branches or a finite mapping table | 118 → 32 bytes, expression | `compiled` |
| [BigInteger digit-vector DP](advanced-and-obscure/big-integer-digit-vectorization.md) | DP array and per-state update loops | 158 → 112 bytes, function | `tested` |
| [Algebraic state encodings](advanced-and-obscure/algebraic-state-encodings.md) | transition table | 141 → 99 bytes, function | `tested` |
| [Base conversion as decompression](advanced-and-obscure/base-conversion-decompression.md) | raw structured digit payload | 81 → 54 bytes, program | `compiled` |
| [Conservation-law counting](../problem-solving/patterns/conservation-law-counting.md) | event-by-event simulation | 86 → 74 bytes, function | `tested` |
| [Equivalent-output search](../problem-solving/patterns/equivalent-output-search.md) | unnecessary canonicalization | 64 → 56 bytes, function | `tested` |
| [Regex transducers](advanced-and-obscure/regex-transducers.md) | manual run scanning and next-state construction | 153 → 146 bytes, program stage | `compiled` |
| [LINQ terminal loop shells](advanced-and-obscure/linq-terminal-operators-as-loop-shells.md) | read-only iteration variable and explicit copy | 80 → 73 bytes, program | `tested` |
| [Telescoping state differences](advanced-and-obscure/telescoping-state-differences.md) | previous-state local and explicit accumulator | 79 → 40 bytes, function | `tested` |

### Why these mechanisms matter

- **Runtime metadata** treats the framework as a preinstalled dictionary.
- **Synthesized hashes** search offline for arithmetic that replaces an entire
  finite decision structure.
- **Digit-vector DP** turns positional digits of one `BigInteger` into parallel
  state lanes, so one arithmetic operation replaces a loop over the vector.
- **Algebraic state encoding** relabels states until a lookup table becomes a
  modular or bitwise recurrence.
- **Base conversion** delegates decompression to a short library call already
  present in the runtime.
- **Conservation laws** count events from a fixed change in potential instead
  of simulating them.
- **Equivalent-output search** removes work the validator never required.
- **Regex transducers** let one engine operation recognize, traverse, and
  rebuild structured text.
- **Terminal loop shells** use an operator's enumeration and writable lambda
  parameter even when its nominal aggregate is irrelevant.
- **Telescoping state differences** make each mutation return `old-new`, so
  adjacent states cancel inside one aggregate.

These are reusable ways of changing the computation, not isolated spellings of
one solution.

## A separate character-count superpower

[Unicode character packing](advanced-and-obscure/unicode-character-packing.md)
stores two or three payload values in one Unicode source scalar. The tested
3:1 example reduces a complete program from 204 to 175 source characters.

That same example grows from 204 to 360 UTF-8 bytes. Unicode packing is
therefore exceptional for a **character-counted** contest but normally harmful
on a UTF-8 **byte** leaderboard. The scoring rule is part of the technique.

## Rare compiler and runtime leverage

The following mechanisms are not necessarily the largest measured wins, but
they expose behaviors most C# programmers would never use deliberately:

| Mechanism | Unusual leverage | Main risk |
|---|---|---|
| [`void` calls as false predicates](advanced-and-obscure/void-calls-as-false-predicates.md) | a compiler-specific expression classification turns a side effect into a predicate | compiler and environment dependent |
| [Pattern captures as temporaries](advanced-and-obscure/pattern-captures-as-temporaries.md) | a value is bound inside a Boolean expression without a local declaration | definite-assignment and scope constraints |
| [Tuple expression sequencing](advanced-and-obscure/tuple-expression-sequencing.md) | ordered side effects and one selected result share a single expression | evaluation-order dependence |
| [`dynamic` declaration compression](advanced-and-obscure/dynamic-declaration-compression.md) | unrelated runtime types share one short declaration form | runtime binding and return-type changes |
| [Exception-terminated iteration](advanced-and-obscure/exception-terminated-iteration.md) | an exception replaces a length test and loop bound | wrapper and exception-cost dependence |
| [Numeric-domain abuse](advanced-and-obscure/numeric-domain-abuse.md) | NaN, overflow, masking, or signed behavior carries control state | narrow numeric domain |
| [Unsafe pointer sentinels](advanced-and-obscure/unsafe-pointer-sentinels.md) | a terminator replaces managed indexing and bounds checks | unsafe context and memory assumptions |

Treat these as specialist tools. Their constraints are often more important
than their local byte saving.

## Choose by the structure you want to erase

| Dominant source cost | First mechanism to investigate |
|---|---|
| fixed names or labels | runtime metadata, then synthesized hashes |
| a small transition table | algebraic state encoding |
| a bounded nonnegative DP vector | `BigInteger` digit-vector DP |
| repeated event simulation | a conservation law or potential function |
| sorting or canonical output | equivalent-output search |
| a long binary/octal/hex payload | base-conversion decompression |
| long data on a character leaderboard | Unicode character packing |
| several effects forced into one expression | pattern capture or tuple sequencing |
| a scanner and builder follow the same text boundaries | regex transducer |
| several variables repeat recoverable state | state-role fusion |
| a loop needs a writable element or already computes a terminal scalar | LINQ terminal loop shell |
| a transition scan adds adjacent old/new differences | telescoping state differences |

If none applies, use the [problem-solving map](../problem-solving/README.md)
before spending time on local syntax.

## What is not promoted here

A clever-looking expression is not enough. This page excludes:

- familiar local substitutions with no structural effect;
- ideas that have not demonstrated a C# saving;
- measurements that compare different behavior or different source scopes;
- environment tricks without an explicit compiler/runtime boundary;
- research hypotheses presented as established techniques.

Promising but unproven mechanisms remain in the
[high-leverage research map](../../research/high-leverage-mechanisms.md). The
[complete catalog](catalog.md) contains both foundational and specialist
entries.
