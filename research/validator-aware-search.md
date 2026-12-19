# Validator-aware output and witness search

[C# Caddie](../README.md) · [Research](README.md) · [Equivalent-output search](../techniques/advanced/equivalent-output-search.md)

When a challenge accepts a set of outputs, the search target is not one
reference string. It is the cheapest complete C# program whose output the
validator accepts for every permitted input. A validator-aware tool should
co-design witness structure, labels, order, orientation, generator, and source
representation.

## Validator autopsy

Model the actual observation pipeline:

```text
process result
→ output parser
→ normalization
→ local constraints
→ global completeness/uniqueness constraints
→ acceptance
```

Record explicitly:

- extra tokens or lines;
- whitespace and line normalization;
- order, multiplicity, casing, and culture;
- numeric parsing, tolerance, `NaN`, and infinity;
- arbitrary labels, orientations, or symmetries;
- uniqueness and cross-output constraints;
- stdout, stderr, exit behavior, and timeout.

Do not infer permission from a weak local checker unless the challenge contract
defines that checker as authoritative. A bug belongs under cheeses, not ordinary
equivalent-output search.

## Search witness families

Compare representatives with:

- natural traversal order and streaming output;
- repeated or monotone labels;
- a symmetry-fixed orientation;
- algebraically generated names or values;
- runtime-provided vocabulary;
- a short generator plus sparse corrections;
- labels chosen jointly with a hash or state encoding.

Minimize submission source, not witness text length. A longer repetitive witness
can have a much shorter generator.

## Bucket compatibility for accepted sets

If each input `x` has an accepted output set `A(x)`, several inputs can share a
lookup bucket only when their sets have a common value:

```text
intersection(A(x) for x in bucket) is nonempty
```

The co-synthesizer can choose the cheapest common representative. This local
test is invalid when outputs are coupled by global constraints such as unique
labels or one shared path; then the complete validator must evaluate the whole
candidate.

## Deterministic seed mining

For a deterministic generator `G`, search offline for a compact seed:

```text
find s such that validator(input,G(s,input))
```

The submission cost is the seed literal plus generator and adaptation. A fixed
seed is a compressed witness choice, not inherently a flaky solution.

Pin the exact runtime, PRNG, API call order, and input domain. Microsoft does not
guarantee identical `Random(seed)` sequences across major .NET versions. Avoid
`Random.Shared`, parameterless seeding, scheduling-dependent consumption, and
claims based only on examples.

Classify results precisely:

- pinned seed plus complete-domain verification: deterministic representation
  or, if exploiting environment behavior, a deterministic cheese;
- pinned seed plus sampled domain: tested hypothesis, not equivalence proof;
- unseeded partial whole-run success: flaky candidate.

## Counterexample-guided experiment

1. Import the real validator or an independently justified equivalent.
2. Declare the input domain and allowed output freedoms.
3. Generate witness, label, order, and seed families.
4. Emit and measure complete C# candidates.
5. Run the validator and retain the smallest failing input or global constraint.
6. Add the counterexample to the search set.
7. Revalidate finalists over the complete tractable domain or state the
   remaining evidence boundary.

Stochastic candidates should be measured as whole judge-style runs and routed
to the planned Flaky Lab rather than mixed with deterministic witness search.

## Transformation-robust source search

Some restricted-source challenges apply a family of mutations before running
the program. The candidate must satisfy every required transformed program, not
just the original. For a mutation set `M`, the actual contract is:

```text
for every m in M: parse(m(source)) and observe(m(source)) == target
```

The radiation-resistant-integer post-mortem gives a concrete deletion model:
every single-byte deletion must still parse and evaluate to the same value. Its
general lesson is to synthesize redundant atoms and separators jointly under
the parser's precedence rules, then enumerate every mandated deletion. Testing
only a sample of mutations is insufficient when the mutation family is finite.

This does not transfer as an ordinary C# golfing technique. It is a reusable
validator architecture for restricted-source holes and a useful stress test for
Caddie Synth: generate the entire mutation closure, compile each distinct
result, and minimize only among candidates that pass all transformations.

## Sources

- [code.golf scoring and output behavior](https://code.golf/about)
- [Microsoft `Random` compatibility notes](https://learn.microsoft.com/dotnet/api/system.random)
- [Program Synthesis by Sketching and CEGIS](https://www2.eecs.berkeley.edu/Pubs/TechRpts/2008/EECS-2008-176.html)
- [Equivalent-output search](../techniques/advanced/equivalent-output-search.md)
- [Radiation-resistant integers post-mortem](https://dev.to/dmrichwa/byte-heists-radiation-resistant-integers-post-mortem-408a)

