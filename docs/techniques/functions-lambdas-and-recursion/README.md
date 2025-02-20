---
title: Functions, lambdas, method groups, and recursion
status: syntax-reviewed
categories: [functions-lambdas-and-recursion]
mechanisms: [syntax, type-system, algorithm]
language-min: "7.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [function, program]
level: intermediate
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Functions, lambdas, method groups, and recursion

## Expression-bodied functions

A function containing only a returned expression can replace a block and `return`:

```csharp
int F(int x){return x*x;}
```

```csharp
int F(int x)=>x*x;
```

The expression-bodied form cannot directly contain multiple statements, although assignments and conditional expressions may combine work.

## Local functions versus delegates

```csharp
int F(int x)=>x*x;
```

and:

```csharp
Func<int,int>f=x=>x*x;
```

have different declaration, invocation, capture, and type costs. Lambdas are particularly useful when an API already requires a delegate; a local function often wins when called directly.

## Method groups

When a lambda only forwards compatible arguments, a method group can remove the parameter and arrow:

```csharp
a.Select(int.Parse)
```

Overload resolution must still identify one compatible method.

## Recursion

Recursion can replace loop syntax when the problem already has a compact recurrence:

```csharp
int F(int n)=>n<2?1:n*F(n-1);
```

Declaration and call costs usually make recursion poor for simple counting. Deep input can also overflow the call stack; C# does not guarantee general tail-call optimization.

## Shared temporary variables

An outer variable can capture an intermediate expression:

```csharp
int n;
int S(int c)=>(n=c-48)*n;
```

This changes scope and introduces shared mutable state. It may break recursion, reentrancy, concurrency, or multiple evaluations even when it saves source locally.

