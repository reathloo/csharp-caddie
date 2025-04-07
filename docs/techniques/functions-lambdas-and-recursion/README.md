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

### Baseline

```csharp
int F(int x){return x*x;}
```

### Golfed variant

```csharp
int F(int x)=>x*x;
```

The expression-bodied form cannot directly contain multiple statements, although assignments and conditional expressions may combine work.

## Local functions versus delegates

### Baseline

```csharp
int F(int x)=>x*x;
```

### Golfed variant

```csharp
Func<int,int>f=x=>x*x;
```

have different declaration, invocation, capture, and type costs. Lambdas are particularly useful when an API already requires a delegate; a local function often wins when called directly.

## Method groups

### Baseline

```csharp
a.Select(x=>int.Parse(x))
```

### Golfed variant

```csharp
a.Select(int.Parse)
```

Overload resolution must still identify one compatible method.

## Recursion

Recursion can replace loop syntax when the problem already has a compact recurrence:

### Baseline

```csharp
int F(int n){var r=1;while(n>1)r*=n--;return r;}
```

### Golfed variant

```csharp
int F(int n)=>n<2?1:n*F(n-1);
```

Declaration and call costs usually make recursion poor for simple counting. Deep input can also overflow the call stack; C# does not guarantee general tail-call optimization.

## Shared temporary variables

An outer variable can capture an intermediate expression. The following candidate is usually longer in isolation, but may become shorter when the same temporary is reused elsewhere in the complete function.

### Baseline

```csharp
int S(int c)=>(c-48)*(c-48);
```

### Candidate variant (requires reuse elsewhere)

```csharp
int n;int S(int c)=>(n=c-48)*n;
```

This changes scope and introduces shared mutable state. It may break recursion, reentrancy, concurrency, or multiple evaluations even when it saves source locally.

