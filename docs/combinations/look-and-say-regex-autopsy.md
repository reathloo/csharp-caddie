# Look-and-Say: replace run scanning with a regex transducer

> **Scope:** Complete top-level program · **Status:** Tested · **Reference environment:** C# 14 / .NET 10

This autopsy follows one reproducible route from an explicit run scanner to a
shorter regex-based program. It demonstrates the editorial format and several
structural decisions; it does **not** claim that 134 characters is the shortest
possible C# solution.

## Challenge contract

- **Input:** None
- **Output:** The first 20 terms of Look-and-Say, starting with `1`, one per line
- **Transition:** Replace every maximal run by its decimal length followed by
  the repeated digit
- **Submission form:** Complete top-level C# program
- **Scoring:** ASCII characters and UTF-8 bytes

The sequence begins `1`, `11`, `21`, `1211`, `111221`, `312211`. OEIS records
this definition as A005150.

## Stage 0 — explicit run scanner

```csharp
var s="1";for(int n=0;n<20;n++){Console.WriteLine(s);var t="";for(int i=0;i<s.Length;){int j=i;while(j<s.Length&&s[j]==s[i])j++;t+=j-i+""+s[i];i=j;}s=t;}
```

The outer loop prints one term and constructs the next. The inner loop advances
`j` to the first different digit, appends the run length and digit, then resumes
at the next run.

This is a useful oracle because every state transition is explicit, but most of
the source is run-boundary management: `i`, `j`, the equality loop, and manual
string accumulation.

## Bottleneck map

| Source cost | Why it exists | Candidate direction |
|---|---|---|
| nested scan | find maximal equal-digit runs | regex backreference |
| separate next-term variable | build the next state | replacement result becomes state |
| outer-loop scaffolding | print exactly 20 terms | pack state into `for` sections |
| namespace import | access `Regex` once | compare full qualification |
| `Match.Value[0]` | recover the run digit | use the match's string conversion |

## Stage 1 — let regex identify complete runs

```csharp
using System.Text.RegularExpressions;var s="1";for(int n=0;n<20;n++){Console.WriteLine(s);s=Regex.Replace(s,@"(.)\1*",m=>m.Length+""+m.Value[0]);}
```

The pattern `(.)\1*` matches one character followed by every immediately
repeated copy of that character. Because replacement proceeds across the input,
each match is one maximal run. The evaluator returns the match length followed
by the first matched character.

This replaces the entire inner algorithm with a regex transducer. It is not
merely a shorter spelling of the scanner: matching, grouping, run length, and
next-string construction now belong to one library operation.

## Stage 2 — make the loop carry all outer state

```csharp
using System.Text.RegularExpressions;for(var(s,n)=("1",20);n-->0;s=Regex.Replace(s,@"(.)\1*",m=>m.Length+""+m.Value[0]))Console.WriteLine(s);
```

The initializer declares both the current term and remaining count through a
tuple deconstruction. The condition `n-->0` is parsed as `n-- > 0`: it tests the
old value and consumes one iteration. The iterator computes the next term only
after the current term has been printed.

This ordering is essential. Moving replacement before the body would skip the
initial `1` and print the second through twenty-first terms instead.

## Stage 3 — shorten first-character extraction

```csharp
using System.Text.RegularExpressions;for(var(s,n)=("1",20);n-->0;s=Regex.Replace(s,@"(.)\1*",m=>m.Length+""+(m+"")[0]))Console.WriteLine(s);
```

Concatenating a `Match` with an empty string obtains its matched text through
string conversion. Indexing `(m+"")[0]` is one character shorter than
`m.Value[0]` in this exact expression. Parentheses are required before indexing.

## Stage 4 — remove a single-use import

```csharp
for(var(s,n)=("1",20);n-->0;s=System.Text.RegularExpressions.Regex.Replace(s,@"(.)\1*",m=>m.Length+""+(m+"")[0]))Console.WriteLine(s);
```

The namespace is needed only once. Fully qualifying that single call is six
characters cheaper than paying for the `using` directive and then spelling
`Regex.`. This conclusion reverses as soon as enough qualified uses amortize an
import or alias.

## Transformation log

| Stage | Structural change | Characters | UTF-8 bytes | Saving from previous |
|---:|---|---:|---:|---:|
| 0 | Explicit nested scanner | 153 | 153 | — |
| 1 | Regex performs run detection and rebuilding | 146 | 146 | 7 |
| 2 | Tuple state and `for`-section transition | 141 | 141 | 5 |
| 3 | Match string conversion replaces `.Value` | 140 | 140 | 1 |
| 4 | Full qualification replaces one-use import | 134 | 134 | 6 |

The documented route saves 19 characters, or about 12.4% of the explicit
baseline. The largest conceptual change is Stage 1 even though later language
and environment decisions contribute another 12 characters.

## Rejected or losing branches

| Candidate | Size | Why it lost or failed |
|---|---:|---|
| `using static ...Regex` plus `Replace` | 147 | the static import is not amortized by one call |
| fully qualified `new Regex(...).Replace` | 139 | instance construction remains longer than static `Replace` |
| global `GroupBy` over characters | invalid | it merges equal digits from different runs |
| replacing before output | wrong sequence | skips the initial term and shifts the output window |

The regex approach also carries runtime and namespace cost. A stronger manual
state machine may eventually beat it; that remains an open optimization branch,
not evidence that the verified route is incorrect.

## Verification

All five complete programs were compiled and executed with .NET SDK 10.0.400
and C# 14. Each produced exactly 20 lines. Their output files had the same
SHA-256 digest, and their first six terms matched the A005150 prefix. Counts
refer to the exact one-line snippets without a trailing newline.

The exact 153-character Baseline and 134-character Golfed variant are also in
the central [verification registry](../../verification/cases.json). The shared
harness compiles both as complete programs, executes them without arguments,
and compares exit code, stdout, and stderr exactly. This reproduces the full
20-line output equivalence; it does not prove that either implementation is
correct beyond this fixed challenge or that 134 is optimal.

## Reusable lessons

- A library call becomes compelling when it replaces several algorithmic phases,
  not merely one loop token.
- Place state transitions according to the required observation timeline.
- Measure imports, aliases, and qualification at complete-program scope.
- A one-character conversion trick matters only after the major structure is
  already competitive.
- Preserve the explicit implementation as a differential-test oracle.

## Related techniques

- [Regex transducers as whole algorithms](../techniques/advanced-and-obscure/regex-transducers.md)
- [Fuse passes and stream results](../problem-solving/patterns/pass-fusion-and-streaming.md)
- [Bounded recurrence state](../problem-solving/patterns/bounded-state-recurrences.md)
- [Tuple expression sequencing](../techniques/advanced-and-obscure/tuple-expression-sequencing.md)
- [Break-even aliasing](../techniques/advanced-and-obscure/break-even-aliasing.md)
- [Strings and text](../techniques/strings-and-text/README.md)

## Autopsy metadata

- **Challenge reference:** [OEIS A005150](https://oeis.org/A005150)
- **Solution provenance:** Independently constructed for C# Caddie
- **Measurement profile:** Complete top-level program, ASCII source, no trailing newline
- **Status:** `tested` ([status model](../reference/status-model.md))
- **Last verified:** 2026-12-09
- **Sources:**
  - <https://oeis.org/A005150>
  - <https://learn.microsoft.com/dotnet/api/system.text.regularexpressions.regex.replace>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements#the-for-statement>
