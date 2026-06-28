# Functions, lambdas, method groups, and recursion

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon


<details>
<summary>On this page</summary>

- [Expression-bodied functions](#expression-bodied-functions)
- [Local functions versus delegates](#local-functions-versus-delegates)
- [Method groups](#method-groups)
- [Recursion](#recursion)
- [Shared temporary variables](#shared-temporary-variables)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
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

## Boundaries and related techniques

- Expression bodies require a single compatible expression.
- A method group must resolve to the same delegate signature and overload.
- Recursion changes stack behavior and can duplicate expensive work.
- Shared temporaries change reentrancy, recursion, and evaluation ordering.

Related entries cover [compiler inference](../compiler-and-language-rules/README.md),
[break-even delegate aliases](../advanced-and-obscure/break-even-aliasing.md),
and [LINQ method groups](../collections-and-linq/README.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Expression-bodied function | function | 25 | 18 | 7 |
| Local function to delegate | function | 18 | 22 | -4 |
| Forwarding lambda to method group | expression | 25 | 19 | 6 |
| Iterative to recursive factorial | function | 48 | 29 | 19 |

## Entry metadata

- **Entry title:** Functions, lambdas, method groups, and recursion
- **Status:** `syntax-reviewed`
- **Categories:** `functions-lambdas-and-recursion`
- **Mechanisms:** `syntax`, `type-system`, `algorithm`
- **Minimum C#:** 7.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/programming-guide/classes-and-structs/local-functions>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions>
  - <https://learn.microsoft.com/dotnet/csharp/programming-guide/delegates/>
