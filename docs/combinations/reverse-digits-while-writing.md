---
title: Reverse positive integer digits while writing
status: syntax-reviewed
categories: [control-flow-and-loops, input-and-output, algorithmic-transformations]
mechanisms: [control-flow, arithmetic, environment]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [statement, program]
level: intermediate
applicability: narrow-special-case
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Reverse positive integer digits while writing

Suppose `a` is a positive base-10 integer and the goal is to write its digits in reverse order.

## Stream digits through loop state

### Baseline

```csharp
while(a>0){Console.Write(a%10);a/=10;}
```

### Golfed variant

```csharp
for(;a>0;Console.Write(a%10),a/=10);
```

This combines three ideas:

1. use remainder to obtain the last decimal digit;
2. use integer division to remove that digit;
3. place both operations in the `for` iterator and use an empty body.

## Constraints

- `a` must be positive for this exact loop contract.
- Input `0` produces no output; a challenge requiring `0` needs another form.
- Negative values produce signed remainders and do not meet the stated output contract.
- `Console.Write` is fully counted here; replacing it with `Write` requires a separately counted static import or supplied environment.
- Mutation of `a` is part of the algorithm.

## Why this is a case study

No single token substitution explains the saving. The result comes from representing reversal as streamed output and reorganizing loop structure around destructive numeric state.

