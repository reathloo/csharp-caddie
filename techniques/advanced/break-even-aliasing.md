# Break-even aliasing for repeated long calls

> **Level:** Expert · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

An alias or cached delegate makes each use shorter but adds a fixed declaration. The relevant comparison is therefore the complete program, not the attractive call site.

The counts below assume ASCII source, one newline after a `using` directive, implicit access to `System`, and an existing `string x`. Replace those assumptions when the challenge uses a different wrapper.

## Static import

### Baseline call

```csharp
Console.Write(x);
```

### Golfed variant, including its declaration

```csharp
using static System.Console;Write(x);
```

The directive costs 29 bytes including its newline. Each call falls from 17 to 9 bytes, saving 8.


The exact break-even formula is `29+9n<17n`, so the static import first wins at four calls.

## Type alias

### Baseline call

```csharp
Console.Write(x);
```

### Golfed variant, including its declaration

```csharp
using C=System.Console;C.Write(x);
```

The alias costs 24 bytes including its newline, while `C.Write(x);` costs 11 instead of 17. It ties at four calls and first wins at five:

```text
24+11n<17n  =>  n>4
```

The static import is better for this isolated method. A type alias can become preferable when the same type supplies several members or a static import would introduce ambiguous unqualified names.

## Cached output delegate

With implicit `System` and a string-valued argument, compare one call with a delegate declaration paid across repeated calls.

### Baseline

```csharp
Console.Write(x);
```

### Golfed variant, including its declaration

```csharp
Action<string>w=Console.Write;
w(x);
```

The declaration costs 30 bytes; calls shrink from 17 to 5. The formula `30+5n<17n` first succeeds at three calls: 45 bytes versus 51.

This is shorter than the static import from the third call onward, but it freezes one overload signature. It is not equivalent if later calls depend on another `Console.Write` overload, interpolated-string-handler selection, or a different behavior supplied by a custom method.

## Cached input delegate

### Baseline

```csharp
Console.ReadLine()
```

### Golfed variant, including its declaration

```csharp
Func<string?>r=Console.ReadLine;
r()
```

The nullable-correct delegate is relatively expensive. In a warning-tolerant or nullable-disabled environment, `Func<string>r=Console.ReadLine;` is 31 bytes and turns each 18-byte `Console.ReadLine()` into `r()`, only 3 bytes. It first wins at three calls:

```text
31+3n<18n  =>  n>31/15
```

The nullable annotation, explicit namespace qualification, or absence of implicit `System` moves the threshold. Record the actual compilation profile rather than silently using the most favorable one.

## Combinations and traps

- A delegate can be initialized after another alias, but paying both fixed costs rarely wins unless that alias has independent uses.
- Overload resolution happens when the method group is converted to the delegate, not on every later call. This can deliberately remove later casts, but it can also change which overload would have been selected.
- An alias in an uncounted project or wrapper is an environment facility, not a source-code saving in the submitted program.
- Newlines, semicolons, and required imports belong in the count whenever the challenge measures a complete program.

## Related techniques

- [Runtime and project configuration](../foundations/runtime-and-project-configuration.md)
- [Functions, delegates, and method groups](../foundations/functions-lambdas-and-recursion.md)
- [Input and output](../foundations/input-and-output.md)

## Verification

The delegate forms were compiled with .NET SDK 10.0.400 and C# 14. The byte totals and thresholds were calculated from the complete snippets shown above; console input itself was not invoked during verification.

## Measurement summary

### Static import

| Calls | Repeated `Console.Write` | Static import plus `Write` | Result |
|---:|---:|---:|---|
| 3 | 51 | 56 | loses by 5 |
| 4 | 68 | 65 | wins by 3 |
| 5 | 85 | 74 | wins by 11 |

## Entry metadata

- **Entry title:** Break-even aliasing for repeated long calls
- **Status:** `compiled`
- **Categories:** `advanced`, `input-and-output`, `runtime-and-project-configuration`
- **Mechanisms:** `aliasing`, `environment`, `measurement`
- **Minimum C#:** 6.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/using-directive>
  - <https://learn.microsoft.com/dotnet/csharp/programming-guide/delegates/>
