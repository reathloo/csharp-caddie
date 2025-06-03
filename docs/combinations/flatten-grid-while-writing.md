# Flatten a fixed grid while writing

> **Level:** Advanced · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

A fixed 3×3 character grid is written in row-major order. Replacing the
multidimensional array with a string removes both the data structure and one
loop; postfix increment then combines indexing with the state transition.

## Baseline

```csharp
for(int y=0;y<3;y++)for(int x=0;x<3;x++)Console.Write(new[,]{{'A','B','C'},{'D','E','F'},{'G','H','I'}}[y,x]);
```

## Golfed variant

```csharp
for(int i=0;i<9;)Console.Write("ABCDEFGHI"[i++]);
```

## How the combination works

- The literal already stores the grid in required output order.
- A one-dimensional index replaces `y` and `x`.
- `i++` yields the current index and advances the next iteration.
- Writing directly avoids constructing another output buffer.

## Boundaries and failure modes

- The traversal order and dimensions must be fixed.
- The grid must not be mutated or indexed by coordinates elsewhere.
- A changed row width may make coordinate arithmetic necessary again.
- Both snippets omit a trailing newline.

## Related techniques

- [Control flow and loop flattening](../techniques/control-flow-and-loops/README.md)
- [Strings as lookup tables](../techniques/data-packing-and-lookups/README.md)
- [Side-effect expression weaving](../techniques/advanced-and-obscure/side-effect-expression-weaving.md)

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 110 | 110 |
| Golfed variant | statement | 49 | 49 |
| Saving | statement | 61 | 61 |

## Entry metadata

- **Entry title:** Flatten a fixed grid while writing
- **Status:** `syntax-reviewed`
- **Categories:** `combinations`, `control-flow-and-loops`, `data-packing-and-lookups`
- **Mechanisms:** `algorithm`, `encoding`, `side-effects`, `output`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>
  - <https://learn.microsoft.com/dotnet/api/system.console.write>
