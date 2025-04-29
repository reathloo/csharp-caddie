# Pattern matching and switch expressions

> **Level:** Advanced · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

Patterns can combine testing, destructuring, and binding, but their keywords are not automatically shorter than ordinary operators.

## Multiple constants

### Baseline

```csharp
x==1||x==2||x==3
```

### Golfed variant

```csharp
x is 1 or 2 or 3
```

Whether the pattern wins depends on the number and textual size of alternatives. The space between `x` and `is` is required.

## Relational patterns

### Baseline

```csharp
x>0&&x<10
```

### Golfed variant

```csharp
x is >0 and <10
```

This expresses an integer range without repeating `x`. Compare the actual bounds and whitespace requirements.

## Property and list patterns

For a non-empty string:

### Baseline

```csharp
s.Length>0
```

### Golfed variant

```csharp
s is [_,..]
```

Property patterns can also test without a separate member-access expression, as in `s is {Length:>0}`. List patterns require the target type to provide the required length/count and indexer pattern support.

## Bind a value inside an expression

### Baseline

```csharp
int F(char c){var n=c-48;return n*n;}
```

### Golfed variant

```csharp
int F(char c)=>c-48 is{}n?n*n:0;
```

The empty property pattern always matches the non-nullable integer result and binds it to `n`; the fallback is unreachable. This is a syntax experiment, not an automatic saving. It hides an always-matching condition and must be measured in the exact surrounding function context.

## Switch expressions

### Baseline

```csharp
switch(x){case 1:return a;case 2:return b;default:return c;}
```

### Golfed variant

```csharp
x switch{1=>a,2=>b,_=>c}
```

This can replace value-producing `switch` statements or nested conditionals. Exhaustiveness, pattern order, and exception behavior are part of equivalence.

## Entry metadata

- **Entry title:** Pattern matching and switch expressions
- **Status:** `syntax-reviewed`
- **Categories:** `pattern-matching`
- **Mechanisms:** `syntax`, `type-system`, `control-flow`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `function`
- **Typical impact:** Structural
- **Sources:** None recorded.
