---
title: Loop forms and control-flow placement
status: syntax-reviewed
categories: [control-flow-and-loops]
mechanisms: [syntax, control-flow]
language-min: "1.0"
runtime-min: null
reference-language: "14"
reference-runtime: ".NET 10"
measurement-scopes: [statement, function, program]
level: intermediate
applicability: common-constraint
risk: assumption-sensitive
obscurity: uncommon
impact: structural
sources: []
---

# Loop forms and control-flow placement

Advanced continuations: [exception-terminated iteration](../advanced-and-obscure/exception-terminated-iteration.md) and [side-effect expression weaving](../advanced-and-obscure/side-effect-expression-weaving.md).

The shortest loop depends on initialization, termination, update order, body size, and whether a counter must survive the loop.

## Infinite loops

### Baseline

```csharp
while(true);
```

### Golfed variant

```csharp
for(;;);
```


## Postfix decrement in the condition

### Baseline

```csharp
while(i>0){i--;F(i);}
```

### Golfed variant

```csharp
while(i-->0)F(i);
```

The comparison uses the old value, then decrements `i`, and the body observes the decremented value. This matches a countdown over `i-1` through `0`, not every loop that merely contains `i--`.

## Use the `for` iterator

C# has no general comma operator, but a `for` initializer and iterator accept comma-separated statement-expression lists.

```csharp
for(int i=0,j=n;i<n;i++,j--)F(i,j);
```

### Baseline

```csharp
while(a>0){Write(a%10);a/=10;}
```

### Golfed variant

```csharp
for(;a>0;Write(a%10),a/=10);
```

The iterator runs after each completed body. Moving calls changes ordering when the original body contains `continue`, throws, or mutates shared state.

## Remove braces only around one statement

### Baseline

```csharp
if(a){F();}
```

### Golfed variant

```csharp
if(a)F();
```

The braces can disappear only when exactly one statement belongs to the controlled body. Indentation does not create a block in C#.

## `do` when one iteration is guaranteed

A `do` loop can express a body that must run before the first condition check.

### Baseline

```csharp
F();while(c)F();
```

### Golfed variant

```csharp
do F();while(c);
```

These forms run `F()` at least once. The candidate is useful only when its body and repeated-call semantics match; `do` is not a drop-in replacement for a `while` loop that may execute zero times.

## Flatten nested loops

For positive stable dimensions, a two-dimensional iteration can map a single index back to coordinates:

### Baseline

```csharp
for(int y=0;y<h;y++)for(int x=0;x<w;x++)F(x,y);
```

### Golfed variant

```csharp
for(int i=0;i<w*h;i++)F(i%w,i/w);
```

Constraints include multiplication overflow, division by zero, stable dimensions, iteration order, and the cost of coordinate reconstruction.

## Rare control-flow candidates

`goto`, recursive local functions, throw expressions, and exception handling can technically replace ordinary flow. They belong in a final solution only when their complete declarations and changed exception behavior produce a concrete saving. Exception flow is not equivalent to normal branching merely because it reaches the same output on successful examples.

## Measurement summary

### Infinite loops

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 12 | 12 |
| Golfed variant | statement | 8 | 8 |
| Saving | | 4 | 4 |
