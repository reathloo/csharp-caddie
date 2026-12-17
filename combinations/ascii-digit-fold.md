# Fold ASCII digits with LINQ

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

For a non-empty or empty string containing only ASCII decimal digits, return the
sum of its digit values. Character arithmetic removes parsing, `Sum` removes the
explicit accumulator, and an expression body removes function scaffolding.

## Baseline

```csharp
int F(string s){var r=0;foreach(var c in s)r+=int.Parse(c+"");return r;}
```

## Golfed variant

```csharp
int F(string s)=>s.Sum(c=>c-48);
```

## How the combination works

ASCII digits are contiguous, so subtracting `48` converts `'0'..'9'` to
`0..9`. LINQ then folds the projected values into a sum.

## Boundaries and failure modes

- Every character must be an ASCII digit.
- `int.Parse` accepts some inputs that this character projection does not model.
- The sum must fit in `int` under the challenge's input limits.
- LINQ must already be available under the measured environment.

## Related techniques

- [Characters and Unicode](../techniques/foundations/characters-and-unicode.md)
- [Collections and LINQ](../techniques/foundations/collections-and-linq.md)
- [Expression-bodied functions](../techniques/foundations/functions-lambdas-and-recursion.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 72 | 72 |
| Golfed variant | function | 32 | 32 |
| Saving | function | 40 | 40 |

## Entry metadata

- **Entry title:** Fold ASCII digits with LINQ
- **Status:** `syntax-reviewed`
- **Categories:** `combinations`, `characters-and-unicode`, `collections-and-linq`
- **Mechanisms:** `encoding`, `library`, `syntax`, `algorithm`
- **Minimum C#:** 3.0
- **Minimum runtime:** .NET 3.5
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.linq.enumerable.sum>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/char>
