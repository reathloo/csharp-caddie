# Search the space of equivalent valid outputs

> **Level:** Advanced · **Applicability:** Multiple Accepted Outputs · **Risk:** Contract Sensitive · **Obscurity:** Uncommon

Many solutions optimize how to compute one assumed output. A larger move is to
ask whether that output is uniquely required. If the judge accepts an entire
equivalence class, search for the member with the cheapest C# construction.

## Recognition signal

Look for phrases such as:

- “in any order”;
- “output any valid …”;
- “one possible solution”;
- “whitespace is ignored”;
- “within this tolerance”;
- “up to rotation, reflection, or renaming”;
- “at least one”, “at most”, or another non-unique objective.

Also separate what the prose suggests from what the validator actually checks.
Use only explicitly permitted freedom; a judge bug is not an equivalence rule.

## Baseline: pay for a canonical order

Assume `a` contains the required values and the challenge explicitly accepts
them in any order.

```csharp
void f(int[]a){foreach(var x in a.Order())Console.Write(x+" ");}
```

## Transformed variant: emit an already valid representative

```csharp
void f(int[]a){foreach(var x in a)Console.Write(x+" ");}
```

The byte streams differ, but they are equivalent under the declared multiset
output contract. Removing canonicalization saves the sort call and can also
enable streaming, early output, and less state.

## Formal view

Instead of implementing one canonical function `f(x)`, the challenge defines a
set of accepted outputs `A(x)`. Golf searches for:

```text
arg min sourceCost(program)
subject to program(x) ∈ A(x) for every valid x
```

This enlarges the optimization space from equivalent programs for one output
to programs that may deliberately choose different accepted outputs.

## Audit the validator as a pipeline

Do not reduce “the validator accepts it” to one Boolean. Record each observable
stage:

```text
process result → parser → normalization → local constraints
               → global completeness/uniqueness constraints → acceptance
```

Check extra tokens and lines, whitespace, order, multiplicity, casing, numeric
parsing, tolerance, `NaN`, arbitrary labels, uniqueness, stdout, stderr, exit
behavior, and timeout. Use only freedoms established by the authoritative
contract or validator. An accidental checker weakness is a cheese and must be
dated separately.

## High-value transformations

### Remove canonicalization

If order is irrelevant, avoid sorting. If names are irrelevant, keep natural
labels. If rotations or reflections are equivalent, choose the orientation
that eliminates coordinate transforms.

### Choose the cheapest witness

For “any valid path”, coloring, factorization, schedule, or construction,
search for a witness with:

- repeated values;
- monotone structure;
- a short recurrence;
- a runtime-provided vocabulary;
- a seed that a short generator can expand;
- symmetry that fixes several decisions for free.

### Spend output tolerance

Permitted trailing whitespace, extra precision, approximation error, or either
of several textual forms can remove formatting branches. Record the exact
tolerance; do not silently broaden it.

### Optimize naming and representation together

When arbitrary labels are accepted, select labels that improve later parsing,
packing, arithmetic, or output. A renaming can turn a mapping into an offset or
make several states share low bits.

### Search deterministic seeds

When many witnesses are accepted, search offline for a seed whose deterministic
generator produces one. Count the seed, generator, and adaptation together. Pin
the runtime and exact call sequence: .NET does not guarantee that the same
`Random(seed)` sequence survives major runtime-version changes.

A fixed seed verified over the complete domain is a compressed witness choice,
not a flaky result. A seed tested only on examples remains a hypothesis;
unseeded partial whole-run success belongs under flaky solutions. The full tool
contract is in [validator-aware search](../../research/validator-aware-search.md).

## Proof obligation

The transformed program need not match the baseline byte for byte. It must
instead prove:

1. every emitted value belongs to the accepted class;
2. every required item or constraint remains present;
3. omitted ordering or formatting really is unobserved;
4. the freedom holds for every valid input, not only examples;
5. the chosen representative does not depend on unspecified runtime behavior.

Tests should compare normalized semantics—for example parsed multisets or a
challenge validator—not raw output when raw equality is intentionally absent.

## Counterexamples

- “Print the set” does not automatically mean order is irrelevant if examples
  or judging rules mandate sorted output.
- Floating tolerance does not permit `NaN` unless the validator accepts it.
- “Any solution” does not permit a partial solution.
- Unspecified prose is not permission to rely on locale, process state, or
  nondeterminism.

## Combination routes

- [Runtime metadata](../obscure/runtime-metadata-as-data.md) can supply a cheaper accepted vocabulary.
- [Symmetry reduction](../foundations/symmetry-and-periodicity.md) can choose a canonical domain before output.
- [Pass fusion](../foundations/pass-fusion-and-streaming.md) becomes possible after order requirements disappear.
- Seed mining can search a large accepted witness space offline.
- [Validator-aware search](../../research/validator-aware-search.md) can
  co-design witness, label, order, and generator.
- Packed lookup tables can be co-designed after arbitrary labels are chosen.

## Verification

The two function forms were compiled under the reference environment. For a
representative integer array, outputs were parsed as multisets and compared;
the raw order was intentionally allowed to differ. The measurement compares
the exact function declarations shown above.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Sorted representative | function | 64 | 64 |
| Natural accepted order | function | 56 | 56 |
| Saving | | 8 | 8 |

The local saving understates the potential structural effect: removing an
order requirement can also remove storage, comparison logic, and whole passes.

## Entry metadata

- **Entry title:** Search the space of equivalent valid outputs
- **Status:** `tested`
- **Categories:** `advanced`, `algorithmic-transformations`, `challenge-contract`
- **Mechanisms:** `equivalence-class`, `constraint-reduction`, `search`
- **Minimum C#:** 1.0; the baseline's parameterless `Order` requires .NET 7
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `program`
- **Typical impact:** Structural; potentially algorithm-eliminating
- **Sources:**
  - Challenge contract and validator
  - <https://learn.microsoft.com/dotnet/api/system.random>
