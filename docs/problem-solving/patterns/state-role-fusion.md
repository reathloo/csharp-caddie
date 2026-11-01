# Fuse several state roles into one representation

> **Level:** Expert · **Applicability:** Representation Dependent · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

State-role fusion removes declarations and synchronization code by letting one
value or representation satisfy several compatible obligations. An input
string can become the mutable graph, an output accumulator can double as a
stack and visited marker, and a delimiter can also provide the terminal
sentinel. The gain comes from eliminating boundaries between those roles, not
from choosing a shorter variable name.

## Recognition signal

Investigate this pattern when a baseline maintains several values whose live
information overlaps:

- an input collection is copied only so it can be destructively updated;
- a visited set repeats information already present in the output;
- the last output item is also the next transition's input;
- a delimiter, padding value, or terminator could encode state;
- a value changes meaning after an earlier phase no longer needs it;
- two structures must be updated together after every transition;
- the judge does not observe the intermediate representation.

The key question is not “Can these variables share a type?” It is:

> Can one representation retain every fact that remains live, and can the next
> transition recover those facts more cheaply than maintaining separate state?

## Tested anchor: graph, visited state, stack, and output

The Topological Sort study begins with explicit edge, node, and output
collections.

### Baseline

```csharp
foreach(var input in args){var edges=input.Split('\n').Select(line=>line.Split(' ')).ToList();var nodes=edges.SelectMany(edge=>edge).Distinct().ToList();var order=new List<string>();while(nodes.Count>0){var sink=nodes.Single(node=>edges.All(edge=>edge[0]!=node));order.Insert(0,sink);nodes.Remove(sink);edges.RemoveAll(edge=>edge[1]==sink);}Console.Write(string.Join(" ",order)+" \n");}
```

### Golfed variant

```csharp
args.Max(a=>{var o="\n";try{for(;;a=a.Replace(" "+o[0],"")+o)o=a.Last(x=>x>32&!a.Contains(x+" "))+" "+o;}catch{}Console.Write(o);return 0;});
```

The Golfed variant uses only two principal strings inside each case:

| Value | Simultaneous roles |
|---|---|
| `a` | original edge text, current graph, store of unremoved nodes, and visited-marker search space |
| `o` | reverse construction stack, final output, latest-picked-node register, visited-marker payload, and case terminator |

This is not merely destructive input reuse. The transition deliberately moves
information between the two strings:

```csharp
a=a.Replace(" "+o[0],"")+o
```

`o[0]` identifies the node selected in the preceding step. `Replace` removes
its incoming edges, while `+o` copies `"<picked> "` into `a`. That appended
fragment becomes the visited marker: the next selection rejects any digit for
which `a.Contains(x+" ")` is true. The same bytes that will later be printed
therefore also prevent a repeated pick.

The initial `"\n"` in `o` is similarly multi-purpose. Prepending each selected
node moves the newline to the end, where it terminates the current answer and
separates it from the next command-line argument's answer.

The [complete solution autopsy](../../combinations/topological-sort-peeling-autopsy.md)
proves the challenge-specific graph invariant and separates this representation
change from the LINQ frame and exception sentinel.

## Model roles by information, not variable names

Before fusing state, list the information that each baseline value carries.
For the tested graph solution:

| Information obligation | Baseline carrier | Fused carrier | Recovery operation |
|---|---|---|---|
| remaining directed edges | parsed `edges` list | substrings in `a` | `Contains`, `Last`, and `Replace` |
| candidate nodes | separate `nodes` list | digit characters still present in `a` | scan with `Last` |
| already selected nodes | removal from `nodes` | output fragments appended to `a` | `Contains(x+" ")` |
| reverse topological stack | `order` list with `Insert(0,…)` | prefix of `o` | string prepending |
| latest selected node | local `sink` | `o[0]` | direct character access |
| case separator | explicit output concatenation | newline seed in `o` | carried to the suffix |

Fusion is valid because every later consumer can still recover its required
fact. Sharing storage without a cheap recovery operation is only compression
on paper.

## Use liveness to find phase reuse

Two roles do not need to be simultaneous to share one variable. Draw a compact
liveness timeline:

```text
role A:  [initialization ---------- last read]
role B:                              [first write -------- output]
```

If role B starts only after role A's last read, the same variable can be
repurposed without encoding both values. If the intervals overlap, the fused
representation must preserve both pieces of information at once.

Three common forms result:

1. **Phase reuse:** one variable changes meaning after its old value is dead.
2. **Encoded coexistence:** several live fields occupy different digits, bits,
   characters, signs, or regions of one value.
3. **Derived role:** one role is not stored at all because it can be recovered
   from another, such as the latest output item acting as current state.

The Topological Sort solution uses encoded coexistence and derived roles. The
current graph and visited markers coexist in `a`; the current node is derived
from `o[0]`.

## Prove the intersection of invariants

Every added role constrains the carrier. Write one invariant per role, then
take their intersection.

For the tested solution:

- every node label is one ASCII digit;
- every input edge has the textual form `u v`;
- the remaining graph always has one selectable sink;
- `o[0]` is the most recently selected digit after the first iteration;
- a selected digit followed by a space in `a` cannot be selected again;
- newline and space are excluded from the selector by `x>32`;
- prepending preserves the required forward output order while sink peeling
  works from the end;
- trailing-line normalization permits the newline seed to become the suffix.

The fused program is correct only where all these claims hold. “The string
contains the state” is not a sufficient proof.

## Candidate worksheet

Use this table before changing source:

| Question | Record |
|---|---|
| What separate roles exist? | input, working set, visited state, latest item, output, delimiter, termination |
| Which facts are live at the same time? | mark overlapping intervals |
| Which facts are already derivable? | length, sign, first/last item, delimiter position, output prefix |
| Which carrier can preserve the overlap? | bits, base-`B` digits, string regions, tuple components, numeric edge states |
| What operation updates all roles together? | one assignment, replacement, shift, append, arithmetic recurrence |
| What does the judge observe? | final value, stdout, ordering, whitespace, exit behavior |
| What is the smallest collision? | two logical states mapping to one carrier state but requiring different futures |
| What overhead is introduced? | decoder, masks, casts, qualification, sentinel repair |

Reject a fusion as soon as two distinguishable future states collapse to the
same carrier state. That collision is a correctness failure even if all sample
inputs pass.

## Cost ledger

State-role fusion can remove:

- declarations and initializers;
- synchronization assignments between parallel structures;
- a separate visited set or Boolean array;
- conversion between working state and output;
- a local holding the most recently produced value;
- explicit delimiter or sentinel state.

It may introduce:

- repeated scans such as `Contains` or `Last`;
- encoding and decoding expressions;
- delimiter escaping;
- casts caused by the shared carrier type;
- stronger domain and environment constraints.

Runtime cost is irrelevant until the judge's timeout is threatened, but source
cost is not. Count every recovery and adaptation site. A fused carrier that
saves one declaration but requires several masks or slices is a demonstrated
loss.

The tested Topological Sort route measures 386 bytes for the readable Baseline
and 141 for the final program. That 245-byte difference includes a different
algorithmic representation, LINQ framing, exception termination, and output
decisions; it is not a standalone role-fusion delta. Within the final route,
fusing the visited marker into the existing `+o` operation measured 141 bytes
versus 145 for a separate `o[..2]` marker, a four-byte complete-program saving.

## Counterexamples and failure boundaries

### Removing incoming edges does not mark every selected node

For the edge string `"1 2"`, removing `" 2"` leaves `"1"`. If the selected
node is not appended as a marker, it remains a bare character and can be picked
again. The measured marker-free candidate loops indefinitely. Destructive graph
updates and visited-state updates are separate obligations until one operation
is proved to satisfy both.

### Multi-character labels break character recovery

If node `10` is allowed, `o[0]` is only one character of the label and
`x+" "` no longer identifies a complete node. The carrier was designed around
single-character labels.

### Output order can conflict with the working order

Prepending works because the algorithm peels sinks from the end of a unique
order. A source-peeling algorithm or a challenge requiring discovery order may
need appending instead, which changes both the marker form and delimiter cost.

### Intermediate state may be observable

Fusion is invalid when the contract exposes references, mutation timing,
intermediate output, exception messages, or a reusable input object. Replacing
an input with working state is safe only when the original value is dead and no
observer requires it later.

## Combination routes

- [LINQ terminal operators as loop shells](../../techniques/advanced-and-obscure/linq-terminal-operators-as-loop-shells.md)
  can provide a writable per-element parameter that becomes the fused carrier.
- [Side-effect expression weaving](../../techniques/advanced-and-obscure/side-effect-expression-weaving.md)
  can update the carrier while producing a value required by control flow.
- [Tuple expression sequencing](../../techniques/advanced-and-obscure/tuple-expression-sequencing.md)
  can order several carrier updates when one expression must return the final
  component.
- [Packed bitset lookups](../../techniques/advanced-and-obscure/packed-bitset-lookups.md)
  and [BigInteger digit-vector DP](../../techniques/advanced-and-obscure/big-integer-digit-vectorization.md)
  are encoded-coexistence variants with numeric carriers.
- [Exception-terminated iteration](../../techniques/advanced-and-obscure/exception-terminated-iteration.md)
  can remove a separate loop-bound role when exhaustion of the fused state
  already produces a deterministic failure.

## Verification

The exact Baseline and Golfed program above are registered in
[`verification/cases.json`](../../../verification/cases.json). Under the C# 14 /
.NET 10 reference profile, both compile and produce identical exit code, stdout,
and stderr for four deterministic graph arguments, including the static reverse
chain and documented chord cases. The solution autopsy records an additional
250 generated Hamiltonian-DAG spot-check and the limits of that evidence.

This verifies the demonstrated fusion, not every reuse of input, output, or
delimiters. A new application needs its own carrier invariant and differential
tests. Exhaust the full state space when it is finite.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Explicit edge, node, and order collections | program | 386 | 386 |
| Fused complete solution | program | 141 | 141 |
| Complete-route saving | program | 245 | 245 |

The route-level measurement contains multiple interacting techniques. The
isolated measured comparison available inside that route is the four-byte win
from fusing the visited marker into the already required output payload.

## Entry metadata

- **Entry title:** Fuse several state roles into one representation
- **Status:** `tested`
- **Problem signatures:** `parallel-state`, `duplicated-state`, `stored-output`, `phase-local-state`
- **Categories:** `algorithmic-transformations`, `problem-solving`, `data-packing-and-lookups`
- **Mechanisms:** `state-role-fusion`, `liveness`, `derived-state`, `representation-reuse`
- **Minimum C#:** Technique dependent; demonstrated program uses C# 14 profile
- **Minimum runtime:** Technique dependent; demonstrated program uses .NET 10
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - [Topological Sort solution autopsy](../../combinations/topological-sort-peeling-autopsy.md)
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements#the-foreach-statement>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/member-access-operators#index-from-end-operator->
