---
title: String slicing, construction, and transformation
status: syntax-reviewed
categories: [strings-and-text]
mechanisms: [syntax, library]
language-min: "8.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement, function]
level: intermediate
applicability: general
risk: assumption-sensitive
obscurity: familiar
impact: structural
sources: []
---

# String slicing, construction, and transformation

## Ranges and indexes from the end

Modern C# can replace common substring and last-element forms:

```csharp
s.Substring(1)
```

```csharp
s[1..]
```

and:

```csharp
s[s.Length-1]
```

```csharp
s[^1]
```

The last-element form requires a non-empty string. A range over `string` produces another string; it is not merely a zero-allocation view.

## Stream reverse output instead of constructing a string

When only output is required:

```csharp
for(int i=s.Length;i-->0;)Console.Write(s[i]);
```

can avoid the source and runtime cost of building a reversed string through LINQ. It is not equivalent when the reversed string is needed as a value.

## Repeat one character

```csharp
new string('0',n)
```

can replace a loop that appends or prints the same character `n` times. The best form depends on whether the result must be stored, written once, or interleaved with other output.

## Convert to a string through concatenation

```csharp
x+""
```

can be shorter than `x.ToString()`. The two forms differ for `null`, custom operator overloads, formatting, and culture-specific overloads.

## Concatenate without a separator

For a sequence of strings:

```csharp
string.Concat(a)
```

can be shorter than `string.Join("",a)`. The applicable overload depends on the static type of `a`; a sequence of non-string values can select different conversion behavior.

## Transform only as much as required

`Split`, `Replace`, `IndexOf`, `Contains`, `Trim`, and range slicing can replace manual loops. Their comparison must preserve details such as empty entries, comparison rules, Unicode behavior, and allocation. A regex is a candidate only when its pattern plus namespace/access cost beats the direct operations.

## Literal forms

Compare regular, verbatim, and raw string literals based on the actual content. Raw strings reduce escaping only when the saved backslashes or quotes outweigh their longer delimiters.

