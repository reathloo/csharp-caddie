# Pitfalls and failed ideas

[C# Caddie](../README.md) · [Reference desk](../reference/README.md)

Invalid shortcuts are reusable knowledge. This section records why an attractive
rewrite fails, becomes longer at complete scope, or works only under a narrower
domain than it first appears.

## Start here

- [Common false optimizations](common-false-optimizations.md) covers source
  counting, numeric domains, evaluation order, Unicode, LINQ, and equivalence.
- [Flaky solutions](../problem-solving/flaky-solutions.md) covers deliberate
  partial-success strategies and how to measure them.
- [Cheeses](../problem-solving/cheeses.md) covers contract, generator, judge,
  runtime, and environment-specific shortcuts.

## A quick rejection checklist

Before keeping a candidate, ask:

- Did its type or selected overload change?
- Does it evaluate an expression more often or in a different order?
- Does it preserve empty, negative, overflow, Unicode, and culture cases?
- Did it add an import, declaration, decoder, or project requirement?
- Are both variants measured at the same scope?

When a failed candidate exposes a general rule, document it beside the related
technique and link back here.
