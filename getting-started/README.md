# Getting started

[C# Caddie](../README.md) · [Reference desk](../reference/README.md)

Code golf rewards short source, but the shortest-looking fragment is often not
the shortest valid submission. This path teaches the decisions that matter
before individual tricks.

## Pick a starting point

| Your question | Read |
|---|---|
| What exactly am I allowed to shorten? | [Contracts, correctness, and measurement](concepts-and-measurement.md) |
| How do I improve a working solution? | [Systematic solving workflow](solving-workflow.md) |
| Which structural idea fits this problem? | [Problem-solving map](../problem-solving/README.md) |
| How do I train beyond memorized tricks? | [Expert practice](expert-practice.md) |
| How do I preserve alternatives, counterexamples, and model-assisted findings? | [Search discipline](../problem-solving/search-discipline.md) |
| How do I import ideas from other languages? | [Cross-language transfer](cross-language-transfer.md) |
| How do I understand dense golfed C#? | [Reading golfed C#](reading-golfed-csharp.md) |
| Which technique fits my current bottleneck? | [Technique catalog](../techniques/catalog.md) |

## Recommended route

```text
challenge contract
      ↓
correct baseline
      ↓
measurement scope
      ↓
representation or algorithm change
      ↓
local syntax savings
      ↓
boundary check and recount
```

> [!TIP]
> Keep the challenge guarantees beside the code. Input range, encoding,
> wrapper, imports, and accepted output are optimization resources.

## After the foundation

- Browse [techniques by mechanism](../techniques/README.md).
- Route difficult problems by their [observable signatures](../problem-solving/problem-signatures.md).
- Use the [expert practice protocol](expert-practice.md) to build search skill.
- Translate mechanisms with the [cross-language guide](cross-language-transfer.md).
- Browse [advanced techniques](../techniques/advanced/README.md) or
  [obscure techniques](../techniques/obscure/README.md).
- Study [complete combinations](../combinations/README.md).
- Check [common false optimizations](../pitfalls/common-false-optimizations.md)
  before accepting a clever rewrite.
