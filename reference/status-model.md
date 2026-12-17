# Status model

Status describes evidence, not how interesting a technique appears.

| Status | Meaning |
|---|---|
| `draft` | Captured but not reviewed for the reference |
| `syntax-reviewed` | Reviewed against known C# syntax and semantics, but not necessarily compiled here |
| `compiled` | Compiled in the declared environment |
| `tested` | Exercised against declared examples and relevant boundaries |
| `verified` | Semantics, measurements, constraints, tests, and sources reviewed |
| `environment-dependent` | Correctness or size relies on a specific environment |
| `invalidated` | Investigated and shown invalid or non-beneficial under the declared profile |

Status is not necessarily monotonic. A previously tested technique can return to an earlier state if its environment changes or a counterexample invalidates its equivalence claim.

For [flaky solutions](../problem-solving/flaky-solutions.md) and
[cheeses](../problem-solving/cheeses.md),
record the acceptance objective and observed full-run pass rate separately from
status. `tested` may describe an experiment with known failures; it must not
imply universal correctness. A counterexample invalidates an equivalence claim
but does not automatically discard an explicitly probabilistic candidate.

Phase 1 normally uses `draft` and `syntax-reviewed`. Stronger labels require evidence that the repository does not yet systematically produce.

