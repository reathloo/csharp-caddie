---
title: Algorithmic transformations
status: syntax-reviewed
categories: [algorithmic-transformations]
mechanisms: [algorithm, arithmetic, control-flow]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [function, program]
level: advanced
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Algorithmic transformations

Changing the algorithm can save more source than shortening individual tokens.

## Merge passes

### Baseline

```csharp
for(int i=0;i<n;i++)A(i);for(int i=0;i<n;i++)B(i);
```

### Golfed variant

```csharp
for(int i=0;i<n;i++){A(i);B(i);}
```

or move one call into the iterator. The original order is all `A` calls followed by all `B` calls; the merged order alternates them. The transformation is valid only when that reordering is unobservable.

## Replace iteration with a formula

Arithmetic series, parity, modular cycles, closed recurrences, and combinatorial identities can eliminate loops. The formula must match the full input domain, including overflow and rounding behavior under the chosen numeric type.

## Stream instead of store

When the contract observes only output, generate elements directly rather than constructing a collection or final string. This can remove source for declarations, allocation, conversion, and joining.

## Replace a table with structure

Look for:

- arithmetic progressions;
- repeated differences;
- symmetry;
- bit patterns;
- modular mappings;
- shared prefixes;
- a compact hash with collision-free behavior on the declared domain.

Include decoder cost and collision constraints in the comparison.

## Reuse state

A variable can sometimes serve multiple roles at different points in the algorithm. This reduces declarations but can force conversions, complicate evaluation order, and prevent other transformations. Measure the final combined form rather than the isolated reuse.

