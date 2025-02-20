---
title: Tokenization, precedence, and compiler inference
status: syntax-reviewed
categories: [compiler-and-language-rules]
mechanisms: [compiler, syntax, type-system]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, statement, function, program]
level: advanced
applicability: general
risk: assumption-sensitive
obscurity: uncommon
impact: local
sources: []
---

# Tokenization, precedence, and compiler inference

## Remove whitespace only at valid token boundaries

C# often permits:

```csharp
int[]f(int[]a)=>a;
```

but `int a` cannot become `inta`, because that creates one identifier. Comments, numeric suffixes, contextual keywords, generic delimiters, and interpolated strings introduce additional boundaries to inspect.

## Use precedence instead of redundant parentheses

```csharp
a+(b*c)
```

can become:

```csharp
a+b*c
```

because multiplication binds more tightly than addition. Operators on the same precedence level may associate left-to-right or right-to-left; removing parentheses around subtraction, division, shifts, conditionals, null operators, or assignments can change the result.

## Target typing

Expected types can shorten `new`, collection expressions, lambdas, `default`, and conditional expressions. A transformation may stop compiling when moved out of the context that supplied the target type.

## Generic inference and overload resolution

Generic type arguments and lambdas can disappear when parameter types identify them. A shorter argument can also select a different overload, change numeric promotion, or introduce ambiguity. Treat the chosen signature as part of the technique.

## Unicode identifiers are not free bytes

C# accepts many Unicode identifier characters and Unicode escapes, but a non-ASCII one-character name can occupy multiple UTF-8 bytes. Alternative glyphs such as `≤` are not substitutes for C# operators such as `<=`.

## Verbatim identifiers and enum casts

`@` allows a keyword to be used as an identifier, but the extra character rarely helps a fresh golf solution. It matters when a supplied API already exposes an awkward name.

An enum member can sometimes be constructed from its known underlying value:

```csharp
(DayOfWeek)0
```

This is valid only when the numeric mapping is part of the declared contract. The cast may still be longer than the member access in the complete context.

