# Problem signatures

A problem signature is an observable property that suggests a family of shorter
solutions. It is a search prompt, not a guarantee that a particular technique
will win.

## Quick routing table

| You observe… | Investigate first… |
|---|---|
| a small finite input domain | [finite-domain behavior](../techniques/advanced/finite-domain-behavior.md), bitsets, inverse lookups, synthesized hashes |
| fixed data with repetition or structure | formulas, differences, strings, packed fields |
| fixed data has hierarchical repetition or a short generator | [grammar and recurrence synthesis](../research/grammar-and-recurrence-synthesis.md) |
| several independent small state dimensions repeat together | [product-state encodings](../research/product-state-encodings.md) |
| several passes over the same values | [pass fusion and streaming](../techniques/foundations/pass-fusion-and-streaming.md) |
| nested rectangular loops | [linearized traversal](../techniques/foundations/grid-linearization.md) or coordinate-free state |
| every binary state is needed but adjacent updates should be minimal | [Gray-code traversal](../techniques/foundations/gray-code-traversal.md) |
| every fixed-size subset is needed in numeric order | [next fixed-popcount mask](../techniques/obscure/next-fixed-popcount-mask.md) |
| only recent history matters | [bounded recurrence state](../techniques/foundations/bounded-state-recurrences.md) |
| output is the only consumer | [streaming instead of materialization](../techniques/foundations/pass-fusion-and-streaming.md) |
| symmetry or periodicity | [canonical reduction](../techniques/foundations/symmetry-and-periodicity.md), mirroring, modular cycles |
| several Boolean branches | arithmetic selection, masks, lookup tables |
| an accepted terminal failure | sentinel or exception-driven termination |
| multiple outputs, orders, labels, or approximations are accepted | [equivalent-output search](../techniques/advanced/equivalent-output-search.md) |
| repeated local events have a fixed global effect | [conservation-law counting](../techniques/obscure/conservation-law-counting.md) |
| adjacent transition differences cancel | [telescoping state differences](../techniques/advanced/telescoping-state-differences.md) |
| input, visited state, latest item, and output repeat the same information | [state-role fusion](../techniques/obscure/state-role-fusion.md) |
| casts, type arguments, or adapters dominate an overloaded call | [type-context search](../research/type-context-search.md) |
| required text resembles standardized framework vocabulary | [runtime metadata](../techniques/obscure/runtime-metadata-as-data.md) and [oracle search](../research/runtime-oracle-search.md) |

## Small finite domains

For an explicitly requested partial-success objective, use
[Flaky solutions](flaky-solutions.md) and [Cheeses](cheeses.md). They cover
generator-specific shortcuts, measured full-run pass rates, and retry budgets.

Ask whether the complete behavior can be represented rather than computed.

- Group inputs that share an output before choosing an encoding.
- Compare a string, integer bitset, inverse map, and short hash.
- Exhaust the full domain when testing equivalence.

Start with [packed bitsets](../techniques/advanced/packed-bitset-lookups.md),
[inverse string lookups](../techniques/advanced/inverse-string-lookups.md),
and [search-synthesized hashes](../techniques/advanced/search-synthesized-hash-lookups.md).
The complete decision process is documented in
[finite-domain behavior](../techniques/advanced/finite-domain-behavior.md).

## Fixed data with visible structure

Do not choose a packed format before asking whether the data can disappear.
Check for arithmetic progressions, repeated differences, cycles, symmetry,
shared prefixes, and values generated from their index. If a table remains,
compare the carrier and decoder together rather than minimizing the literal in
isolation.

Use [representation strategies](representation-strategies.md) for the comparison
order and [strings as packed data](../techniques/foundations/data-packing-and-lookups.md)
for concrete C# carriers.

## Repeated passes or stored intermediates

Ask which values are observed after each stage. If an intermediate collection is
used only by the next stage, a fused traversal or streamed result may remove it.
Preserve effect order: two passes and one interleaved pass are not automatically
equivalent.

Continue with [algorithmic transformations](../techniques/advanced/algorithmic-transformations.md)
and [pass fusion and streaming](../techniques/foundations/pass-fusion-and-streaming.md).

## Overlapping state roles

List what each variable must preserve and when its final read occurs. An input
buffer may also be the mutable working structure; emitted output may encode the
visited set; its first or last item may already be the current state. Fuse roles
only when every later consumer can recover its required fact and the encodings
cannot collide on permitted inputs.

Continue with [state-role fusion](../techniques/obscure/state-role-fusion.md). It includes a
liveness worksheet, invariant-intersection test, and a complete graph example.

## Fixed-effect event counts

When the task asks only how many local events occur, search for a potential
that every event changes by the same amount. The difference between initial
and final potential may replace the complete simulation. Digit sums expose
decimal carry counts in this way.

Continue with [conservation-law counting](../techniques/obscure/conservation-law-counting.md).

## Cancelling transition differences

When a scan repeatedly changes one scalar, write the contribution of each step in terms of its old and new state. A sum of `old-new` differences collapses to the initial state minus the final state. In C#, left-to-right evaluation and a value-producing compound assignment can expose both values inside one selector and remove an explicit previous-state local.

Continue with [telescoping state differences](../techniques/advanced/telescoping-state-differences.md). Distinguish this from conservation-law counting: telescoping cancels adjacent intermediate states algebraically, while a conservation law usually counts events from a fixed potential change.

## Grids and coordinate systems

Ask whether coordinates are real outputs or merely an implementation detail.
A rectangular traversal may use one index with division and remainder, but a
state machine can be shorter when even those coordinates are unnecessary.

See [flatten a grid while writing](../combinations/flatten-grid-while-writing.md)
for a compact measured example and [linearized traversals](../techniques/foundations/grid-linearization.md)
for the general pattern.

## Recurrences and limited history

If the next value depends on only a fixed number of previous values, retain that
state instead of the full sequence. Then ask whether one variable can be updated
destructively or whether output can occur before the old value disappears.

Check [functions and recursion](../techniques/foundations/functions-lambdas-and-recursion.md)
and [bounded recurrence state](../techniques/foundations/bounded-state-recurrences.md).

## Symmetry, periodicity, and branch families

Search for a smaller canonical domain:

- mirror equivalent cases;
- reduce repeated behavior modulo a period;
- replace branches with an indexed result;
- encode several Boolean decisions in a mask.

Prove the reduction over the declared input range. A pattern visible in examples
is a candidate, not evidence of equivalence.

See [periodic and symmetric reduction](../techniques/foundations/symmetry-and-periodicity.md) for
a tested triangular-wave example.

## Boolean branch families

List the complete truth table before shortening the conditions. Several branches
may become:

- arithmetic selection with `0` and `1`;
- a bitmask indexed by a compact state;
- one character lookup;
- a conditional expression whose arms also update state;
- a format string when the branch exists only to choose output text.

Do not replace `&&` with `&` or `||` with `|` merely because the truth table is
the same. Eager evaluation changes exceptions and side effects. Continue with
[operators and Boolean logic](../techniques/foundations/operators-and-booleans.md),
[packed bitsets](../techniques/advanced/packed-bitset-lookups.md),
and [common false optimizations](../pitfalls/common-false-optimizations.md).

## Accepted terminal failure

Some challenge profiles judge only required standard output and permit a program
to terminate through a predictable exception. In that narrow environment, an
out-of-range access or exhausted input can replace an explicit bound check.

This route requires an environment audit:

- Is non-zero exit status accepted?
- Is diagnostic output ignored or compared?
- Is standard output flushed before termination?
- Is the exact exception deterministic on the target runtime?
- Could the exception occur before all required output is produced?

Treat failure-driven termination as an environment-dependent optimization, not
a general algorithmic equivalence. See
[exception-terminated iteration](../techniques/obscure/exception-terminated-iteration.md)
and the [current platform profile](../reference/code-golf-platform-profile.md).

## Multiple accepted outputs

Before implementing a canonical representation, determine whether the judge
accepts any order, witness, labeling, orientation, or value within a tolerance.
Choose the representative that removes the most sorting, storage, branching,
or literal data. Validate membership in the accepted output class rather than
comparing only with one baseline string.

Continue with [equivalent-output search](../techniques/advanced/equivalent-output-search.md).

## Before following a route

Write down:

1. the exact guaranteed domain;
2. what the judge observes;
3. the largest source-cost component;
4. the first input that could invalidate the proposed reduction.

Then choose one route. Do not apply every listed mechanism at once.
