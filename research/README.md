# Research direction

[C# Caddie](../README.md) · [Reference desk](../reference/README.md)

CSharp Caddie begins as a practical encyclopedia. Its structured entries are intended to support later research into how programmers discover, evaluate, combine, and communicate unusually short solutions.

The project-level sequence, deliverables, and completion gates are maintained in
the [roadmap](../ROADMAP.md). This section contains the experiments and evidence
queues that support those outcomes.

## Long-term questions

- Which opportunities do experienced C# golfers inspect first?
- How does expertise change the balance between systematic search and intuition?
- Which improvements come from language knowledge, mathematical reformulation, data representation, or algorithm replacement?
- How do constraints guide creative problem solving rather than merely restrict it?
- Which techniques transfer across challenges, and which remain narrow one-off discoveries?
- How do intermediate failed attempts contribute to a final short solution?

## Evidence layers

Future research should distinguish:

1. **Language evidence:** specification and API behavior.
2. **Experimental evidence:** compilation, tests, measurements, and counterexamples.
3. **Practice evidence:** documented solutions and contributor experience.
4. **Interview evidence:** consented accounts from experienced golfers.

## Interview boundary

Before interviews begin, define consent, quotation, attribution, anonymization, withdrawal, storage, and publication procedures. Do not store contact lists, private correspondence, or unapproved responses in this repository.

## Choose a research route

| Purpose | Read | What to expect |
|---|---|---|
| pursue a shorter candidate with a partial pass rate | [Flaky solutions](../problem-solving/flaky-solutions.md) | full-run probabilities, counterexamples, and acceptance experiments |
| investigate generator, judge, or runtime shortcuts | [Cheeses](../problem-solving/cheeses.md) | explicit dependencies, failure boundaries, and source-backed observations |
| identify the largest open opportunities | [High-leverage mechanisms](high-leverage-mechanisms.md) | demonstrated results alongside explicitly labeled hypotheses |
| explore a specific search space | [Advanced research candidates](candidates/advanced-research-fields.md) | mechanisms awaiting a complete C# win |
| design a systematic experiment | [Extreme-technique program](extreme-technique-program.md) | search strategies and verification requirements |
| compare carriers and decoders | [Packing optimizer](packing-optimizer.md) | a proposed tool and its measurement contract |
| search structured fixed data | [Grammar and recurrence synthesis](grammar-and-recurrence-synthesis.md) | straight-line grammars, generators, sparse corrections, and C# emitter costs |
| combine several state dimensions | [Product-state encodings](product-state-encodings.md) | mixed radix, bit fields, CRT, reachability, and traversal order |
| search target types and overloads | [Type-context search](type-context-search.md) | Roslyn-backed context enumeration and complete-call costs |
| harvest stable framework data | [Runtime-oracle search](runtime-oracle-search.md) | indexed BCL outputs, stability tiers, and recovery costs |
| search accepted witnesses | [Validator-aware search](validator-aware-search.md) | validator autopsy, labels, order, seeds, and counterexamples |
| plan finished research tools | [Tooling program](tooling-program.md) | Caddie CLI, Pack, Flaky Lab, Program Synthesis, and finish gates |
| examine a worked transfer analysis | [Benchmark transfer audit](go-codegolf-benchmark-transfer.md) | public solutions, reconstructed mechanisms, and limitations |
| check existing coverage | [Coverage audit](coverage-audit.md) | promoted ideas and remaining gaps |
| locate original evidence | [Source index](source-index.md) | discovery sources and primary references |

## Editorial path

Research is promoted according to the kind of evidence it produces:

```text
candidate → verified mechanism → technique entry
          → reusable structural change → foundational, advanced, or obscure technique
          → contributor-approved evidence → redacted mechanism study
```

The public [problem-solving map](../problem-solving/README.md) contains
reusable, reader-ready material. Unverified hypotheses remain in `research/`.
Long model-assisted sessions can be handed off with the
[chat research capsule](../templates/chat-research-capsule.md); its sensitive
section must be removed before any public material is promoted.

