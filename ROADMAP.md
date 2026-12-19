# CSharp Caddie roadmap

This roadmap describes the outcomes required to turn CSharp Caddie from a
documentation-first encyclopedia into a reproducible C# code-golf research and
practice platform.

It deliberately avoids calendar promises. A phase is complete only when its
exit criteria are met and the resulting evidence is available in the
repository.

## Status vocabulary

| Status | Meaning |
|---|---|
| `completed` | exit criteria are satisfied |
| `active` | this is a current project focus |
| `planned` | accepted direction, not yet active |
| `research` | mechanism is promising but the implementation or evidence is unresolved |

## Roadmap at a glance

| Phase | Outcome | Status |
|---:|---|---|
| 1 | coherent encyclopedia foundation | `completed` |
| 2 | reproducible compilation, testing, and measurement | `active` |
| 3 | representative corpus of redacted mechanism studies | `planned` |
| 4 | visible interactions between techniques | `planned` |
| 5 | search and synthesis tools that discover candidates | `research` |
| 6 | safe expert contributions and review | `planned` |
| 7 | research dataset and paper readiness | `planned` |
| 8 | publication-quality 1.0 release | `planned` |

## Guiding priorities

Work should follow this order when priorities compete:

1. preserve correctness and an explicit challenge contract;
2. improve reproducibility of existing claims;
3. document structural transformations without publishing challenge submissions;
4. automate repeated search and measurement work;
5. expand the number of techniques only when they add a distinct mechanism.

The project should not accumulate dozens of minor syntax substitutions while
important measurements remain unreproducible.

## Phase 1 — Encyclopedia foundation

**Status:** `completed`

### Outcome

A navigable C#-specific reference that separates established techniques,
problem-solving guidance, combination studies, pitfalls, and research
candidates.

### Delivered

- consistent Baseline and Golfed variant comparisons;
- explicit expression, statement, function, and program measurement scopes;
- separate character and UTF-8-byte counts;
- evidence labels such as `syntax-reviewed`, `compiled`, and `tested`;
- foundational, advanced, and obscure C# technique maps;
- a problem-solving map that routes readers to reusable techniques;
- an Exceptional Leverage showcase for structure-removing mechanisms;
- contribution, provenance, source, and metadata rules;
- a separate research area for ideas that are not ready for promotion.

### Exit criteria

- every reader-facing page is reachable from a navigation route;
- advanced entries state constraints, failure modes, evidence, and sources;
- research hypotheses are not presented as established technique claims.

## Phase 2 — Reproducible evidence

**Status:** `active`

### Outcome

One command can compile, execute, compare, and measure a documented technique
under an explicit C# and .NET profile.

### Deliverables

- [x] a UTF-8-aware source measurement tool;
- [x] machine-readable registrations for Baseline and Golfed variants;
- [x] isolated compilation and behavioral differential tests under declared
  language and runtime versions;
- [ ] exhaustive finite-domain comparison where the domain is tractable;
- [x] generated verification reports that can be checked against the registry;
- [ ] CI checks for links, source counts, compilation, tests, and status accuracy;
- [ ] a documented route from `syntax-reviewed` to `verified`.

The compact implementation lives in [`tools/Caddie.Verify/`](tools/Caddie.Verify)
with all registered comparisons in one
[`verification/cases.json`](verification/cases.json) file. Usage and evidence
boundaries are documented in [`verification/README.md`](verification/README.md).
The generated [`verification/report.md`](verification/report.md) summarizes
registered metrics; CI now rejects stale reports, missing local link targets,
and drift between registered source and technique pages. The broader CI item
stays open until prose claims and status transitions are checked more deeply.

### Exit criteria

- at least ten representative advanced entries run through the same harness;
- measured counts in those entries are generated or automatically checked;
- a failed comparison identifies the input, output, compiler profile, and
  affected entry;
- a contributor can reproduce the checks from a clean checkout.

## Phase 3 — Redacted mechanism corpus

**Status:** `planned`

### Outcome

The repository demonstrates reusable chains of algorithm, representation,
state, language, and environment changes without publishing complete challenge
submissions or reconstructable challenge payloads.

### Deliverables

- 10–15 redacted mechanism studies backed by public or contributor-approved evidence;
- coverage of strings, recurrences, grids, finite state, dynamic programming,
  number theory, combinatorial search, and non-unique output;
- independently constructed minimal Baseline/Golfed examples where executable evidence is needed;
- aggregate measurements and non-reconstructable intermediate reasoning;
- rejected branches with concrete counterexamples or complete-source losses;
- differential tests or semantic validators for every constructed example.

### Exit criteria

- at least ten constructed examples pass the Phase 2 harness;
- no single challenge family accounts for more than one third of the corpus;
- every study identifies its largest structural saving and its most important
  assumption;
- external sources have clear provenance and independently written explanations;
- no study contains a complete challenge submission or reconstructable payload.

## Phase 4 — Technique interaction map

**Status:** `planned`

### Outcome

Readers can move from one successful transformation to the next instead of
seeing techniques only as isolated entries.

### Deliverables

- `enables`, `combines with`, `conflicts with`, and `supersedes` relationships;
- common transformation chains such as equivalent-output search into streaming;
- compatibility notes for scoring, runtime, type, and side-effect constraints;
- navigation from dominant source cost to the next promising mechanism;
- examples where two individually shorter rewrites become longer when combined.

### Exit criteria

- every Exceptional Leverage entry has at least one documented incoming and
  outgoing relationship where such a relationship exists;
- every interaction links to a measured example or remains explicitly marked as
  research;
- the map does not imply compatibility when assumptions conflict.

## Phase 5 — Search and synthesis tools

**Status:** `research`

### Outcome

CSharp Caddie can generate and evaluate new candidate expressions,
representations, and state encodings rather than only documenting known ones.

### Candidate tools

- a unified Caddie CLI for count, compare, verification, and machine-readable
  candidate records;
- **Flaky Lab**, a reproducible whole-run experiment application for
  partial-success candidates, fixed failures, seeds, holdouts, and
  counterexamples;
- a finite-domain expression synthesizer with a C# type model;
- an algebraic state-numbering and transition-formula searcher;
- a hash and lookup-layout synthesizer;
- a packing and decoder break-even optimizer;
- a stable BCL metadata and formatting-table scanner;
- recurrence, finite-difference, and sparse-correction search;
- weighted-statistic and interval-predicate synthesis;
- a UTF-8-aware cost model for emitted C# source.

Flaky Lab and the finite-domain Program Synthesis track are accepted future
project directions. They are not yet implemented. Their scope, order, and
finish gates are defined in the [tooling program](research/tooling-program.md).

### Exit criteria

- at least three tools produce independently verified C# wins;
- generated candidates retain the search domain, cost model, and verification
  record;
- unsafe, environment-dependent, or compiler-specific results are labeled before
  promotion;
- search output can enter the Phase 2 harness without manual source rewriting.

## Phase 6 — Expert contributions

**Status:** `planned`

### Outcome

Experienced golfers can contribute techniques, failed searches, and
problem-solving accounts with clear consent, attribution, and technical review.

### Deliverables

- a contribution form for techniques and redacted mechanism studies;
- interview consent, quotation, attribution, anonymization, withdrawal, and
  publication rules;
- a review checklist for compiler- and environment-dependent claims;
- an approved path for anonymous or pseudonymous contributions;
- acknowledgement and provenance conventions.

### Exit criteria

- no private contact list, correspondence, or consent record is stored in the
  repository;
- contributors approve the published form of attributed material;
- contributed code and prose have compatible licensing or are independently
  reconstructed with proper provenance;
- at least two advanced entries receive external technical review.

## Phase 7 — Research and paper readiness

**Status:** `planned`

### Outcome

The repository supplies a reproducible dataset for studying code-golf problem
solving, technique discovery, and human or model-assisted optimization.

### Deliverables

- stable research questions and a technique taxonomy;
- a dataset of baselines, transformations, measurements, assumptions, and
  counterexamples;
- a protocol for comparing unaided, reference-assisted, and tool-assisted
  solution attempts;
- limitations, sampling, licensing, and reproducibility documentation;
- exportable tables and figures derived from repository evidence;
- a paper outline that distinguishes observation from causal claims.

### Exit criteria

- every reported measurement traces back to a reproducible artifact;
- the dataset distinguishes human, model, tool, and independently reconstructed
  contributions;
- study protocols and analysis criteria are fixed before collecting comparison
  results;
- another researcher can reproduce the core tables from a clean checkout.

## Phase 8 — Publication-quality 1.0

**Status:** `planned`

### Outcome

A stable public release that readers can trust as both a practical reference
and a transparent record of evidence.

### Release gates

- repository history and current files pass secret and personal-data scans;
- the documentation has no broken internal links or orphaned reader pages;
- central examples pass the reproducible evidence harness;
- the redacted mechanism corpus covers the agreed representative families;
- contribution, licensing, attribution, and citation paths are documented;
- the current platform profile is refreshed or clearly dated;
- at least one external expert review has been resolved;
- publication is explicitly approved by the repository owner.

## Intentionally outside this roadmap

- production-code readability, maintainability, or performance optimization;
- claims that a technique is globally shortest without a complete proof;
- copying private correspondence or unpublished solutions into the repository;
- supporting other programming languages as first-class technique targets;
- converting research candidates into facts merely to make the catalog larger;
- publishing the repository before an explicit publication decision.

## Updating the roadmap

Change a phase status only when work has genuinely started or its exit criteria
are satisfied. When scope changes, preserve the distinction between:

- a committed project direction;
- a current experiment;
- an attractive but unverified research hypothesis.

Concrete experiments belong under [`research/`](research). Reader-ready
material belongs in the root-level encyclopedia sections. This roadmap records
outcomes and gates, not every individual task.
