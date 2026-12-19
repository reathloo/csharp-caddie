# Weaving state changes through value expressions

> **Level:** Expert · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

The shortest golf expression often makes one operation perform three jobs: produce a value, mutate state, and decide control flow.

## Post-decrement as value and transition

### Baseline

```csharp
while(n>0){n--;F(n);}
```

### Golfed variant

```csharp
while(n-->0)F(n);
```

The condition parses as `n-- > 0`. The comparison sees the old value while the next iteration receives the decremented value.

This is more than replacing `n--` elsewhere. It removes a separate update site and can intentionally leave `n==-1` after termination. That final value may become useful in later indexing or arithmetic.

## Force a side effect with non-short-circuit Boolean operators

For `bool` operands, `&` and `|` always evaluate both sides. Compare a short-circuit expression with one that forces the side effect.

### Baseline

```csharp
false&&++x>0
```

### Golfed variant

```csharp
false&++x>0
```

The result is always false, but `x` is incremented. The golfed expression is one byte shorter here, and can force a state transition while simultaneously producing a Boolean required by an enclosing expression.

## Neutralize a value without discarding its side effect

### Baseline

```csharp
x+=0;a[i]++;
```

### Golfed variant

```csharp
x+=++a[i]*0
```

increments `a[i]`, multiplies the produced value by zero, and therefore leaves `x` unchanged. Alone this is longer than `a[i]++;`; it becomes useful when grammar or surrounding structure already requires one value-producing expression.

Variants include:

- `e*0` to preserve numeric side effects while producing zero;
- `e&0` to preserve integral side effects while producing zero;
- `e|0` to preserve an integral value while forcing a desired type;
- `e^e` only when evaluating `e` twice is safe and useful;
- assignment expressions whose assigned value feeds a comparison or another assignment.

## Use the `for` header as a state machine

The initializer and iterator sections accept comma-separated statement expressions. A loop can distribute its algorithm across all three header slots:

```csharp
for(i=0,j=1;i<n;Write(j),j*=3)i++;
```

Possible jobs include initialization, output, multiple state transitions, input consumption, and index movement. The body may then become one expression or disappear entirely.

## Evaluation order is a resource

C# evaluates ordinary operator operands left to right. Golf code can therefore deliberately arrange assignments and increments so later operands consume the new state.

If the left operand reads a scalar and the right operand mutates it, subtraction can expose one old-to-new transition directly:

```csharp
c-(c^=b)
```

Summing a chain of such differences cancels every intermediate state. The reusable form, overflow boundary, and measured comparison are documented in [telescoping state differences](../advanced/telescoping-state-differences.md).

This is valid only when the chosen operator does not short-circuit the required operand. `&&`, `||`, `??`, `?.`, and `?:` evaluate some operands conditionally.

## Combination pattern

A high-density loop often follows this shape:

```text
old state -> comparison -> postfix mutation -> body side effect
          -> iterator output -> second mutation -> next comparison
```

Document the timeline explicitly. Two expressions with the same final values can still differ in output order, exception timing, or which array index they access.

## Related techniques

- [Tuple expression sequencing](tuple-expression-sequencing.md)
- [Operators and Boolean logic](../foundations/operators-and-booleans.md)
- [Control flow and loops](../foundations/control-flow-and-loops.md)
- [Compound-assignment conversions](compound-assignment-conversions.md)
- [Telescoping state differences](../advanced/telescoping-state-differences.md)
- [Flatten-grid combination](../../combinations/flatten-grid-while-writing.md)

## Provenance

The public Leibniz-golf solution was a discovery source for dense loop-state
placement. The isolated C# comparisons, measurements, constraints, and
explanations on this page were independently reconstructed for this reference.

## Verification

Post-decrement termination, forced Boolean evaluation, and zero-valued side-effect embedding were compiled and executed with .NET SDK 10.0.400 and C# 14.

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Post-decrement loop state | statement | 21 | 17 | 4 |
| Force a Boolean side effect | expression | 12 | 11 | 1 |
| Neutralize a value, keep its effect | statements | 12 | 11 | 1 |

## Entry metadata

- **Entry title:** Weaving state changes through value expressions
- **Status:** `compiled`
- **Categories:** `obscure`, `operators-and-booleans`, `control-flow-and-loops`
- **Mechanisms:** `side-effects`, `evaluation-order`, `control-flow`, `arithmetic`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/boolean-logical-operators>
  - <https://codegolf.stackexchange.com/questions/49135/leibniz-golf-in-c/49139>
