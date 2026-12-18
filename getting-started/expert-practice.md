# Training toward expert code golf

Expert golf is less about memorizing abbreviations than about generating better
hypotheses. The goal of practice is to make structural alternatives appear
before local minification consumes all attention.

## Use an optimization ladder

Move through the layers in order, then revisit them after every major rewrite.

| Layer | Question | Typical payoff |
|---|---|---|
| Contract | Which cases are guaranteed or unobservable? | remove validation and generality |
| Algorithm | Can the task become a formula, recurrence, search, or different traversal? | remove whole loops or phases |
| Representation | Can data become characters, bits, digits, a hash, or generated state? | remove tables and branches |
| State | Can one value serve as counter, output, sentinel, and next state? | remove locals and updates |
| Control | Can termination or selection emerge from arithmetic, enumeration, or exceptions? | remove explicit branches |
| Library/compiler | Is there an API, overload, inference rule, or compiler behavior with a shorter shape? | remove scaffolding |
| Lexical | Which spaces, parentheses, suffixes, and delimiters remain necessary? | final local savings |

Do not treat the ladder as one pass. A new representation changes which APIs,
types, and precedence relations are available.

## Maintain a portfolio of candidates

Keep several conceptually different valid solutions instead of mutating one
source string forever.

```text
direct loop ─┬─ packed lookup ── searched decoder
             ├─ arithmetic recurrence ── fused output
             └─ LINQ fold ── method group ── modern operator
```

Two candidates of equal length are not redundant. They expose different next
moves. One may accept bit packing; another may unlock a shorter terminal API.

For every candidate, record only five things:

| Field | Why it matters |
|---|---|
| exact source | prevents memory-based recounting |
| length and scope | distinguishes local from complete wins |
| new mechanism | reveals whether the search is diverse |
| required assumptions | makes later combinations auditable |
| smallest known failure | trains counterexample intuition |

## Search finite domains by behavior

When the allowed input set is finite, stop thinking only in syntax trees. Treat
each expression as its output vector over the domain.

For inputs `0,1,2,3`, the expressions `x%2` and `x&1` both produce:

```text
0,1,0,1
```

A search tool can retain only the shortest expression for each distinct vector.
That collapses many syntactically different candidates into one observable
behavior and makes exhaustive search practical for small predicates, mappings,
and state transitions.

### Minimal search loop

1. Declare the exact input domain and result type.
2. Build a typed grammar of variables, literals, operators, casts, and selected APIs.
3. Enumerate candidates by UTF-8 source cost, not AST node count.
4. Compile candidates before evaluating them.
5. Deduplicate by output vector over the complete finite domain.
6. Keep the shortest source for each vector and provenance for surprising wins.
7. Re-test the winner in its complete submission context.

For larger domains, begin with boundaries and random cases, then add every found
counterexample to the test set. A candidate that survives examples is a lead,
not proof.

## Practice drills that build transferable skill

| Drill | Procedure | Skill trained |
|---|---|---|
| Blind reconstruction | Hide a published explanation and derive three approaches before reading it | independent search |
| Constraint mutation | Solve once, then change one guarantee such as ASCII-only or non-empty | assumption awareness |
| Representation sprint | Spend ten minutes listing only encodings, not syntax edits | structural imagination |
| Byte autopsy | Label every token in a strong solution by its job | density analysis |
| Negative-result log | Preserve the shortest invalid candidate and its first counterexample | semantic precision |
| Cross-language translation | Recreate a technique's mechanism in C#, ignoring its original syntax | transfer learning |
| Finite-domain synthesis | Brute-force a four-to-eight-input mapping | search-tool intuition |
| Combination replay | Rebuild a final solution from its baseline one transformation at a time | interaction awareness |

## A focused practice session

### 1. Baseline — 10 minutes

Write a correct solution and a compact contract. Measure it before golfing.

### 2. Structural search — 15 minutes

Produce at least three different algorithms or representations. Do not spend
this block deleting whitespace.

### 3. Semantic compression — 15 minutes

Explore state reuse, overloads, evaluation order, modern APIs, and bounded-domain
identities. Preserve each still-valid branch.

### 4. Verification — 10 minutes

Run boundary comparisons, recount complete source, and write the first failing
input beside rejected candidates.

### 5. Retrospective — 5 minutes

Record which layer produced the largest saving and which assumption was hardest
to notice. Those are better learning signals than rank alone.

## Measure improvement without chasing only medals

Useful personal metrics include:

- time from baseline to first structurally different valid candidate;
- number of distinct mechanisms explored before lexical minification;
- largest verified saving from algorithm or representation changes;
- percentage of rejected candidates with a concrete counterexample;
- techniques reused successfully in a different challenge family;
- gap between the first and final complete-program score.

A leaderboard gap proves that a shorter solution exists; it does not reveal its
mechanism. Use the gap to justify another search layer, not to invent claims
about hidden source.

## Next references

- [Search discipline for difficult human/model-assisted sessions](../problem-solving/search-discipline.md)
- [Systematic solving workflow](solving-workflow.md)
- [Transfer patterns from other languages](cross-language-transfer.md)
- [Advanced techniques](../techniques/advanced/README.md)
- [Obscure techniques](../techniques/obscure/README.md)
- [Extreme-technique research program](../research/extreme-technique-program.md)
- [Common false optimizations](../pitfalls/common-false-optimizations.md)

## Research basis

- <https://theory.stanford.edu/~aiken/publications/papers/oopsla15a.pdf>
- <https://arxiv.org/abs/1211.0557>
- <https://arxiv.org/abs/2004.03082>
- <https://doi.org/10.1145/3632913>
