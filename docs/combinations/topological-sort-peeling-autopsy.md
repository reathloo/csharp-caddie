# Topological Sort: sink peeling in one string

[C# Caddie](../../README.md) · [Solution studies](README.md) · [Problem-solving map](../problem-solving/README.md)

> **Scope:** Complete top-level program · **Status:** Tested · **Reference environment:** C# 14 / .NET 10

This autopsy reconstructs a route to a tested 141-byte C# program for the
code.golf `topological-sort` hole. It is not a claim that 141 is optimal: the
**reported leaderboard best is 135 bytes**, observed on the live C# bytes table
on 2026-11-30 and not reproduced here. The 135-byte solution was not inspected
or measured for this page.

Evidence markers are used throughout:

- **M** — measured in the supplied local harness, with the number given;
  the 141-byte count was recounted independently for this page.
- **S** — read from the platform source clone at commit
  `915319dd65867128143321123cc584e4c65fb9b8`, cited as `file:line`.
- **R** — reported by another task or an external page, not reproduced here.
- **D** — derived or constructed by reasoning, not measured.

A size is comparable only inside the same program profile
([measurement profiles](../reference/measurement-profiles.md)). All byte
counts below are complete ASCII top-level programs unless a row says otherwise.

## Challenge contract

- **Input:** The program is called **once per run** with all test cases as
  command-line arguments, not once per case. The generator returns
  `outputTests(tests[:mid], tests[mid:])`, so there are two runs; `outputTests`
  puts each case into `Answer.Args` and joins expected answers with `"\n"`.
  (S: `hole/topological-sort.go:87-89`; `hole/0hole.go:107-129`.) The runner
  appends those arguments to the process command line for C#, whose configured
  invocation is `/usr/bin/c-sharp -` with top-level `args` available.
  (S: `hole/play.go:304-318`; `config/data/langs.toml:376-397`.)
- **Required output:** One space-separated topological order per argument, in
  argument order, one line per case. Trailing whitespace on each line and
  trailing empty lines are removed from both stdout and the expected answer by
  `trimPerLine`; leading whitespace on a line is **not** removed. Whitespace-only
  stdout never passes. (S: `hole/play.go:36-42,131-137,380-386`;
  `hole/judges.go:15-17`.) The hole has no custom judge and no multiset
  delimiter, so it receives `defaultJudge` by equality. (S:
  `hole/0hole.go:77-87`; absence of a `judge("topological-sort", …)` registration
  in `hole/`; the hole entry at `config/data/holes.toml:5324-5343` sets no
  delimiter or case-fold option.)
- **Guaranteed domain:** 2–10 nodes, single-digit labels, no isolated nodes,
  and a unique topological order. The generator starts from `rand.Perm(length)`,
  always emits consecutive pairs from that permutation, and adds only forward
  chords. (S: `hole/topological-sort.go:10,44-71,73-75`.) The suite is one static
  case plus, for `n = 2…10` and `a = 0…(n−2)(n−1)/2`, three generated cases.
  (S: `hole/topological-sort.go:75-86`.) That is
  `1 + Σ 3·(((n−2)(n−1)/2)+1) = 388` cases and therefore 194 arguments per run
  (D from those lines and `hole/topological-sort.go:88-89`). The generator uses
  `math/rand/v2` global functions without a fixed seed, so a fresh grading run
  draws different graphs. (S: `hole/topological-sort.go:5,46,51,64`;
  `hole/0hole.go:150-153`.)
- **Permitted submission form:** Complete top-level C# source read from stdin;
  implicit using directives are enabled. (S: `config/data/langs.toml:376-397`;
  [platform profile](../reference/code-golf-platform-profile.md):17,27-48.)
  The local harness used `ImplicitUsings=enable`, `Nullable=disable` and a
  `net10.0` project (M).
- **Scoring:** Two separate tables, `bytes = octet_length(code)` and
  `chars = char_length(code)`, with `scoring` an enum over `('bytes','chars')`.
  (S: `sql/a-schema.sql:118,245-264`.) This program is pure ASCII, so both are
  141 (M).
- **Time budget:** 5 s per run, 10 s under `E2E`, plus a 500 ms deadline grace
  period; a run whose measured time exceeds the base timeout is marked timed
  out. (S: `hole/play.go:27-34,241-245,333-335`.)

## Correct readable baseline

```csharp
foreach(var input in args){var edges=input.Split('\n').Select(line=>line.Split(' ')).ToList();var nodes=edges.SelectMany(edge=>edge).Distinct().ToList();var order=new List<string>();while(nodes.Count>0){var sink=nodes.Single(node=>edges.All(edge=>edge[0]!=node));order.Insert(0,sink);nodes.Remove(sink);edges.RemoveAll(edge=>edge[1]==sink);}Console.Write(string.Join(" ",order)+" \n");}
```

This reference keeps named collections for edges, nodes, and the reconstructed
order. In each iteration it selects the unique node with no outgoing edge,
prepends that sink, removes it, and deletes its incoming edges. It uses the same
challenge guarantees as the golfed program without encoding the graph state
inside the output string.

Complete measured size: **386 characters / 386 UTF-8 bytes**. The baseline was
compiled and differentially compared with the golfed program through the
central verification registry.

## Golfed reference point

```csharp
args.Max(a=>{var o="\n";try{for(;;a=a.Replace(" "+o[0],"")+o)o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;}catch{}Console.Write(o);return 0;});
```

Correctness was established by copying `Program.cs` into `proj/`, building with
`dotnet build -c Release`, and running **one process with all 194 arguments per
run**. stdout was normalised with `trimPerLine` and compared line by line
against the expected answers under the 5 s limit (M, two independent harnesses;
`fails: 0`, 0.047–0.052 s locally). The oracle is the platform's own `tsort`,
which performs standard in-degree peeling and joins the result with spaces. (S:
`hole/topological-sort.go:12-42`.)

Complete measured size: **141 characters / 141 UTF-8 bytes** (M; source length
recounted here). The reported leaderboard best of 135 bytes (R, live C# bytes
table) is a different, uninspected solution and is not used as a baseline here.

## Bottleneck map

| Layer | Source cost | Why it exists | Candidate directions |
|---|---|---|---|
| Shell — frame | 25 bytes (`args.Max(a=>{` + `return 0;});`) | one lambda invocation per argument, returning an `int` for `Max` | `Array.ForEach` header measured at 26 (M, +1); `foreach` is 2 bytes shorter but invalid because the loop variable cannot be reassigned |
| Shell — output | 28 bytes (`var o="\n";` + `Console.Write(o);`) | one write per case must carry a trailing separator that survives the final newline trim | keep the newline inside the accumulator instead of calling `WriteLine`; the measured 142/143/144 variants all lost (M) |
| Shell — termination | 9 bytes (`)}catch{}`) | the loop has no explicit condition; `Last` supplies the sentinel | sentinel in `Max` failed; keeping `try/catch` is cheaper than repairing the sentinel predicate (M) |
| Core — pick | 43 bytes (`o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;`) | find a digit not used as a source and prepend it to the output | sorting by degree is wrong on chords; a rank/DP algorithm costs 240 bytes (M) |
| Core — remove and mark | 26 bytes (`a=a.Replace(" "+o[0],"")+o`) | remove all incoming edges and block re-picking nodes that sat at a line start | a separate marker via `o[..2]` costs 145 (M); dropping `+o` loops forever (M) |
| Algorithm choice | 141 vs 240 / 280 / 328 bytes | transitive reachability is not the same as direct out-degree; explicit closure or ranking pays for itself elsewhere | sink peeling on the raw string stays ahead while the graph has a Hamiltonian path (D from `hole/topological-sort.go:44-61`) |

The split is deliberate: shell and core are *syntax* costs on top of one
algorithm, while the 99-byte gap to the chain-DP variant is an *algorithm*
cost. Optimising the shell cannot recover a wrong algorithm choice.

## Transformation log

The readable baseline, the 145-byte sibling, and the final program are preserved
as complete measured sources. Other stages reconstruct the structural decisions
and do not imply that every intermediate spelling was independently compiled.

| Stage | Structural change | Characters | UTF-8 bytes | New constraint |
|---:|---|---:|---:|---|
| 0 | Readable sink-peeling baseline with explicit edge, node, and order collections | 386 | 386 | unique sink and single-character labels |
| 1 | Raw input string becomes the mutable graph representation | 145 | 145 | edge records must have the guaranteed two-character shape |
| 2 | Frame: `args.Max(a=>{…return 0;})` invokes one assignable lambda parameter per argument | 145 | 145 | lambda parameter must be writable; `foreach` cannot be used |
| 3 | Accumulator: prepend each pick to `o`, seeded with `"\n"` | 141 | 141 | newline migrates to the end and separates the two runs |
| 4 | Marker: fuse the visited marker into the appended `+o` instead of `o[..2]` | 141 | 141 | `o[0]` must be the most recently picked digit |
| 5 | Output: a single `Console.Write(o)` after the loop terminates | 141 | 141 | leading whitespace would survive `trimPerLine` |

### Stage 2 — frame choice

Exact frame of the measured program:

```csharp
args.Max(a=>{ /* body */ return 0;});
```

`Max` costs 25 bytes for the frame (M, from the ledger). `Array.ForEach(args,…)`
was measured at 26 for the same role (M, +1). `foreach(var a in args)` is 2
bytes shorter but cannot be used: the body executes `a=a.Replace(...)`, and a
`foreach` iteration variable is read-only. Adding `var b=a;` costs more than the
2 bytes saved (D, rejected before measurement as non-competitive).

### Stage 3 — accumulator form

Exact expressions:

```csharp
var o="\n";
o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;
```

Prepending means the first character of `o` is always the latest pick and the
initial `"\n"` ends up last. That final newline is harmless because
`trimPerLine` removes trailing empty lines (S: `hole/play.go:36-42`), while it
still separates the answers of consecutive arguments. This is structural: it
merges case separation into the output accumulator instead of adding a write
or a delimiter variable (M: 141 versus 142/143/144 output variants).

### Stage 4 — marker fusion

Exact expression:

```csharp
a=a.Replace(" "+o[0],"")+o;
```

`o[0]` is the previously picked node, so `" "+o[0]` is exactly the incoming
edge text to delete. Appending `+o` writes `"<picked> "` into `a`. That is the
marker: the just-picked digit is now followed by a space, so the `Contains`
test in the next pick rejects it. A node that began a line would otherwise
survive as a bare character after its outgoing edges were removed — for
example `"1 2"` becomes `"1"` — and could be picked twice. The marker therefore
does not depend on in-degree (D from the replacement semantics).

The inline `o[..2]` spelling measured 145 bytes; fusing the marker into `+o`
saves 4 bytes (M). Dropping the marker entirely is not a 139-byte win but a
timeout: the last picked node has no incoming edge left to remove and nothing
marks it (M).

### Stage 5 — termination and output

Exact tail:

```csharp
}catch{}Console.Write(o);return 0;});
```

`Last` throws `InvalidOperationException` when no unmarked digit remains;
`catch{}` ends the loop, then one `Console.Write(o)` emits the whole case.
This is an exception sentinel, not a loop condition; see
[exception-terminated iteration](../techniques/advanced-and-obscure/exception-terminated-iteration.md)
for the general pattern and its `catch{}` widening hazard. Replacing the
sentinel with `?x:'\0'` in `Max` never fires: `Max` sees `' '` (32), which is
larger than `'\n'` (10) and is not followed by a space, so the selector already
returns 32 (M, wrong answer). Adding `x>32&` to repair it costs 145 (M).

**Structural versus syntax savings.** The measured structural wins are the
algorithm choice (141 vs 240/280/328), marker fusion (141 vs 145) and output
fusion (141 vs 142/143/144). The remaining ideas — header spelling, sentinel
predicate, deleting a bare character instead of `" x"` — are syntax-level and
each either lost or broke correctness (M). They should not be reported as
separate algorithmic stages.

## Final measured solution

```csharp
args.Max(a=>{var o="\n";try{for(;;a=a.Replace(" "+o[0],"")+o)o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;}catch{}Console.Write(o);return 0;});
```

Byte ledger (M; the `)` closing the `for` header is counted with `)}catch{}`):

```text
 13  args.Max(a=>{
 11  var o="\n";
 10  try{for(;;
 26  a=a.Replace(" "+o[0],"")+o
 43  o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;
  9  )}catch{}
 17  Console.Write(o);
 12  return 0;});
141  total
```

Why the combination works:

1. The generator guarantees a Hamiltonian path and therefore a unique order;
   in every peeling step of the remaining graph exactly one sink exists (D from
   `hole/topological-sort.go:44-61` and the generator's consecutive-pair rule
   at `:52-56`). Peeling sinks from the back and prepending each pick yields
   the correct order directly (D).
2. Removing `" "+o[0]` is global `Replace`, which handles several predecessors
   without a degree count (M/S on the replacement semantics).
3. Appending `o` marks the picked digit even when it had no incoming edge, and
   the marker sits at the end of the scanned string (D).
4. `x>32&` excludes the newline and space introduced by the accumulator; the
   non-short-circuiting `&` is one byte shorter than `&&` (M/D).
5. `Last` supplies termination at exactly the point where no unmarked digit
   remains; `catch{}` makes that failure non-observable (M).

The assumptions intersect narrowly: unique sink, single-digit nodes, no
isolated nodes, forward-only chords, equality judging with trailing-line
trimming, and a deterministic caught exception sentinel. Sorting by direct out-degree
does **not** satisfy them: for `init=[0,1,2,3]` with a chord `(1,3)` the
out-degrees are `1→2`, `0→1`, `2→1`, so descending degree prints
`1 0 2 3` instead of `0 1 2 3` (D, constructed counterexample). Direct
out-degree is `1 + chords`; only transitive out-reachability equals `k−i`
(D from `hole/topological-sort.go:52-61`).

## Rejected branches

| Candidate | Best size | Why it lost or failed |
|---|---:|---|
| Peeling without edge removal | 119 | 388 failures — removing the pick alone leaves predecessors marked as sinks (M) |
| Peeling without `+o` marker | 139 | looks like −2, but the last picked node has no incoming edge to remove and is never marked: infinite loop / timeout (M) |
| `Replace(" "+o[0],o)` instead of `…,"")+o` | 138 | timeout — marking then depends on the replacement text, and no `" x"` remains to replace (M) |
| Marker inline via `o[..2]` | 145 | correct, but 4 bytes more than fusing the marker into `+o` (M) |
| Source peeling (pick nodes with no in-edge, append output) | 148 | correct, but +7; appending needs separate case separators (M) |
| Chain DP, nine relaxations plus rank sort | 240 | correct, but +99; transitive reachability must be computed explicitly (M) |
| Closure plus `OrderBy` (`ToList`/`Union`/`SelectMany`) | 280 | correct, but +139 (M) |
| String fixpoint with `Split`/`Concat`/`Distinct` | 328 | correct, but +187 (M) |
| Sort with a direct-edge comparator | 153 | 334 failures — chord degrees do not order the Hamilton path (M) |
| One `Console.Write(x+" ")` per node | 156 | timeout in the 5 s run (M) |
| `o=""` + `WriteLine` / `o=""` + `Write(o+"\n")` / `o=" "` + `WriteLine` | 143 / 144 / 142 | all correct in shape but lose 1–3 bytes to the newline already carried by `o` (M) |
| Target 134 bytes | not achieved | two independent workers reported a 6-byte gap and found no path in this algorithm form; **no impossibility proof exists** (R) |

Syntax-level dead ends, all measured or reasoned against the same program:

| Micro-idea | Result |
|---|---|
| `Array.ForEach(args,…)` header | 26 vs 25 for `args.Max` — +1 (M) |
| `foreach(var a in args)` | 2 bytes shorter but the iteration variable is read-only; `var b=a;` costs more (M/D) |
| `Max` sentinel `?x:'\0'` | `Max` returns `' '`, so the sentinel never fires — wrong (M) |
| Sentinel plus `x>32&` in the selector | 145 — +4 (M) |
| Drop `x>32&`, use double spaces as marker | padding appears only from iteration 2; repair `a+="\n  "` costs +10 (M) |
| Delete the bare character (`a.Replace(""+o[0],"")`) | 23 vs 26 for the expression, but `"u x"` becomes `"u "`, so predecessor `u` is never recognised as a sink — wrong (M) |
| Prefix `a=" "+a;` once so every line start has a space | 141 + 8 − 2 = 147 — worse (M) |
| Local function with a default parameter | 167 (M) |
| Collect the answer in `a` itself and `Split` | about 151 (M) |

## Verification

- **Compiler and runtime:** local `net10.0`, `dotnet build -c Release`,
  `ImplicitUsings=enable`, `Nullable=disable`; two independent harnesses (M).
  The SDK patch version was not recorded in the supplied measurements. The
  platform profile reports C# 15 / .NET 11, which is a **different environment**
  (S/R: [platform profile](../reference/code-golf-platform-profile.md):11-25;
  `config/data/langs.toml:376-382`).
- **Independent repository review:** the exact 141-byte source compiled under
  `net10.0` and produced `0 1 2 3 4 5 6 7 8 9` for the static reverse-chain
  case and `0 1 2 3` for the documented chord counterexample. A deterministic
  differential spot-check then passed 250 generated Hamiltonian DAGs with
  2–10 nodes and randomized forward chords. This is broader than two examples
  but is not a reproduction of the platform's complete randomized suite (M,
  2026-12-01).
- **Central registry:** the 386-byte readable baseline and 141-byte golfed
  program compile as complete programs and receive the same four deterministic
  graph arguments in [`verification/cases.json`](../../verification/cases.json).
- **Differential test oracle:** platform `tsort` expectations, normalised with
  `trimPerLine`, compared line by line; one process with all 194 arguments per
  run; 5 s limit per run (M; S for the oracle and trimming at
  `hole/topological-sort.go:12-42` and `hole/play.go:36-42`).
- **Exhausted finite domains:** the declared suite covers `n=2…10` and every
  `a` from 0 to the chord maximum, three draws each, plus the static case
  (S: `hole/topological-sort.go:75-86`). Local runs used fixed seeds, so the
  local pass does not enumerate all possible unseeded draws (M/R).
- **Boundary and randomized cases:** `n=2`, `n=10`, `a=0` and `a=max`, the
  static reverse chain, and generated graphs with chords (S/M). The grader
  redraws graphs on every evaluation because no seed is set (S).
- **Independent platform observation:** the live C# bytes table on 2026-11-30
  lists a 141-byte entry for `reathloo`; its source was not inspected, so it is
  not evidence that the exact snippet above was submitted (R).
- **Remaining uncertainty:** grader CPU speed, the exact grader runtime version,
  the unseeded generator, and the 135-byte leaderboard solution. The local
  0.047–0.052 s timings must not be transferred as grader timings (M/R).

## Reusable lessons

- A graph's unique order can make sink peeling cheaper than degree sorting;
  check whether direct degree or transitive reachability is the actual
  invariant before ranking anything ([representation strategies](../problem-solving/representation-strategies.md)).
- A value that must be removed and a value that must be remembered can share
  one string operation when the accumulator already supplies the marker
  ([state-role fusion](../problem-solving/patterns/state-role-fusion.md),
  [strings and text](../techniques/strings-and-text/README.md)).
- Exception termination is cheapest when the sentinel is already produced by
  the required lookup; `catch{}` then widens to every exception, so the input
  domain must rule out other throws
  ([exception-terminated iteration](../techniques/advanced-and-obscure/exception-terminated-iteration.md)).
- Input framing and output framing dominate small programs; measure the whole
  program before spending bytes on the core
  ([input and output](../techniques/input-and-output/README.md),
  [break-even aliasing](../techniques/advanced-and-obscure/break-even-aliasing.md)).
- Unicode packing helps only when a long payload amortises the decoder. The
  repository already records the `n+18` versus `n/2+64` threshold and the
  94-character break-even for a specific output loop
  ([unicode character packing](../techniques/advanced-and-obscure/unicode-character-packing.md)).
  This program has only three scattered data characters and is pure ASCII, so
  packing saves at most 1–2 characters and costs 46 (M/D).
- Keep negative results that identify a break-even or an invariant; drop
  intermediate spellings that only lost by one or two syntax bytes
  ([common false optimizations](../pitfalls/common-false-optimizations.md)).
- Status is `tested`: the supplied full-suite result is recorded separately
  from the independently reproduced compilation and representative cases. The
  complete platform run and the hidden 135-byte solution remain unverified;
  see the [status model](../reference/status-model.md).

## Autopsy metadata

- **Challenge source:** code.golf hole `topological-sort`, source clone at
  `915319dd65867128143321123cc584e4c65fb9b8`; live table:
  <https://code.golf/rankings/holes/topological-sort/c-sharp/bytes> (checked
  2026-11-30).
- **Solution provenance:** constructed and measured by `reathloo` in two
  independent local harnesses; this document integrates those supplied
  measurements. The reported 135-byte leaderboard best is attributed to
  `AdrienHache` externally and was not inspected here (R).
- **Authors and credits:** measurements by `reathloo`; autopsy written for
  CSharp Caddie from the supplied protocol; platform mechanics cited from the
  code.golf source clone.
- **Measurement profile:** `program`, complete top-level source, ASCII, source
  counted without a trailing newline; local `net10.0`, `ImplicitUsings=enable`,
  `Nullable=disable`; program profile conventions in
  [measurement profiles](../reference/measurement-profiles.md).
- **Status:** `tested` ([status model](../reference/status-model.md)).
- **Last verified:** 2026-12-09.
- **Related techniques:** [exception-terminated iteration](../techniques/advanced-and-obscure/exception-terminated-iteration.md),
  [LINQ terminal loop shells](../techniques/advanced-and-obscure/linq-terminal-operators-as-loop-shells.md),
  [state-role fusion](../problem-solving/patterns/state-role-fusion.md),
  [strings and text](../techniques/strings-and-text/README.md),
  [unicode character packing](../techniques/advanced-and-obscure/unicode-character-packing.md),
  [data packing and lookups](../techniques/data-packing-and-lookups/README.md),
  [input and output](../techniques/input-and-output/README.md).
- **Sources:**
  - `hole/topological-sort.go:12-90` (oracle, generator, test assembly)
  - `hole/0hole.go:77-129,150-153` (judge default, argument assembly, shuffle)
  - `hole/play.go:27-42,131-137,241-245,304-318,333-335,380-386` (timeout,
    trimming, args, pass rule)
  - `hole/judges.go:15-17` (default judge)
  - `sql/a-schema.sql:118,245-264` (scoring enums and constraints)
  - `config/data/langs.toml:376-397` (C# runner configuration)
  - `config/data/holes.toml:5324-5343` (hole description and judge options)
  - [code.golf C# bytes table for this hole](https://code.golf/rankings/holes/topological-sort/c-sharp/bytes)

