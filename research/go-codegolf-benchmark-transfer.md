# Transfer audit: go/codegolf benchmark

This audit examines the public model solutions in Bin Jin's go/codegolf
benchmark for mechanisms that can transfer into C#. It does not claim access to
the hidden historical human source. The benchmark publishes human byte counts,
while the repository exposes the model solutions used here.

Repository snapshot inspected:

```text
commit e962571532c03f4ef4d64d9f371e0770216f7975
2026-11-23
```

The public benchmark page was checked again on 2026-12-19 after the addition of
GPT-6.2 and GPT-6.3 Astra. This refresh reviewed the page's published mechanism
explanations and current 32 solution files. It does not replace the pinned
snapshot above with an unrepeatable “latest” claim.

The foreign source is treated as research data. New encyclopedia examples are
independent C# constructions with separate measurements and tests.

All 32 public solution files were enumerated. Their shortest JavaScript,
Python, C++, and Ruby candidates were inspected systematically, followed by a
closer reading of the cross-language examples highlighted on the benchmark
site. This is a transfer audit, not a proof that every expression in every
submitted model solution has been classified.

## Promoted mechanisms

| Benchmark observation | Language-neutral mechanism | C# result |
|---|---|---|
| carry count from digit-sum change | fixed-delta potential replaces event simulation | [tested obscure technique](../techniques/obscure/conservation-law-counting.md) |
| quaternion product in one modular state | relabel states until transition becomes arithmetic | [42-byte tested saving](../techniques/obscure/algebraic-state-encodings.md) |
| parenthesis DP in digits of one integer | positional digits act as parallel DP lanes | [46-byte tested saving](../techniques/obscure/big-integer-digit-vectorization.md) |

## Additional mechanisms worth researching

### Deliberately redundant statistics

The Game of Life example counts a neighborhood twice and the center once,
turning the rule into one interval test on `2N+c`. Generalize this as:

```text
choose weights so several Boolean cases become one interval, mask, or residue
```

This is a co-synthesis problem over feature weights and a cheap final
predicate. C# may prefer a range comparison, unsigned bound, or packed mask.
Promotion needs a complete C# win beyond the local Game of Life predicate.

### Order embeddings

The 2×n path solution chooses a row using the lexicographic order of two string
representations. The broader move is to encode candidates so an existing
minimum, maximum, comparison, or sort order performs the algorithmic decision.

C# does not provide Python's short cross-value comparison syntax, so the
representation must save enough surrounding state to pay for `Min`, `Compare`,
or an ordinal API.

### Modular substitution generators

The smooth-number solution uses moduli of the form `2^k-p`. Reduction then
acts like the symbolic substitution `2^k -> p`, allowing powers of one base to
generate products of several primes.

This suggests a general search:

```text
counter exponent
→ repeated modular substitutions
→ desired multi-exponent object
```

The method is mathematically strong but likely needs `BigInteger` in C#.
Candidate evaluation must include exponentiation and sorting costs and must
prove that all modularly scrambled values lie outside the observed output
range.

### Threshold search instead of aggregation

The Caesar solution repeatedly shifts the text and raises an acceptance
threshold instead of building a 26-entry frequency table. Runtime work grows,
but source loses the histogram and maximum-selection code.

Search for cases where:

- candidates form a cheap orbit under repeated transformation;
- a monotone threshold can identify the optimum;
- the transformed object can be reused as the eventual output;
- time remains below the challenge limit.

### Separating witnesses for transformations

The rolling-die solution tracks one carefully chosen point whose stabilizer is
only the identity, rather than tracking all six faces. The general mechanism is
to find a small witness `w` such that:

```text
T(w)=w exactly when T is the identity state of interest
```

This can compress rotations, permutations, affine transformations, and other
group actions. C# complex-number syntax is relatively expensive, but integer
or modular witnesses may transfer well.

### Feature projection that is valid only on the challenge alphabet

Several solutions map symbols with a short modulus or low-bit expression that
would collide on general text. Examples include character-code residues for
`1ijk` and broad character tests that are correct only because punctuation is
bounded by the challenge.

This reinforces a search rule already used by CSharp Caddie: optimize the
projection over the exact valid alphabet, then exhaustively verify it. Do not
advertise the projection as a general parser.

### Coupled multi-role state

The Nim and quaternion examples show that a variable's initialization, loop
test, transition, terminal sentinel, and output decoding can be designed as one
system. A locally shorter replacement may lose globally because it breaks one
of those roles.

Future automated search should therefore mutate transition, initialization,
and decoder together instead of optimizing expressions independently.

### Weighted predicates from redundant observations

The refreshed Game of Life explanation shows the center bit embedded in a
doubled neighborhood count, producing one interval predicate for both survival
cases. This is stronger than merely packing two values: choose integer feature
weights so every accepted Boolean row lands in a cheap interval, residue, or
mask and every rejected row stays outside it.

For a finite rule table, synthesize the weights and predicate exhaustively.
Then price the surrounding C# extraction and conversions; a short local
predicate is not yet a whole-program win.

### Sentinel padding from declared bounds

The refreshed public explanation of the recursive Game of Life solution uses a
padding width larger than every test board. The transfer rule is precise: a
constant sentinel may replace live boundary logic only when the challenge
contract or complete fixed test domain proves the bound. Otherwise it is an
unverified test-suite assumption.

### Test-bound sentinels and fixed iteration budgets

Public solutions exploit declared bounds such as 50-digit inputs or a maximum
board width. A fixed iteration count or oversized sentinel can be shorter than
checking the live length on every step.

This is valid only when the bound comes from the challenge contract or the
rules explicitly define the finite test suite as the complete judged domain.
The benchmark itself allows hardcoding test cases; that permission must not be
silently transferred to ordinary challenges.

## Process lessons from the benchmark

The benchmark design also supports several methodological conclusions:

1. **Submit a correct baseline early.** Only submitted passing candidates
   count; unfinished reasoning has no score.
2. **Use a target size.** Knowing that a shorter result exists prevents a model
   from treating the first correct solution as finished.
3. **Write search programs.** The benchmark explicitly encourages brute-force
   searches for magic constants, strings, and expressions.
4. **Pin the runtime.** Several wins depend on old interpreter, compiler, or
   comparison behavior.
5. **Measure the exact wrapper contract.** Function-only scoring, free imports,
   and state persistence alter which techniques win.
6. **Optimize coupled systems.** A one-byte change may require coordinated
   changes to initialization, indexing, termination, and output.

These are useful for a future C# optimizer and human practice guide, but the
benchmark's old runtimes and foreign-language syntax are not direct evidence
for C# source savings.

## Research queue created by this audit

1. Search affine and modular encodings for every small transition table.
2. Add digit-vector DP candidates to the `BigInteger` representation search.
3. Synthesize weighted statistics whose valid cases form one interval.
4. Search separating integer witnesses for small rotation/permutation groups.
5. Compare orbit-plus-threshold search with histogram-plus-maximum code.
6. Make challenge bounds explicit inputs to expression and sentinel search.
7. Co-synthesize initializer, transition, termination, and output decoder.

## Sources

- [Benchmark and methodology](https://bjin.github.io/go-codegolf-benchmark/)
- [Public solution repository](https://github.com/bjin/go-codegolf-benchmark)
- [Addition by hand solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/02.json)
- [2×n matrix solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/05.json)
- [Smooth-number solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/08.json)
- [Quaternion solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/09.json)
- [Nim solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/16.json)
- [Caesar solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/29.json)
- [Rolling-dice solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/31.json)
- [Hard parenthesis solutions](https://github.com/bjin/go-codegolf-benchmark/blob/master/solutions/32.json)
- [Current benchmark explanation and leaderboard](https://bjin.github.io/go-codegolf-benchmark/)
