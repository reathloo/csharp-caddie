# Modern C# syntax with structural savings

> **Level:** Expert · **Applicability:** Common Constraint · **Risk:** Implementation Dependent · **Obscurity:** Obscure

Several recent C# features remove entire declarations or branches rather than abbreviating one operator.

## C# 14 null-conditional assignment

### Baseline

```csharp
if(c!=null)c.X=1;
```

### Golfed variant

```csharp
c?.X=1;
```


The right side is evaluated only when `c` is non-null, and the receiver is evaluated once. Compound assignments such as `c?.X+=n` are also permitted. Increment and decrement remain invalid: `c?.X++` does not compile.

The feature is primarily useful when the receiver is a nullable reference. Nullable value-type receivers do not generally provide an assignable underlying variable.

## C# 10 natural lambda types

When lambda parameter types are explicit, the compiler can infer a natural delegate type.

### Baseline

```csharp
Func<int,int>f=x=>x*x;
```

### Golfed variant

```csharp
var f=(int x)=>x*x;
```


`var f=x=>x*x;` remains invalid because the untyped parameter does not provide enough information for a natural type.

Method groups can also have a natural type when their candidates reduce to one common signature. Overloads can prevent inference.

## C# 12 primary constructors

A class parameter can be captured directly by instance members:

### Baseline

```csharp
class C{int x;public C(int x){this.x=x;}int F()=>x*x;}
```

### Golfed variant

```csharp
class C(int x){int F()=>x*x;}
```

The shown forms contain 54 and 29 ASCII bytes. The shorter form removes the explicit field, constructor, assignment, and `this.` qualification. Constructor accessibility and reflection-visible shape must remain outside the equivalence domain or be matched deliberately.

## C# 14 `field`-backed properties

When a custom setter or getter is required, the compiler-synthesized backing field can remove a declaration:

### Baseline

```csharp
int x;int X{get=>x;set=>x=value<0?0:value;}
```

### Golfed variant

```csharp
int X{get;set=>field=value<0?0:value;}
```

The shown member fragments contain 43 and 38 ASCII bytes. `field` is five characters, so it wins only when the removed declaration/accessor structure outweighs repeated uses of a one-character manual field.

## C# 12 aliases for any type

Aliases can now name tuples, arrays, pointer types, and other type forms:

### Baseline

```csharp
using P=ValueTuple<int,int>;
```

### Golfed variant

```csharp
using P=(int x,int y);
```

The directive has a high fixed cost and becomes a golf technique only when a long type appears enough times to pass the break-even point. It is more relevant to repeated tuple or function-pointer signatures than to one declaration.

## C# 14 span conversions as a call-shape tool

C# 14 treats conversions among arrays, strings, `Span<T>`, and `ReadOnlySpan<T>` as first-class language conversions in more contexts. This can remove explicit `AsSpan()` calls or type arguments for APIs and extension methods that expose only span-based overloads.

### Baseline

```csharp
M(s.AsSpan())
```

### Golfed variant

```csharp
M(s)
```

The exact saving is API-dependent, and overload resolution may change when moving from C# 13 to C# 14. Treat a shorter call as environment-dependent until compiled against the declared target.

## Related techniques

- [Compiler and language rules](../foundations/compiler-and-language-rules.md)
- [Declarations and target typing](../foundations/declarations-and-types.md)
- [Runtime and project configuration](../foundations/runtime-and-project-configuration.md)

## Verification

The null-conditional assignment, natural lambda, tuple alias, primary-constructor, and `field` examples were compiled with .NET SDK 10.0.400 and C# 14.

## Measurement summary

### C# 14 null-conditional assignment

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 17 | 17 |
| Golfed variant | statement | 7 | 7 |
| Saving | | 10 | 10 |

### C# 10 natural lambda types

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 22 | 22 |
| Golfed variant | statement | 19 | 19 |
| Saving | | 3 | 3 |

## Entry metadata

- **Entry title:** Modern C# syntax with structural savings
- **Status:** `compiled`
- **Categories:** `advanced`, `compiler-and-language-rules`, `runtime-and-project-configuration`
- **Mechanisms:** `compiler`, `syntax`, `type-system`
- **Minimum C#:** 14.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/proposals/csharp-14.0/null-conditional-assignment>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/lambda-expressions>
  - <https://learn.microsoft.com/dotnet/csharp/whats-new/tutorials/primary-constructors>
  - <https://learn.microsoft.com/dotnet/csharp/whats-new/csharp-14>
