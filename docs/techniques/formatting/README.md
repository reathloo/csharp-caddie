---
title: Output formatting as a shortening tool
status: syntax-reviewed
categories: [formatting, input-and-output]
mechanisms: [library]
language-min: "6.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement, function, program]
level: intermediate
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Output formatting as a shortening tool

.NET formatting can replace manual padding, base conversion, and sign-dependent branches.

## Standard numeric formats

Interpolation can request decimal padding or hexadecimal output:

```csharp
$"{x:D5}"
$"{x:X}"
```

Modern .NET also supports binary integer formatting with `B`/`b`. Version requirements and exact letter casing belong in the entry using the feature.

## Custom positive, negative, and zero sections

A custom numeric format can contain separate sections:

```csharp
$"{x:'positive';'negative';'zero'}"
```

This is formatting, not general control flow. Literal text, escaping rules, culture, and the representation of the negative value must be checked for the desired output.

## Join existing sequences

```csharp
string.Join(" ",a)
```

can replace a loop that writes separators. For exactly two values, concatenation or interpolation may be shorter. For an empty sequence, leading/trailing separator behavior can differ from a hand-written loop.

## Culture is observable

Decimal separators, signs, group separators, and some parsing/formatting results depend on the current culture. A golf solution may rely on a platform-guaranteed culture, but the constraint must be stated.

