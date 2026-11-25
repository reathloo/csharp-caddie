---
title: Console input and output
status: syntax-reviewed
categories: [input-and-output]
mechanisms: [library, environment]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [statement, function, program]
level: foundational
applicability: common-constraint
risk: assumption-sensitive
obscurity: familiar
impact: structural
sources: []
---

# Console input and output

Input/output often dominates a small C# program, so environment rules matter as much as local syntax.

## One ASCII digit

```csharp
int n=Console.Read()-48;
```

is a compact parser only when the next input character is exactly one ASCII digit. `Console.Read()` returns `-1` at end of input and does not skip whitespace.

## One line as an integer

```csharp
int n=int.Parse(Console.ReadLine());
```

uses the current culture and assumes a non-null, valid line. Nullability annotations do not change the runtime result, but project warnings can affect whether a submission is accepted under “warnings as errors.”

## Read all whitespace-separated tokens

```csharp
Console.In.ReadToEnd().Split().Select(int.Parse)
```

can simplify multi-line token input. It waits for end-of-input and is not equivalent to interactive line-by-line processing.

## Alias repeated calls only after break-even

`using static System.Console;` or a delegate such as `Action<string>w=Console.WriteLine;` pays an up-front declaration cost. Compare it across all calls in the measured program rather than showing only the shorter call site.

## `Write` returns `void`

Unlike value-returning input or parsing methods, `Console.Write` and `WriteLine` cannot participate in a value-producing assignment expression. They can appear in a `for` iterator because statement expressions may return `void`.

