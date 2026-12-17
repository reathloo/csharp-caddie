# Linearize rectangular traversals

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Nested loops often exist only to enumerate a rectangular Cartesian product.
One linear index can encode both coordinates and remove a loop header.

## Recognition signal

Consider this pattern when:

- traversal is rectangular and row-major or column-major;
- dimensions are known during traversal;
- coordinates are used only by the loop body;
- total cell count and coordinate arithmetic are safe in the numeric type.

## Baseline

Assume positive width `w`, non-negative height `h`, and an existing operation
`F(y,x)`.

```csharp
for(int y=0;y<h;y++)for(int x=0;x<w;x++)F(y,x);
```

## Transformation

For row-major order, a linear index `i` maps to:

```text
y = i / w
x = i % w
```

The range `0..h*w-1` therefore enumerates the same ordered coordinate pairs.

## Golfed variant

```csharp
for(int i=0;i<h*w;i++)F(i/w,i%w);
```

## Invariant and equivalence domain

At every linear index `i`, quotient and remainder reconstruct the unique pair
whose row-major offset is `y*w+x`. The order is identical when `w>0`, `h>=0`,
and `h*w` does not overflow.

If the body already consumes flattened data, do not reconstruct coordinates at
all. Conversely, if `F` uses `y` and `x` many times, repeated division and
remainder may cost more source than the removed loop.

## Cost ledger

The transformed form removes one declaration, condition, increment, and `for`
shell. It introduces the product bound and two coordinate-decoding expressions.
The win grows when one or both coordinates can be omitted downstream.

## Counterexamples

- `w==0` makes coordinate reconstruction divide by zero while the nested form
  simply performs zero inner iterations.
- Overflow in `h*w` can shorten, extend, or eliminate the traversal.
- Ragged rows, skipped cells, serpentine order, and early row exits need another
  mapping.
- Column-major output requires the inverse coordinate assignment.

## Combination routes

- Store a fixed grid directly in row-major string order.
- Use `i++` inside indexing or output to combine access and transition.
- Replace `/` and `%` with shifts and masks for power-of-two widths when signed
  and range behavior match.
- Encode neighborhood offsets in a small lookup rather than restoring both
  coordinates repeatedly.

## Related techniques

- [Control flow and loops](../../techniques/foundations/control-flow-and-loops.md)
- [Flatten a fixed grid while writing](../../combinations/flatten-grid-while-writing.md)
- [Strings as lookup tables](../../techniques/foundations/data-packing-and-lookups.md)
- [Bitwise operations](../../techniques/foundations/bitwise-operations.md)

## Verification

Both traversals were compiled with .NET SDK 10.0.400 and C# 14. Their ordered
coordinate sequences were compared for every `h` from `0` through `8` and every
`w` from `1` through `8`. Zero width and overflowing products remain documented
outside the equivalence domain.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 47 | 47 |
| Golfed variant | statement | 33 | 33 |
| Saving | statement | 14 | 14 |

## Entry metadata

- **Entry title:** Linearize rectangular traversals
- **Status:** `tested`
- **Problem signatures:** `nested-loops`, `rectangular-grid`, `row-major-order`
- **Categories:** `problem-solving`, `algorithmic-transformations`, `control-flow-and-loops`
- **Mechanisms:** `loop-flattening`, `coordinate-encoding`, `quotient-remainder`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/iteration-statements>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators>
