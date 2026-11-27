# Output formatting as a shortening tool

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

.NET formatting can replace manual padding, base conversion, and sign-dependent branches.

## Standard numeric formats

For a non-negative integer `x` with at most five digits, compare a manual zero prefix with the standard numeric format.

### Baseline

```csharp
new string('0',5-x.ToString().Length)+x
```

### Golfed variant

```csharp
$"{x:D5}"
```

Interpolation can also request hexadecimal or binary output:

```csharp
$"{x:X}"
```

Modern .NET also supports binary integer formatting with `B`/`b`. Version requirements and exact letter casing belong in the entry using the feature.

## Custom positive, negative, and zero sections

### Baseline

```csharp
x>0?"positive":x<0?"negative":"zero"
```

### Golfed variant

```csharp
$"{x:'positive';'negative';'zero'}"
```

This is formatting, not general control flow. Literal text, escaping rules, culture, and the representation of the negative value must be checked for the desired output.

## Join existing sequences

### Baseline

```csharp
string F(string[]a){var r="";for(int i=0;i<a.Length;i++){if(i>0)r+=" ";r+=a[i];}return r;}
```

### Golfed variant

```csharp
string F(string[]a)=>string.Join(" ",a);
```

can replace a loop that writes separators. For exactly two values, concatenation or interpolation may be shorter. For an empty sequence, leading/trailing separator behavior can differ from a hand-written loop.

## Culture is observable

Decimal separators, signs, group separators, and some parsing/formatting results depend on the current culture. A golf solution may rely on a platform-guaranteed culture, but the constraint must be stated.

## Entry metadata

- **Entry title:** Output formatting as a shortening tool
- **Status:** `syntax-reviewed`
- **Categories:** `formatting`, `input-and-output`
- **Mechanisms:** `library`
- **Minimum C#:** 6.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`, `program`
- **Typical impact:** Structural
- **Sources:** None recorded.
