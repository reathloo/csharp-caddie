# Output formatting as a shortening tool

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

.NET formatting can replace manual padding, base conversion, and sign-dependent branches.


<details>
<summary>On this page</summary>

- [Standard numeric formats](#standard-numeric-formats)
- [Custom positive, negative, and zero sections](#custom-positive-negative-and-zero-sections)
- [Join existing sequences](#join-existing-sequences)
- [Culture is observable](#culture-is-observable)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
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

## Boundaries and related techniques

- Format strings operate on formatting semantics, not arbitrary conditions.
- Quotes, backslashes, braces, and separators contribute to the source score.
- Custom sections can alter the displayed number as well as surrounding text.
- `Join` behavior for empty input and null elements must match the baseline.

See [input and output](../input-and-output/README.md), [strings](../strings-and-text/README.md),
and [streamed-output combinations](../../combinations/reverse-digits-while-writing.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Pad a non-negative integer to five digits | expression | 39 | 9 | 30 |
| Positive, negative, and zero text | expression | 36 | 35 | 1 |
| Join a string array with spaces | function | 90 | 40 | 50 |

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
- **Sources:**
  - <https://learn.microsoft.com/dotnet/standard/base-types/standard-numeric-format-strings>
  - <https://learn.microsoft.com/dotnet/standard/base-types/custom-numeric-format-strings>
  - <https://learn.microsoft.com/dotnet/api/system.string.join>
