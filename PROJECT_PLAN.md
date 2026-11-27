# CSharp Caddie Project Plan

## Status

Approved on 2026-11-25. Phase 2 deep research began on 2026-11-25. This file is the durable implementation plan for the project.

## Identity

- **Project:** CSharp Caddie
- **Display form:** C# Caddie
- **Repository slug:** `csharp-caddie`
- **Subtitle:** *The open encyclopedia of C# code golf techniques*
- **Language:** English
- **Initial license:** MIT for original repository content
- **Visibility:** Local and private until explicitly approved for publication

## Mission

Build an extensible C#-only code-golf reference that explains both familiar and obscure shortening techniques. Each entry should help readers discover an alternative, understand why it works, identify its constraints, compare characters and UTF-8 bytes, and find techniques that combine well.

The encyclopedia is also intended to become a reproducible knowledge base for later research into problem-solving strategies, creative reasoning, and the practices of experienced code golfers.

## Editorial principles

1. Prefer precise, qualified claims over universal claims.
2. Call the comparison form a **baseline**, not “normal code.”
3. Separate expression, statement, function, and full-program measurements.
4. Count UTF-8 bytes rather than visual width; do not use bits unless a competition explicitly scores bits.
5. State input-domain, type, side-effect, overflow, culture, encoding, compiler, and runtime assumptions where relevant.
6. Group closely related techniques on one page, but keep distinct mechanisms separate.
7. Explain negative results and tempting invalid transformations.
8. Treat code golf as a constrained activity, not as production-code guidance.
9. Do not publish private contact information, outreach drafts, or unapproved interview material.
10. Do not copy third-party prose or distinctive solutions into MIT-licensed content. Reproduce ideas independently and preserve provenance.
11. Keep foundational material as an entry path, but prioritize new entries that expose non-obvious C# semantics, modern runtime APIs, packed representations, or structural algorithm changes.
12. Do not promote an ordinary API catalogue item as a technique without a concrete shortening mechanism or an unusually important semantic interaction.
13. Label compared code blocks consistently as **Baseline** and **Golfed variant**. Place measurement tables after the explanation, assumptions, and failure cases, immediately before the final entry-metadata block.
14. Keep the page header compact: show only level, applicability, risk, and obscurity in one horizontal summary line. Put the complete metadata and sources at the end of the page.

## Phase 1: Markdown encyclopedia

Phase 1 is documentation-first:

- Create the repository structure and editorial foundation.
- Transform useful supplied concepts into original English documentation.
- Build category guides, technique pages, combinations, pitfalls, references, and research candidates.
- Review examples for plausibility and C# syntax rules.
- Store reader-facing metadata in a consistently labelled footer that can also be parsed by later tooling.
- Use only `draft` or `syntax-reviewed` unless stronger verification actually occurred.
- Do not add permanent `.cs` fixtures, a test project, or an automated verifier yet.

## Phase 2: Research and verification

After the raw knowledge corpus has been captured:

- Research less-known techniques and combinations in depth.
- Pin the compiler and SDK environment.
- Add compilation fixtures and automated output comparison.
- Measure exact characters and UTF-8 bytes from the displayed source.
- Add boundary, exception, overflow, culture, Unicode, and side-effect tests.
- Use property-based testing where it materially improves confidence.
- Promote entries through `compiled`, `tested`, and `verified` statuses only with evidence.
- Complete publication-grade citations and licensing review.

## Reference environment

- .NET 10
- C# 14
- UTF-8 without BOM
- LF line endings
- No preview features in the stable reference corpus

Each technique still records the minimum language/runtime version it needs.

## Measurement scopes

- `expression`: only the expression shown
- `statement`: the complete statement, including required punctuation
- `function`: the complete submitted function or lambda under a stated signature
- `program`: the complete source file under a stated build profile

Measurements from different scopes must not be compared as if they were equivalent scores.

## Technique-page contract

Each mature page should contain:

1. Summary
2. Baseline and golfed variant
3. Character and UTF-8-byte comparison
4. Measurement scope
5. Explanation
6. Constraints
7. Advantages and trade-offs
8. Counterexample or failure mode
9. Minimum C#/.NET version
10. Useful combinations
11. Related techniques
12. Sources and attribution where applicable
13. Complete entry metadata as the final section

## Classification axes

- **Learning level:** foundational, intermediate, advanced, expert
- **Applicability:** general, common-constraint, narrow-special-case
- **Risk:** safe, assumption-sensitive, implementation-dependent, exploit-like
- **Mechanism:** syntax, type-system, control-flow, algorithm, arithmetic, encoding, library, compiler
- **Obscurity:** familiar, uncommon, obscure, esoteric
- **Impact:** local, structural, data-dependent

These are editorial labels, not objective scientific scores.

## Status model

- `draft`: captured but not yet reviewed
- `syntax-reviewed`: checked against known C# syntax and semantics, but not compiled for this project
- `compiled`: compiled in the stated environment
- `tested`: exercised against defined examples and relevant boundaries
- `verified`: measurement, semantics, constraints, sources, and tests reviewed
- `environment-dependent`: relies on a specific compiler/runtime/configuration
- `invalidated`: investigated and shown invalid or non-beneficial under the stated profile

Status remains metadata-first in Phase 1 rather than a prominent reader-facing badge.

## Planned information architecture

```text
docs/getting-started/
docs/techniques/
  declarations-and-types/
  operators-and-booleans/
  control-flow-and-loops/
  arithmetic-and-numerics/
  bitwise-operations/
  characters-and-unicode/
  strings-and-text/
  data-packing-and-lookups/
  collections-and-linq/
  input-and-output/
  formatting/
  functions-lambdas-and-recursion/
  pattern-matching/
  compiler-and-language-rules/
  runtime-and-project-configuration/
  algorithmic-transformations/
docs/combinations/
docs/pitfalls/
docs/reference/
research/candidates/
templates/
```

Create categories only when they contain useful material.

## Source-material boundary

Supplied planning material is input, not a repository artifact. Do not copy, sanitize, archive, or commit it. Extract useful ideas only, rewrite them independently in English, merge duplication, omit private data and outreach text, and preserve source provenance separately where it is known.

## Community model

- Ideas may begin as issues.
- Mature techniques may be submitted through pull requests using a template.
- Contributions identify scope, constraints, language/runtime requirements, measurements, and provenance.
- A contribution is not `verified` merely because it was merged.

## Publication gate

Keep the project private until explicitly approved. Before a public release:

- stabilize the schema and navigation;
- verify a representative core across multiple categories;
- run source and license review;
- remove all private or unapproved material;
- make measurement profiles reproducible;
- ensure no status overstates the evidence.

## Authorization boundary

Authorized now: initialize the local Git repository and create/edit the local project files.

Not authorized without a separate explicit request: commit, push, create a remote repository, publish, release, deploy, or contact third parties.

## Implementation checklist

- [x] Initialize local Git repository
- [x] Add repository policies and project overview
- [x] Add glossary and reference documentation
- [x] Add getting-started learning path
- [x] Add technique template and metadata contract
- [x] Inventory and transform the initial useful source concepts
- [x] Add category indexes and grouped technique pages
- [x] Add initial combinations and case studies
- [x] Add pitfalls and failed-idea documentation
- [x] Add research scope and candidates
- [x] Check Markdown structure, links, terminology, privacy, and Git state
- [x] Define the extreme-technique research program
- [x] Add the first compiler-checked esoteric technique set
- [ ] Build the finite-domain expression and hash synthesizers
- [ ] Mine public C# solution revisions into credited solution autopsies
- [ ] Incorporate consented expert interviews after the interview protocol exists

