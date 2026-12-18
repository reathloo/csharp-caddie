# Type-context, overload, and inference search

[C# Caddie](../README.md) · [Research](README.md) · [Compiler rules](../techniques/foundations/compiler-and-language-rules.md)

C# source cost is contextual. The same value can require different syntax—or
bind to different behavior—depending on its target type, argument position,
literal form, receiver, and language version. A search tool should therefore
co-synthesize an expression with the context that types it rather than shorten
the expression in isolation.

## Search matrix

Generate candidate spellings across these contexts:

| Axis | Candidate contexts |
|---|---|
| placement | assignment, return, argument, cast, conditional, switch arm |
| literal | unsuffixed, suffixed, character, `default`, `null` |
| callable | lambda, method group, local function, delegate, expression tree |
| collection | array, span, interface, builder-backed collection expression |
| generic call | inferred arguments, explicit arguments, changed receiver type |
| binding | static type, interface type, `dynamic` runtime binding |

Type inference runs before overload resolution. Changing a literal, receiver,
or lambda target can make a candidate applicable, remove it, or select another
member. Conditional expressions and collection expressions also depend on a
target type; a collection expression has no standalone natural type.

## Roslyn-backed experiment

For every complete candidate context:

1. parse with the exact `LanguageVersion`;
2. compile with the target references and global usings;
3. record `SemanticModel.GetTypeInfo` and `GetSymbolInfo`;
4. record conversions and diagnostics;
5. measure the entire context, including casts and downstream adaptation;
6. execute or differentially test the selected behavior.

The result record must retain the selected symbol, static type, conversion, and
profile. “Compiled” is insufficient when a shorter spelling silently selects a
different overload.

## Context-sensitive cost

A locally longer target type may remove several casts, type arguments, or
adapters later. Conversely, `var` can remove the target that made `[]`, `null`,
`default`, a lambda, or a conditional expression legal. Optimize:

```text
context + expression + selected call + required downstream adaptation
```

For repeated use, retain a Pareto set rather than one local winner. Static type,
constant-expression status, precedence, conversion behavior, and source cost
can make two value-equivalent spellings useful in different parents.

## Failure boundaries

- overload ambiguity or a different better function member;
- numeric promotion changes width, signedness, overflow, or return type;
- `params` and optional parameters change applicability or allocation;
- a target-typed expression loses its target under `var` or extraction;
- a collection expression materializes more eagerly than assumed;
- `dynamic` removes extension-method lookup and defers failure to runtime;
- lambda conversion chooses delegate versus expression tree;
- a newer compiler changes span/array or collection-expression conversion
  preference;
- a value-equivalent expression needs more parentheses inside its actual parent.

## Promotion gate

This is a research method, not yet a standalone measured technique. Promote a
result only when a complete Baseline/Golfed pair demonstrates that changing the
type context removes net C# source under a pinned compiler profile.

## Sources

- [C# specification: type inference and overload resolution](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#1263-type-inference)
- [C# conditional operator and target typing](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/conditional-operator)
- [C# collection expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/collection-expressions)
- [C# lambda expressions](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions)
- [C# static and dynamic binding](https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/expressions#123-static-and-dynamic-binding)
- [Roslyn semantic analysis](https://learn.microsoft.com/dotnet/csharp/roslyn-sdk/get-started/semantic-analysis)

