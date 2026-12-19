# Regex transducers as whole algorithms

> **Level:** Expert · **Applicability:** Structured Text · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

`Regex.Replace` with a replacement evaluator can collapse recognition,
iteration, capture extraction, and output construction into one library call.
The useful comparison is therefore not “regex versus one condition,” but the
complete call shape versus the scanner, state, and builder it removes.

## Recognition signal

Investigate a regex transducer when the program repeatedly performs most of
these operations over the same text:

- locate maximal runs, tokens, delimiters, or context-dependent boundaries;
- expose one or more pieces of every match;
- transform each complete match independently;
- concatenate transformed and untouched regions in input order;
- use only information available in the match or a very small captured state.

A regex is much less likely to win when it replaces only one comparison, needs
extensive escaping, or still leaves a separate traversal and output builder.

## Think in transducer components

Evaluate the regex candidate as four coupled parts:

| Component | Work it may replace | Source cost it introduces |
|---|---|---|
| pattern | boundary detection, branching, tokenization | literal delimiters and escaping |
| match engine | traversal and iteration | `Regex` access and method name |
| captures | temporary substrings, lengths, positions | group syntax and access expressions |
| replacement | output construction or state transition | template or evaluator delegate |

Optimizing one part independently can make the complete program longer. A
shorter pattern that needs a longer evaluator, for example, is not a win unless
the whole submitted source shrinks.

## Choose the cheapest replacement shape

### Constant or template replacement

Use a replacement string when captures and literal text alone describe the
result. `$1`, `$&`, and related replacement tokens form a second compact
language, but both C# string escaping and replacement-language escaping count.

This shape avoids a delegate. It cannot perform arithmetic on `Match.Length`,
update external state, or choose arbitrary output from computed values.

### `MatchEvaluator` replacement

An evaluator is valuable when the match already supplies several otherwise
expensive values:

- `m.Length` replaces an explicit boundary subtraction;
- `m.Index` replaces a separately maintained position;
- groups expose selected fragments;
- `(m+"")` obtains the complete matched text through string conversion;
- a captured outer variable can carry state between evaluator invocations.

Stateful evaluators are order-sensitive. They rely on the engine's documented
match order, and the evaluator observes matches from the original input of that
replacement pass. Text returned for one match is not rescanned during the same
call.

### Matches as a traversal

`Matches`, `Split`, and replacement can each remove a hand-written scanner, but
they expose different result shapes. Count the terminal enumeration,
materialization, separators, and conversion back to the required output. A
short pattern does not compensate for an expensive consumer.

## .NET-specific search candidates

The following features can move more state into the regex engine, but this page
does not claim that they beat ordinary C# at complete-program scope.

| Candidate | Potential leverage | Required proof before promotion |
|---|---|---|
| capture history | repeated captures retain a `Captures` collection, which may replace a separate token list | complete call plus capture access beats the direct representation |
| balancing groups | subtracting one capture stack from another can recognize some nested or counted structures | exact .NET pattern, failure domain, and decoder are measured |
| lookaround | tests context without consuming it, sometimes removing a second pass | zero-width behavior and overlap requirements match the challenge |
| `RightToLeft` | visits matches from the opposite direction and may remove an explicit reversal | option-construction cost and output order are included |
| backreferences | express equality with an earlier capture and can detect runs or repeated fragments | backtracking and domain constraints remain within the judge profile |

These are hypothesis generators, not automatic wins. Balancing groups and
capture-history access are particularly easy to make longer than a direct loop.

## Engine state available to the program

### Capture history

For a quantified capturing group, `Group.Value` exposes the last successful
capture while `Group.Captures` retains the capture history in the ordinary
backtracking engine. That history can sometimes replace a token list or explicit
stack. It is not preserved under `RegexOptions.NonBacktracking`, where capture
loops expose only the last capture.

### Balancing groups and conditionals

The .NET-only form `(?<a-b>...)` subtracts the most recent capture of `b`, can
capture the intervening range in `a`, and fails when `b` is empty. A capture
collection can therefore act as a counter or restricted stack for nesting and
equal-count conditions. It is not an arbitrary value stack. The pattern must
also test for leftover captures when the contract requires balance.

Conditionals `(?(name)yes|no)` branch on capture existence. They can test stack
emptiness inside the pattern, but their syntax and backtracking alternatives
must beat an ordinary C# branch at complete scope.

### Backreferences

Backreferences compare with the most recent capture and can express repeated
fragments or runs whose content is not known in advance. An unmatched group
makes its backreference fail. Numeric forms can also be confused with octal
escapes; named groups make the intent clearer but cost more source.

## Traversal controls

The `\G` anchor requires the next match to begin where the previous match ended,
allowing a tokenizer to reject gaps without maintaining a separate index.

`RightToLeft` changes both search direction and pattern evaluation direction;
lookaround keeps its own logical direction. It cannot be enabled inline and
therefore pays an options argument. Treat “removes `Reverse`” as a candidate,
not a conclusion, and test the order observed by a stateful `MatchEvaluator`.

## Output sublanguage

Replacement strings support captures and context tokens including `$1`,
`${name}`, `$&` (match), ``$` `` (prefix), `$'` (suffix), `$+` (last captured
group), and `$_` (whole input). Pattern escaping, C# literal escaping, and
replacement escaping are separate cost layers.

`Regex.Split` includes captured delimiters in its output and can emit empty
elements for adjacent matches. That can combine splitting and extraction, or
silently create a different result shape.

## Engine-mode compatibility

| Mechanism | Ordinary backtracking | `RightToLeft` | `NonBacktracking` |
|---|---|---|---|
| capture history | all captures | order-sensitive | last capture only |
| backreferences | supported | changed evaluation direction | unsupported |
| balancing groups | supported | order-sensitive | unsupported |
| lookaround/conditionals | supported | direction-sensitive | unsupported |
| `\G` | supported | direction-sensitive | unsupported |

`NonBacktracking` can give predictable linear-time behavior, but it removes most
of the stateful mechanisms investigated here. Engine choice is semantic, not
merely a performance flag.

## Complete-source cost ledger

```text
pattern + C# escaping + Regex access/import + options
+ replacement template or evaluator + capture consumer
+ materialization + output adaptation
```

Required experiments include empty input, adjacent and overlapping matches,
failed optional groups, nested unbalanced input, left/right traversal order,
Unicode code units versus scalars, and a long near-match that exercises the
timeout boundary. Preserve a direct scanner as the oracle.

## Constraints and failure boundaries

- Replacement normally processes non-overlapping matches. A task that requires
  every overlapping occurrence needs a lookahead or another algorithm.
- Global grouping is not run grouping. `GroupBy` or a regex that ignores
  adjacency merges equal values from different regions.
- Pattern, C# literal, and replacement syntax have separate escaping rules.
- `.` and character classes depend on options and Unicode semantics; a code
  unit, scalar value, and displayed glyph are not interchangeable.
- Captured outer state makes evaluator order observable and can prevent safe
  parallel or reordered evaluation.
- Catastrophic backtracking can violate a platform timeout even when the source
  is short. Runtime cost is irrelevant only until the judge rejects the run.
- Namespace imports, qualification, an allocated `Regex`, and options belong to
  the measured scope.

## Counterexamples

For `aaabbaca`, grouping all equal characters loses the distinction between
separate runs of `a`. A run transducer must preserve adjacency rather than only
global frequencies. Moving a transformation before an observation is another
failure whenever the baseline observes the old state first.

## Combination routes

- Put the transition in a [`for` iterator](../obscure/side-effect-expression-weaving.md)
  when the body must observe the old state first.
- Compare import, qualification, and cached access using
  [break-even aliasing](break-even-aliasing.md).
- Use [tuple expression sequencing](../obscure/tuple-expression-sequencing.md) only when
  several evaluator effects must remain in one expression.
- Preserve a direct scanner as the differential oracle for the regex candidate.
- Compare regex with [pass fusion and streaming](../foundations/pass-fusion-and-streaming.md);
  both can remove an intermediate representation, but their effect ordering
  differs.

## Evidence boundary

The .NET API semantics below are source-backed, but this page no longer embeds
a complete challenge solution. A measured promotion needs an independently
constructed Baseline/Golfed pair in the central registry.

## Entry metadata

- **Entry title:** Regex transducers as whole algorithms
- **Status:** `draft` ([status model](../../reference/status-model.md))
- **Categories:** `advanced`, `strings-and-text`, `algorithmic-transformations`
- **Mechanisms:** `regex-transducer`, `match-evaluator`, `library-sublanguage`, `pass-fusion`
- **Minimum C#:** 3.0 for lambda-based `MatchEvaluator`
- **Minimum runtime:** .NET Framework 3.5 or compatible .NET
- **Reference environment:** Technique dependent
- **Measurement scopes:** Function or program
- **Typical impact:** Structural when one call replaces scanning and rebuilding
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.matchevaluator>
  - <https://learn.microsoft.com/dotnet/standard/base-types/grouping-constructs-in-regular-expressions>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regexoptions>
  - <https://learn.microsoft.com/dotnet/standard/base-types/regular-expression-options#right-to-left-mode>
  - <https://learn.microsoft.com/dotnet/standard/base-types/backreference-constructs-in-regular-expressions>
  - <https://learn.microsoft.com/dotnet/standard/base-types/substitutions-in-regular-expressions>
  - <https://learn.microsoft.com/dotnet/standard/base-types/anchors-in-regular-expressions>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.split>
  - <https://learn.microsoft.com/dotnet/standard/base-types/backtracking-in-regular-expressions>
