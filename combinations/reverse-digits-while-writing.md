# Reverse positive integer digits while writing

> **Level:** Intermediate · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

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

## Related techniques

- [Control flow and loops](../techniques/foundations/control-flow-and-loops.md)
- [Input and output](../techniques/foundations/input-and-output.md)
- [Algorithmic transformations](../techniques/advanced/algorithmic-transformations.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 38 | 38 |
| Golfed variant | statement | 36 | 36 |
| Saving | statement | 2 | 2 |

## Entry metadata

- **Entry title:** Reverse positive integer digits while writing
- **Status:** `syntax-reviewed`
- **Categories:** `control-flow-and-loops`, `input-and-output`, `algorithmic-transformations`
- **Mechanisms:** `control-flow`, `arithmetic`, `environment`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
  - <https://learn.microsoft.com/dotnet/api/system.console.write>
