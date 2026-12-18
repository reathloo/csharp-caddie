# Search discipline for difficult code-golf problems

[C# Caddie](../README.md) · [Problem solving](README.md) · [Expert practice](../getting-started/expert-practice.md)

A difficult hole is rarely solved by applying one remembered abbreviation.
Progress comes from changing the problem representation, retaining competing
candidates, falsifying attractive shortcuts, and turning every compiler or test
result into a narrower next question. This page defines an evidence-producing
workflow for human, model-assisted, and tool-assisted search.

## Evidence boundary

The recommendations below combine three different kinds of evidence:

1. classic expert–novice and design-fixation studies from other technical
   domains;
2. program-synthesis and model-assisted search systems with executable
   evaluators;
3. repository practice: exact source ledgers, complete-source measurement, and
   counterexample retention.

The psychology studies were not conducted on C# code golfers. They motivate
testable working practices; they do not prove that a particular routine causes
better golf scores. Likewise, a generated retrospective is not direct access to
either a human's or a language model's hidden cognitive process. Treat visible
artifacts—source, hypotheses, measurements, tests, and counterexamples—as the
evidence.

## Organize by mechanism, not surface form

In classic physics studies, experts and novices differed in how they represented
and categorized problems: experts grouped by underlying principles more often,
while novices relied more on surface features. That result does not transfer
automatically to golf, but it gives a concrete training hypothesis: classify a
hole by the cost-removing mechanism before searching for familiar syntax.

Use questions such as:

- Is this fundamentally a finite mapping, a recurrence, a traversal, a state
  machine, a witness-construction problem, or fixed data?
- Which observable requirement forces the largest source component?
- Can that requirement disappear through the contract, a different output
  representative, or a stronger invariant?
- Which representation makes the transition or output rule algebraic?

The repository's [problem signatures](problem-signatures.md) provide this
mechanism-level index. A remembered challenge that looked similar is only a
hypothesis source; its technique must still satisfy the new contract.

## Externalize the contract and cost model

Before generating solutions, write a compact contract card:

| Field | Record |
|---|---|
| domain | every guaranteed input range, alphabet, shape, and bound |
| observation | stdout normalization, exit status, stderr, order, and side effects |
| freedom | alternative outputs, labels, witnesses, tolerances, or whitespace |
| profile | compiler, runtime, imports, wrapper, culture, and timeout |
| score | characters, UTF-8 bytes, and exact submission scope |
| dominant cost | the largest removable source responsibility |

This prevents a candidate from silently solving a friendlier problem. It also
turns feedback into a diagnosis: a compiler error concerns the C# profile; a
counterexample concerns the equivalence domain; a longer complete source
concerns the cost model.

## Build a candidate portfolio before polishing

Examples can cause design fixation: experiments in engineering design found
that exposure to example solutions could constrain later designs, including
reproducing undesirable features. A practical defense is to postpone detailed
polishing and deliberately produce several solution families.

For a hard hole, retain at least three families when the contract permits them:

```text
direct computation
alternate representation or algebraic state
lookup, generation, synthesis, or accepted-output search
```

This is not a claim that three is psychologically optimal. It is an auditable
search rule that prevents the first plausible spelling from becoming the only
branch. Two equal-length candidates remain useful when they expose different
next transformations.

Record each serious candidate in a ledger:

| Field | Purpose |
|---|---|
| exact source | makes recounting and restoration possible |
| complete score | prevents local savings from hiding adapter cost |
| family and mechanism | measures search diversity |
| assumptions | exposes conditional correctness |
| strongest evidence | separates compilation from behavior |
| first counterexample | prevents rediscovering the same false win |
| next cheap experiment | keeps the branch actionable |

## Alternate generation and falsification

Do not spend a whole session only producing ideas or only attacking one idea.
Use a short loop:

1. **Generate:** propose a structural candidate that removes a named cost.
2. **Predict:** state the required invariant and likely failure boundary.
3. **Price:** write enough complete C# to expose carrier, decoder, imports, and
   adaptation.
4. **Falsify:** compile, test boundaries, and seek the smallest distinguishing
   input.
5. **Retain or reject:** keep valid branches; attach a counterexample or losing
   break-even to rejected ones.
6. **Reframe:** after a material rewrite, revisit contract, representation,
   state, control, and library choices.

This mirrors the useful part of counterexample-guided synthesis: a candidate is
generated from the current specification, a verifier returns a counterexample,
and the next search round must account for it. Random tests can discover
counterexamples, but only finite-domain exhaustion or a proof establishes a
universal finite-domain claim.

## Separate discovery score from final score

During exploration, use two scores:

- **final score:** exact characters and UTF-8 bytes of the complete submission;
- **discovery score:** a richer experimental signal such as failing cases,
  cross-class collisions, decoder overhead, or distance to an accepted output.

A binary pass/fail signal says little about how to improve a candidate.
FunSearch reports that its approach is best suited to problems with an efficient
evaluator, rich improvement feedback, and an isolated program part to evolve.
Those conditions suggest when an automated or model-assisted search loop is a
good fit; they are not requirements for ordinary manual golf.

Never substitute discovery score for correctness. The final gate remains the
challenge validator or an independently justified oracle over the declared
domain.

## Human and model-assisted roles

Do not describe a language model as thinking like a human golfer. Use a division
of work based on observable strengths:

| Role | Suitable work | Required control |
|---|---|---|
| human | freeze the contract, recognize mathematical structure, judge useful abstractions, approve publication | write assumptions and challenge freedoms explicitly |
| model | generate diverse candidate families, translate mechanisms, propose tests, summarize session artifacts | demand exact source, evidence labels, and counterexamples |
| search tool | enumerate bounded grammars, mutate constants, deduplicate behavior, rank exact cost | declare grammar, bounds, seed, and cost model |
| compiler/runtime | reject invalid syntax, bind overloads, execute candidates | pin the profile and capture diagnostics |
| oracle/validator | decide semantic acceptance | test the same observation model as the judge |

AlphaCode demonstrated a pipeline based on large-scale program generation,
behavioral filtering, and clustering before selecting a small submission set.
The transferable process lesson is not that volume alone solves a hole; it is
that candidate diversity and executable filtering are separate stages.

For C# golf, ask the model for structurally distinct candidates, not ten lexical
variations of one loop. Then use compilation and differential testing as the
filter. Preserve surprising valid candidates even when they are not yet the
shortest: they may unlock a different representation or decoder.

## Do not archive invented reasoning

Retrospective explanations can be useful records of visible decisions, but
self-reports are not reliable transcripts of all causal mental processes.
Research on verbal reports explicitly warns against inferring inaccessible
processes from plausible explanations. The repository therefore records:

- what candidate was produced;
- what change was made;
- what source responsibility disappeared;
- what measurement changed;
- what test or counterexample followed;
- which conclusion is measured, source-backed, reported, or derived.

It does not store a reconstructed hidden chain of thought as evidence. After a
long productive chat, use the
[chat research capsule](../templates/chat-research-capsule.md) to capture the
session without publishing the winning source.

## Time-box hypotheses, not correctness

A time box determines when to reassess a search family; it never converts an
untested candidate into an acceptable result.

At the end of a block, choose one of four explicit states:

- **retain:** valid and still has an identified shortening route;
- **park:** plausible, but the next experiment costs more than its expected
  information;
- **reject:** invalid with a counterexample or longer at complete scope;
- **promote:** best current candidate passes the planned evidence gate.

Restart structural search when lexical changes stop improving the dominant
cost, when a leaderboard gap remains much larger than plausible punctuation
savings, or when a new representation changes available C# mechanisms. A gap
does not identify the hidden technique; it only justifies another search layer.

## Practice with feedback and isolation

Deliberate-practice research emphasizes focused tasks, knowledge of results,
and feedback rather than mere repetition. For code golf, construct narrow
drills whose result can be checked:

- synthesize a finite mapping, then exhaust its domain;
- replace one transition table by arithmetic and verify every edge;
- find three representations for the same fixed data and price full decoders;
- repair a shortest invalid candidate from its first counterexample;
- replay a known transformation chain without seeing the final source;
- explain why an attractive foreign-language trick loses in complete C#.

These exercises train a named search operation. Repeatedly shortening already
familiar syntax measures speed on that syntax, not breadth of structural
search.

## Session closeout

End a substantial session with facts that another session can resume:

1. current best exact source and both scores;
2. strongest alternative family;
3. largest measured structural saving;
4. smallest unresolved counterexample or evidence gap;
5. one cheapest decisive next experiment;
6. a sanitized reusable finding, if one exists.

Rank is an outcome, not the research record. A useful closeout remains valuable
even when the session does not improve the leaderboard, provided it establishes
a reusable boundary or eliminates a plausible search family.

## Sources and limits

- [Chi, Feltovich, and Glaser, *Categorization and Representation of Physics Problems by Experts and Novices* (1981)](https://www.cmu.edu/teaching/resources/Research/cognitive/Chi1981.pdf)
- [Larkin et al., *Expert and Novice Performance in Solving Physics Problems* (1980)](https://doi.org/10.1126/science.208.4450.1335)
- [Jansson and Smith, *Design Fixation* (1991)](https://doi.org/10.1016/0142-694X(91)90003-F)
- [Nisbett and Wilson, *Telling More Than We Can Know* (1977)](https://doi.org/10.1037/0033-295X.84.3.231)
- [Ericsson, Krampe, and Tesch-Römer, *The Role of Deliberate Practice in the Acquisition of Expert Performance* (1993)](https://doi.org/10.1037/0033-295X.100.3.363)
- [Solar-Lezama, *Program Synthesis by Sketching* (2008)](https://www2.eecs.berkeley.edu/Pubs/TechRpts/2008/EECS-2008-176.html)
- [Li et al., *Competition-Level Code Generation with AlphaCode* (2022)](https://doi.org/10.1126/science.abq1158)
- [Romera-Paredes et al., *Mathematical Discoveries from Program Search with Large Language Models* (2024)](https://doi.org/10.1038/s41586-023-06924-6)

The cited cognitive studies establish results in their own experimental tasks,
not direct causal effects on code-golf performance. The workflow on this page is
a repository protocol derived from those results and from executable-search
practice; its usefulness should be evaluated through recorded sessions rather
than asserted in advance.
