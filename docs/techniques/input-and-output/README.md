# Console input and output

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Foundational · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Familiar

Input/output often dominates a small C# program, so environment rules matter as much as local syntax.


<details>
<summary>On this page</summary>

- [One ASCII digit](#one-ascii-digit)
- [One line as an integer](#one-line-as-an-integer)
- [Read all whitespace-separated tokens](#read-all-whitespace-separated-tokens)
- [Alias repeated calls only after break-even](#alias-repeated-calls-only-after-break-even)
- [`Write` returns `void`](#write-returns-void)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## One ASCII digit

### Baseline

```csharp
int n=int.Parse(Console.ReadLine());
```

### Golfed variant

```csharp
int n=Console.Read()-48;
```

is a compact parser only when the next input character is exactly one ASCII digit. `Console.Read()` returns `-1` at end of input and does not skip whitespace.

## One line as an integer

### Baseline

```csharp
var s=Console.ReadLine();int n=int.Parse(s);
```

### Golfed variant

```csharp
int n=int.Parse(Console.ReadLine());
```

uses the current culture and assumes a non-null, valid line. Nullability annotations do not change the runtime result, but project warnings can affect whether a submission is accepted under “warnings as errors.”

## Read all whitespace-separated tokens

### Baseline

```csharp
var a=new List<int>();string s;while((s=Console.ReadLine())!=null)a.AddRange(s.Split().Select(int.Parse));
```

### Golfed variant

```csharp
Console.In.ReadToEnd().Split().Select(int.Parse)
```

can simplify multi-line token input. It waits for end-of-input and is not equivalent to interactive line-by-line processing.

## Alias repeated calls only after break-even

### Baseline

```csharp
Console.WriteLine(x);Console.WriteLine(y);Console.WriteLine(z);
```

### Golfed variant

```csharp
using static System.Console;WriteLine(x);WriteLine(y);WriteLine(z);
```

`using static System.Console;` or a delegate such as `Action<string>w=Console.WriteLine;` pays an up-front declaration cost. Compare it across all calls in the measured program rather than showing only the shorter call site.

See [Break-even aliasing for repeated long calls](../advanced-and-obscure/break-even-aliasing.md) for complete-program thresholds and overload-resolution hazards.

## `Write` returns `void`

Unlike value-returning input or parsing methods, `Console.Write` and `WriteLine` cannot participate in a value-producing assignment expression. They can appear in a `for` iterator because statement expressions may return `void`.

## Boundaries and related techniques

- `Read()` consumes one UTF-16 code unit and returns `-1` at end of input.
- `ReadLine()` removes the line terminator and may return `null`.
- Reading to end waits for EOF and changes interactive behavior.
- Static imports and delegates must recover their declaration cost.

See [break-even aliasing](../advanced-and-obscure/break-even-aliasing.md),
[formatting](../formatting/README.md), and the
[streamed reverse-digits case study](../../combinations/reverse-digits-while-writing.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Read one guaranteed ASCII digit | statement | 36 | 24 | 12 |
| Parse one complete line | statement | 44 | 36 | 8 |
| Static import across three calls | program fragment | 63 | 67 | -4 |

The read-to-end example is omitted from this table because the displayed forms
produce different result shapes and are not measured at the same scope.

## Entry metadata

- **Entry title:** Console input and output
- **Status:** `syntax-reviewed`
- **Categories:** `input-and-output`
- **Mechanisms:** `library`, `environment`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.console>
  - <https://learn.microsoft.com/dotnet/api/system.io.textreader.readtoend>
  - <https://learn.microsoft.com/dotnet/api/system.string.split>
