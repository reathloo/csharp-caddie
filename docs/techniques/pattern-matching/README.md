---
title: Pattern matching and switch expressions
status: syntax-reviewed
categories: [pattern-matching]
mechanisms: [syntax, type-system, control-flow]
language-min: "8.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [expression, function]
level: advanced
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Pattern matching and switch expressions

Patterns can combine testing, destructuring, and binding, but their keywords are not automatically shorter than ordinary operators.

## Multiple constants

```csharp
x==1||x==2||x==3
```

may become:

```csharp
x is 1 or 2 or 3
```

Whether the pattern wins depends on the number and textual size of alternatives. The space between `x` and `is` is required.

## Relational patterns

```csharp
x is >0 and <10
```

expresses an integer range without repeating `x`. Compare it with `x>0&&x<10` for the actual bounds and whitespace requirements.

## Property and list patterns

```csharp
s is {Length:>0}
```

can test a property without a separate access. List patterns such as `s is [_,..]` can describe sequence shape when the target type provides the required length/count and indexer pattern support.

## Bind a value inside an expression

```csharp
c-48 is{}n?n*n:0
```

binds the non-nullable result to `n`; the fallback is unreachable for that value type. This is a syntax experiment, not an automatic saving. It also hides an always-matching condition and should be measured against an outer temporary or duplicated expression.

## Switch expressions

```csharp
x switch{1=>a,2=>b,_=>c}
```

can replace value-producing `switch` statements or nested conditionals. Exhaustiveness, pattern order, and exception behavior are part of equivalence.

