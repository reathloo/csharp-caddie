# Compound assignment as an implicit cast and single evaluation

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

Compound assignment is not merely textual shorthand for an ordinary assignment. C# applies an implicit conversion back to the left operand’s type and evaluates the left operand only once.

## Eliminate an explicit cast

Assume `b` is a `byte` and `x` is an `int` whose result is acceptable under the required overflow context.

### Baseline

```csharp
b=(byte)(b+x);
```

### Golfed variant

```csharp
b+=x;
```


The expanded-looking form `b=b+x;` does not compile because `b+x` is promoted to `int`. Compound assignment includes the conversion back to the type of `b`.

Conceptually, `x op= y` behaves like `x=(T)(x op y)`, with the critical difference that the left side is evaluated only once.

## Single evaluation can remove duplicated access

For an indexed left side, compare an ordinary assignment with compound assignment.

### Baseline

```csharp
a[i]=a[i]+x;
```

### Golfed variant

```csharp
a[i]+=x;
```

Compound assignment evaluates the receiver and index once before applying the operator. An expansion can repeat a long or side-effecting receiver/index expression.

This matters for shapes such as:

```csharp
a[i++]+=x;
```

An apparent expansion that writes `i++` twice is not equivalent. Preserving single evaluation manually can require a temporary, which makes the compound form structurally more valuable than its one-character surface saving suggests.

## Constraints

- The selected binary operator must exist for the operands.
- The implicit compound-assignment conversion must produce the intended narrowed value.
- Checked and unchecked overflow contexts can change whether narrowing throws or wraps.
- User-defined operators and conversions can make the compound and hand-expanded forms call different code.
- A dynamically bound left operand follows dynamic-binding rules instead of the normal static analysis.

## Combinations

- Particularly useful with `byte`, `sbyte`, `short`, `ushort`, and `char`, whose arithmetic normally promotes to `int`.
- Can combine with indexed mutation and postfix increments, but evaluation order must be documented.
- Can combine with C# 14 null-conditional assignment, such as `c?.X+=n`, when the receiver may be null.

## Related techniques

- [Operators and Boolean logic](../operators-and-booleans/README.md)
- [Declarations and types](../declarations-and-types/README.md)
- [Numeric-domain abuse](numeric-domain-abuse.md)
- [Side-effect expression weaving](side-effect-expression-weaving.md)

## Verification

The `byte` example was compiled with .NET SDK 10.0.400 and C# 14.

## Measurement summary

### Eliminate an explicit cast

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 14 | 14 |
| Golfed variant | statement | 5 | 5 |
| Saving | | 9 | 9 |

## Entry metadata

- **Entry title:** Compound assignment as an implicit cast and single evaluation
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `operators-and-booleans`, `declarations-and-types`
- **Mechanisms:** `compiler`, `type-system`, `syntax`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#12245-compound-assignment>
