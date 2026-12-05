# Output formatting as a shortening tool

[C# Caddie](../../../README.md) · [Technique map](../README.md) · [Catalog](../catalog.md)

> **Level:** Intermediate · **Applicability:** Common Constraint · **Risk:** Assumption Sensitive · **Obscurity:** Uncommon

.NET formatting can replace manual padding, base conversion, and sign-dependent branches.


<details>
<summary>On this page</summary>

- [Standard numeric formats](#standard-numeric-formats)
- [Custom positive, negative, and zero sections](#custom-positive-negative-and-zero-sections)
- [Treat formatting as a library sublanguage](#treat-formatting-as-a-library-sublanguage)
- [Split encoded decimal positions with literals](#split-encoded-decimal-positions-with-literals)
- [Search the complete call shape](#search-the-complete-call-shape)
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

The semicolon sections are selected by numeric sign: the first formats positive
values, the second negative values, and the optional third zero. This can fuse a
three-way branch with rendering, but only when the desired branches are exactly
those numeric classes. A condition such as `x<10` cannot be moved into the
format string merely because it also has two outcomes.

Formatting the negative section does not automatically preserve a minus sign.
The section controls the complete rendered form. Rounding also participates in
section selection: with three sections, a nonzero value that rounds to zero is
formatted by the zero section; with two sections, a negative value that rounds
to zero is formatted by the first section. Test values around every rounding
boundary rather than assuming that the original sign alone chooses the result.

## Treat formatting as a library sublanguage

A format string is a small program interpreted by the runtime. It can perform
several source-level jobs together:

- select positive, negative, or zero output;
- convert an integer to decimal, hexadecimal, or binary text;
- choose minimum width and insert leading zeroes;
- scale, round, group, and place a sign;
- interleave computed digits with fixed punctuation;
- align a value inside an interpolated field.

The leverage is structural only when one formatting operation replaces more
than a spelling. For example, `D5` replaces decimal conversion, width
calculation, and zero construction. A long custom format that only replaces one
short conditional is usually a loss.

Treat every format as a distinct semantic program. `0`, `#`, quoted literals,
escape characters, section separators, percent signs, commas, and exponent
markers are not interchangeable decoration. They change rounding, optional
digits, scaling, or output. The required proof therefore includes the complete
numeric domain, not only representative positive values.

## Split encoded decimal positions with literals

If one non-negative integer already stores two one-digit output fields as `10*a+b`, a custom numeric format can insert the separator and supply a mandatory leading zero.

### Baseline

```csharp
string f(int x)=>x/10+" "+x%10;
```

### Golfed variant

```csharp
string f(int x)=>$"{x:0 0}";
```

For `0<=x<100`, the two `0` placeholders require two decimal positions and the space is emitted literally. Thus `5` becomes `"0 5"` and `42` becomes `"4 2"`. This is useful only when the numeric representation already matches the desired fields; the format does not perform arbitrary tuple unpacking.

The domain bound matters. Additional leading digits are not rejected: `105` formats as `"10 5"`. Signs, rounding, non-integral values, and culture-sensitive symbols also require separate analysis.

The [Nim autopsy](../../combinations/nim-telescoping-autopsy.md) uses this format after arranging candidate scores so that `Max()` returns `10*pile+amount`.

## Search the complete call shape

Compare at least these carriers when the same rendering is expressible:

```csharp
x.ToString("D5")
$"{x:D5}"
string.Format("{0:D5}",x)
```

The shortest form depends on its surroundings. Interpolation can absorb nearby
literal output, while `ToString` can win when only the formatted value is
needed. `string.Format` normally pays a large fixed cost but may amortize one
format template across several values. Qualification, aliases, braces, quotes,
and the final output call belong in the comparison.

Use the following cost model:

```text
format carrier + pattern + escaping + conversion/output adaptation
    versus
branches + conversions + padding + literal output
```

Do not compare only pattern length. A one-character format specifier can still
lose if it forces interpolation or a longer overload at the use site.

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

Invariant-looking specifiers do not make every result culture independent.
Decimal and group separators, percent symbols, currency symbols, signs,
month/day names, and case can come from the current culture. A platform
profile that merely names a .NET version does not necessarily pin its culture.
Supplying `InvariantCulture` is normally expensive, so culture-dependent
formatting is useful only when the judge fixes the environment or accepts every
possible resulting representation.

## Boundaries and related techniques

- Format strings operate on formatting semantics, not arbitrary conditions.
- Quotes, backslashes, braces, and separators contribute to the source score.
- Custom sections can alter the displayed number as well as surrounding text.
- Section selection follows numeric sign, not an arbitrary predicate.
- Rounding, scaling, and optional placeholders can change the visible value.
- `Join` behavior for empty input and null elements must match the baseline.

See [input and output](../input-and-output/README.md), [strings](../strings-and-text/README.md),
and [streamed-output combinations](../../combinations/reverse-digits-while-writing.md).

## Measurement summary

| Comparison | Scope | Baseline | Golfed variant | Saving |
|---|---|---:|---:|---:|
| Pad a non-negative integer to five digits | expression | 39 | 9 | 30 |
| Positive, negative, and zero text | expression | 36 | 35 | 1 |
| Join a string array with spaces | function | 90 | 40 | 50 |
| Split two encoded decimal positions | function | 31 | 28 | 3 |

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
