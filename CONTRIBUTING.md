# Contributing to CSharp Caddie

CSharp Caddie welcomes corrections, counterexamples, new C# techniques, combinations, and well-documented failed ideas.

## Before proposing a technique

Check that the contribution:

- concerns C# rather than a different language or a C#-inspired golfing dialect;
- demonstrates a concrete source-length opportunity;
- declares whether it compares an expression, statement, function, or program;
- states all required type, input, side-effect, overflow, culture, encoding, compiler, and runtime constraints;
- does not describe production-code readability or speed as though those were code-golf scores;
- identifies the source or inspiration when the contribution is not independently derived.

Ideas without a demonstrated saving may still belong under `research/candidates/`.

## Choose the primary location

Every technique has one primary page:

- `techniques/foundations/` for fundamental, relatively broadly applicable
  language, library, and simpler algorithmic techniques;
- `techniques/advanced/` for demanding algorithmic transformations, complex
  language mechanisms, and advanced optimizations based on regular,
  explainable C# behavior;
- `techniques/obscure/` for rare, counterintuitive, or unusual techniques,
  especially compiler quirks, runtime behavior, exceptional language
  mechanisms, unsafe code, and environment-dependent leverage.

Obscure has precedence for primary placement. A technique whose defining
mechanism is unusual belongs under `techniques/obscure/` even when it is easy to
apply. Difficulty alone does not make a technique obscure.

Use metadata and `techniques/catalog.md` for secondary topics instead of
duplicating the page. Problem recognition and search guidance stay under
`problem-solving/`; reusable transformations themselves belong in the
appropriate technique level. Deliberate
partial-success candidates and environment shortcuts belong in
`problem-solving/flaky-solutions.md` and `problem-solving/cheeses.md`.

## Writing an entry

Start from [`templates/technique-template.md`](templates/technique-template.md). Group variants that share the same underlying mechanism and constraints. Split techniques when their reasoning or failure modes differ materially.

Use the canonical terms from [`GLOSSARY.md`](GLOSSARY.md): **baseline**, **golfed variant**, **constraint**, **measurement scope**, and **equivalence domain**.

Label each compared code block locally as **Baseline** or **Golfed variant** so readers never have to infer which is which from the prose. Put the explanation, constraints, counterexamples, and combinations before the measurement summary. Keep the complete `Entry metadata` section, including sources, at the very end of the page.

Directly below the H1 heading, use the compact summary line from the template. It contains only level, applicability, risk, and obscurity and should remain on one Markdown line so GitHub renders it horizontally when space permits.

Algorithmic techniques use the same template. Include its recognition signal,
transformation, invariant, and cost-ledger sections when the entry changes more
than local syntax.
Do not publish complete challenge submissions or enough challenge-specific
constants, payloads, and intermediate steps to reconstruct one. Extract the
reusable mechanism and demonstrate it with an independently constructed minimal
example instead. Do not present a research hypothesis as an established
transformation.

## Evidence and status

Do not overstate validation:

- `draft` means captured but not reviewed;
- `syntax-reviewed` means reviewed against known C# rules but not necessarily compiled here;
- `compiled`, `tested`, and `verified` require corresponding evidence.

During the documentation-first phase, most new entries will be `draft` or `syntax-reviewed`.

Reproducible Baseline/Golfed comparisons belong in the central
[`verification/cases.json`](verification/cases.json) registry. Do not create a
new test project for each entry; the shared verifier builds isolated temporary
projects from the registry.

## Source and license rules

By contributing original content, you agree to provide it under the repository’s MIT license. That does not relicense third-party content.

- Do not copy prose or distinctive solutions from another source.
- Explain techniques in your own words and use an independently constructed minimal example.
- Link the source that inspired or documented a non-obvious technique.
- For private or current leaderboard material, publish only contributor-approved
  aggregate evidence and non-reconstructable mechanism descriptions.
- Follow the source’s attribution and share-alike requirements where applicable.
- Never add private contact details or unapproved correspondence.

## Pull-request checklist

- [ ] The page uses the compact header and final metadata block from the template.
- [ ] The measurement scope is explicit.
- [ ] Counts refer to the exact snippets shown.
- [ ] Constraints and at least one failure mode are documented.
- [ ] Version requirements are stated.
- [ ] Related techniques and useful combinations are linked where possible.
- [ ] Sources and provenance are recorded.
- [ ] The claimed status matches the evidence.
- [ ] No complete challenge submission or reconstructable challenge payload is included.

