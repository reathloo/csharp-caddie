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

## Tested anchor: Look-and-Say runs

The repository's [Look-and-Say autopsy](../../combinations/look-and-say-regex-autopsy.md)
provides a complete measured example.

### Baseline

```csharp
var s="1";for(int n=0;n<20;n++){Console.WriteLine(s);var t="";for(int i=0;i<s.Length;){int j=i;while(j<s.Length&&s[j]==s[i])j++;t+=j-i+""+s[i];i=j;}s=t;}
```

The inner scanner owns four separate responsibilities: find a run boundary,
measure the run, recover its digit, and append the replacement.

### Golfed variant

```csharp
for(var(s,n)=("1",20);n-->0;s=System.Text.RegularExpressions.Regex.Replace(s,@"(.)\1*",m=>m.Length+""+(m+"")[0]))Console.WriteLine(s);
```

The pattern `(.)\1*` consumes one maximal run. `Regex.Replace` advances across
all non-overlapping matches and rebuilds the result, while the evaluator maps
each match to its length and repeated character. The complete route also packs
the outer state into the `for` header and uses full qualification instead of a
single-use import; those later savings must not be attributed to regex alone.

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

For `111221`, grouping all equal characters produces counts for `1` and `2`
without preserving the two separate runs of `1`. Look-and-Say requires
`31 22 11`, not a global frequency table. The regex route works specifically
because `(.)\1*` consumes adjacent copies and then continues after that run.

Moving the replacement before `Console.WriteLine` is another failure: the
program prints terms 2 through 21 instead of terms 1 through 20. A transducer
does not remove the need to prove the observation order around it.

## Combination routes

- Put the transition in a [`for` iterator](side-effect-expression-weaving.md)
  when the body must observe the old state first.
- Compare import, qualification, and cached access using
  [break-even aliasing](break-even-aliasing.md).
- Use [tuple expression sequencing](tuple-expression-sequencing.md) only when
  several evaluator effects must remain in one expression.
- Preserve a direct scanner as the differential oracle for the regex candidate.
- Compare regex with [pass fusion and streaming](../../problem-solving/patterns/pass-fusion-and-streaming.md);
  both can remove an intermediate representation, but their effect ordering
  differs.

## Verification

The exact Baseline and Golfed variant above are registered in
[`verification/cases.json`](../../../verification/cases.json). Under C# 14 and
`net10.0`, both complete programs produce the same 20 output lines, exit code,
stdout, and stderr. This establishes the fixed Look-and-Say case only; it does
not establish a general break-even for regex transducers or any of the
.NET-specific candidates listed above.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Explicit run scanner | program | 153 | 153 |
| Regex stage before later loop/qualification reductions | program | 146 | 146 |
| Final Golfed variant | program | 134 | 134 |
| Complete-route saving | program | 19 | 19 |

The regex substitution itself accounts for the first 7-character reduction.
The remaining 12 characters come from loop-state packing, shorter match-text
access, and import break-even decisions documented in the autopsy.

## Entry metadata

- **Entry title:** Regex transducers as whole algorithms
- **Status:** `tested` ([status model](../../reference/status-model.md))
- **Categories:** `advanced-and-obscure`, `strings-and-text`, `algorithmic-transformations`
- **Mechanisms:** `regex-transducer`, `match-evaluator`, `library-sublanguage`, `pass-fusion`
- **Minimum C#:** 3.0 for lambda-based `MatchEvaluator`
- **Minimum runtime:** .NET Framework 3.5 or compatible .NET
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Structural when one call replaces scanning and rebuilding
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.matchevaluator>
  - <https://learn.microsoft.com/dotnet/standard/base-types/grouping-constructs-in-regular-expressions>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regexoptions>
