# Compound assignment as conditional narrowing and single evaluation

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Obscure

Compound assignment is not merely textual shorthand for an ordinary assignment. For a predefined operator under specific operand constraints, C# can insert an explicit conversion back to the left operand's type, and it evaluates the left operand only once.

## Eliminate an explicit cast

Assume both `b` and `x` are `byte` values whose result is acceptable under the required overflow context.

### Baseline

```csharp
b=(byte)(b+x);
```

### Golfed variant

```csharp
b+=x;
```


The expanded-looking form `b=b+x;` does not compile because binary numeric promotion makes `b+x` an `int`. Here the predefined compound-assignment rule permits the result to be explicitly converted back to `byte` because the right operand `x` is itself implicitly convertible to the left operand's type.

Under that rule, `x op= y` behaves like `x=(T)(x op y)`, with the critical difference that the left side is evaluated only once. The cast-like behavior is conditional: for a non-shift predefined operator, `y` must be implicitly convertible to `T`. An `int` variable on the right of `byte +=` does not satisfy that requirement.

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

## Preserve a narrow type through a chained mask

Compound assignment narrows its own result, but that does not make every surrounding expression accept an `int`. For local `char` values constrained to an ASCII space or digit `'1'` through `'5'`, compare these complete functions.

### Baseline

```csharp
char f(char c,char b)=>c^=(char)(b&7);
```

### Golfed variant

```csharp
char f(char c,char b)=>c^=b&='G';
```

`'G'` is 71, whose relevant low bits are `7`. Over the declared input set, `b&='G'` therefore stores the same value as `(char)(b&7)`. The important distinction is type flow: `b&='G'` performs the narrowing assignment to `b` and the assignment expression itself has type `char`. That value can feed the outer `c^=` without an explicit cast.

The shorter-looking expression below does **not** compile:

```csharp
c^=b&7
```

`b&7` has type `int`, which is not implicitly convertible to `char`. It therefore fails the predefined compound-assignment rule before the result-narrowing step can apply. Analyze each assignment boundary independently; the rule does not accept an arbitrary wider right operand merely because the binary result could be explicitly cast back.

The Golfed variant also mutates `b`. That is unobservable in the measured expression-bodied function because `b` is a by-value parameter and is never read again. It is not automatically equivalent if a later expression consumes `b`, if the value is passed by reference, or if the mask admits different inputs.

## Return the assigned value

A compound assignment is a value-producing expression. `x+=y` returns the value stored in `x` after the operation and narrowing conversion. That result can replace a separate addition or return expression when the updated state is already the required value.

The [Nim autopsy](../../combinations/nim-telescoping-autopsy.md) uses this twice: a `char` compound assignment preserves the transition type, and `i+=...` both builds and returns the candidate's encoded output.

## Constraints

- The selected binary operator must exist for the operands.
- The implicit compound-assignment conversion must produce the intended narrowed value.
- For a predefined non-shift operator whose result needs explicit narrowing, the right operand must still be implicitly convertible to the left operand's type.
- Checked and unchecked overflow contexts can change whether narrowing throws or wraps.
- User-defined operators and conversions can make the compound and hand-expanded forms call different code.
- A dynamically bound left operand follows dynamic-binding rules instead of the normal static analysis.
- Chained compound assignments must be checked from the innermost expression outward; one narrowing assignment does not change unrelated binary-promotion rules.

## Combinations

- Particularly useful with `byte`, `sbyte`, `short`, `ushort`, and `char`, whose arithmetic normally promotes to `int`.
- Can combine with indexed mutation and postfix increments, but evaluation order must be documented.
- Can combine with C# 14 null-conditional assignment, such as `c?.X+=n`, when the receiver may be null.

## Related techniques

- [Operators and Boolean logic](../operators-and-booleans/README.md)
- [Declarations and types](../declarations-and-types/README.md)
- [Numeric-domain abuse](numeric-domain-abuse.md)
- [Side-effect expression weaving](side-effect-expression-weaving.md)
- [ASCII low-bit projections](ascii-low-bit-projections.md)
- [Telescoping state differences](telescoping-state-differences.md)

## Verification

The `byte` example was compiled with .NET SDK 10.0.400 and C# 14. The exact `char` Baseline and Golfed variant are registered in the central verification registry and were compared over every pair drawn from ASCII space and digits `'1'` through `'5'`. The invalid `c^=b&7` boundary was separately confirmed to fail with CS0266.

## Measurement summary

### Eliminate an explicit cast

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 14 | 14 |
| Golfed variant | statement | 5 | 5 |
| Saving | | 9 | 9 |

### Preserve a narrow type through a chained mask

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 38 | 38 |
| Golfed variant | function | 33 | 33 |
| Saving | | 5 | 5 |

## Entry metadata

- **Entry title:** Compound assignment as conditional narrowing and single evaluation
- **Status:** `tested`
- **Categories:** `advanced-and-obscure`, `operators-and-booleans`, `declarations-and-types`
- **Mechanisms:** `compiler`, `type-system`, `syntax`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#12245-compound-assignment>
