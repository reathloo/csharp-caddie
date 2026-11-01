# String slicing, construction, and transformation

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** General · **Risk:** Assumption Sensitive · **Obscurity:** Familiar

Advanced continuations: [inverse string lookups](../advanced-and-obscure/inverse-string-lookups.md) and [unsafe pointer walking with terminator sentinels](../advanced-and-obscure/unsafe-pointer-sentinels.md).


<details>
<summary>On this page</summary>

- [Ranges and indexes from the end](#ranges-and-indexes-from-the-end)
- [Stream reverse output instead of constructing a string](#stream-reverse-output-instead-of-constructing-a-string)
- [Repeat one character](#repeat-one-character)
- [Convert to a string through concatenation](#convert-to-a-string-through-concatenation)
- [Concatenate without a separator](#concatenate-without-a-separator)
- [Transform only as much as required](#transform-only-as-much-as-required)
- [Literal forms](#literal-forms)
- [Boundaries and related techniques](#boundaries-and-related-techniques)
- [Measurement summary](#measurement-summary)
- [Entry metadata](#entry-metadata)

</details>
## Ranges and indexes from the end

Modern C# can replace common substring and last-element forms:

### Baseline

```csharp
s.Substring(1)
```

### Golfed variant

```csharp
s[1..]
```

and:

### Baseline

```csharp
s[s.Length-1]
```

### Golfed variant

```csharp
s[^1]
```

The last-element form requires a non-empty string. A range over `string` produces another string; it is not merely a zero-allocation view.

## Stream reverse output instead of constructing a string

When only output is required, compare direct reverse output with constructing a reversed string.

### Baseline

```csharp
Console.Write(new string(s.Reverse().ToArray()));Console.WriteLine();
```

### Golfed variant

```csharp
for(int i=s.Length;i-->0;)Console.Write(s[i]);Console.WriteLine();
```

can avoid the source and runtime cost of building a reversed string through LINQ. It is not equivalent when the reversed string is needed as a value.

## Repeat one character

### Baseline

```csharp
var s="";for(int i=0;i<n;i++)s+='0';
```

### Golfed variant

```csharp
var s=new string('0',n);
```

For non-negative `n`, both forms assign the same string. The constructor replaces repeated concatenation; it does not directly replace a program that must interleave each character with other output.

## Convert to a string through concatenation

### Baseline

```csharp
x.ToString()
```

### Golfed variant

```csharp
x+""
```

can be shorter than `x.ToString()`. The two forms differ for `null`, custom operator overloads, formatting, and culture-specific overloads.

## Concatenate without a separator

For a sequence of strings:

### Baseline

```csharp
string.Join("",a)
```

### Golfed variant

```csharp
string.Concat(a)
```

can be shorter than `string.Join("",a)`. The applicable overload depends on the static type of `a`; a sequence of non-string values can select different conversion behavior.

## Transform only as much as required

`Split`, `Replace`, `IndexOf`, `Contains`, `Trim`, and range slicing can replace manual loops. Their comparison must preserve details such as empty entries, comparison rules, Unicode behavior, and allocation. A regex is a candidate only when its pattern plus namespace/access cost beats the direct operations.

When matching also supplies traversal boundaries, captures, and rebuilding,
continue with [regex transducers as whole algorithms](../advanced-and-obscure/regex-transducers.md).

## Literal forms

Compare regular, verbatim, and raw string literals based on the actual content. Raw strings reduce escaping only when the saved backslashes or quotes outweigh their longer delimiters.

## Boundaries and related techniques

- Index and range forms still throw when their required bounds are invalid.
- Concatenation can select custom operators and treats `null` differently.
- Direct reverse output cannot replace a reversed value needed later.
- String APIs may use ordinal, culture-sensitive, or configurable comparison.

See [characters and Unicode](../characters-and-unicode/README.md),
[inverse string lookups](../advanced-and-obscure/inverse-string-lookups.md), and
[string-based packed data](../data-packing-and-lookups/README.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Slice from index one | expression | 14 | 6 | 8 |
| Last character | expression | 13 | 5 | 8 |
| Stream reversed output | statements | 69 | 66 | 3 |
| Repeat one character | statement | 36 | 24 | 12 |
| Convert to string | expression | 12 | 4 | 8 |
| Concatenate without separator | expression | 17 | 16 | 1 |

## Entry metadata

- **Entry title:** String slicing, construction, and transformation
- **Status:** `syntax-reviewed`
- **Categories:** `strings-and-text`
- **Mechanisms:** `syntax`, `library`
- **Minimum C#:** 8.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `expression`, `statement`, `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://learn.microsoft.com/dotnet/csharp/fundamentals/strings/>
  - <https://learn.microsoft.com/dotnet/csharp/tutorials/ranges-indexes>
  - <https://learn.microsoft.com/dotnet/api/system.string.concat>
