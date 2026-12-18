# Runtime metadata as an implicit data table

> **Level:** Expert · **Applicability:** Runtime-Matching Data · **Risk:** Environment Sensitive · **Obscurity:** Esoteric

The runtime already contains names, tables, and relationships. When required
output exactly matches one of them, a short metadata query can replace a long
literal. The assembly becomes an implicit dictionary that is not charged as
submission source.

## Replace an embedded name table

Suppose the required output is the sixteen `ConsoleColor` names, one per line,
in numeric enum order.

### Baseline

```csharp
Console.Write("Black\nDarkBlue\nDarkGreen\nDarkCyan\nDarkRed\nDarkMagenta\nDarkYellow\nGray\nDarkGray\nBlue\nGreen\nCyan\nRed\nMagenta\nYellow\nWhite");
```

### Golfed variant

```csharp
Console.Write(string.Join('\n',Enum.GetNames<ConsoleColor>()));
```

`Enum.GetNames<TEnum>()` supplies the strings and `Join` supplies their
separator. The generic type name is the compressed key for 119 output bytes.

## What counts as a runtime oracle

Promising sources include:

- enum member names and values;
- `typeof(T).Name`, namespace, or assembly metadata;
- standard numeric and date/time formatting tables;
- invariant Unicode casing or category behavior;
- already required exception, type, or member names;
- platform-supplied arguments, wrappers, and environment constants.

The mechanism is broader than reflection. Any short API call that recovers
uncharged standardized data can function as a dictionary lookup or decoder.

## Stability hierarchy

Prefer the highest stable tier that matches the challenge:

| Tier | Example | Risk |
|---|---|---|
| specified API data | enum values and names | low within fixed target framework |
| runtime-version data | assembly or framework version | must pin runtime |
| culture data | month names, separators, casing | must pin culture |
| machine data | paths, user names, environment variables | normally invalid for portable golf |
| diagnostic text | exception messages | localization and version sensitive |

An environment-dependent value is usable only when the judge profile fixes it
or the challenge explicitly permits environment-specific output.

## Ordering is part of the proof

`Enum.GetNames` sorts names by the unsigned magnitude of their underlying enum
values. If duplicate values exist, the order of their corresponding names is
unspecified. A golfed solution must therefore inspect the actual enum:

- values must produce the required order;
- aliases must not make order ambiguous;
- capitalization must match;
- the target framework must contain the expected members.

Do not infer declaration order merely from how an enum is displayed in source.

## Search procedure

When a challenge embeds recognizable words or labels:

1. search BCL enum names, type names, format outputs, and Unicode properties;
2. compare exact capitalization, ordering, separators, and culture;
3. count the query plus all adaptation code;
4. pin the framework and culture assumptions;
5. compare raw output bytes against the literal baseline.

This is especially valuable for calendars, colors, file modes, HTTP concepts,
numeric labels, and other standardized vocabularies.

Model every candidate as a complete oracle expression:

```text
key + acquisition + selector + transform + adapter
```

The shortest acquisition call can lose after filtering aliases, empty calendar
entries, culture differences, or ordering. A future offline scanner should
index outputs under a pinned runtime and rank complete recovery expressions,
not raw recovered-string length. The detailed experiment contract is in
[runtime-oracle search](../../research/runtime-oracle-search.md).

## Constraints and false wins

- `nameof(X)` is not free data when spelling `X` is already as long as the
  desired literal.
- Reflection qualification can exceed a short literal.
- Culture-sensitive tables are not portable without an explicit profile.
- Exception messages and implementation type names can change between versions.
- The API may return data in a different order or include extra aliases.
- Reflection enumeration can be deterministic for one assembly yet change when
  the target framework or assembly metadata changes.
- Invariant culture removes user customization, not every runtime- or
  Unicode-version dependency.
- Character and string lookup overloads can use different default comparison
  behavior.
- A challenge can forbid reading environmental or external data; framework
  metadata still has to be legal under its rules.

## Combination opportunities

- Use `IndexOf` on recovered names as an inverse mapping.
- Let formatting select or transform runtime-provided values.
- Choose an equivalent valid output whose vocabulary already exists in the BCL.
- Cache the recovered table only when it is consumed often enough to amortize
  the declaration.

## Related techniques

- [Base conversion as a decompressor](../advanced/base-conversion-decompression.md)
- [Inverse string lookups](../advanced/inverse-string-lookups.md)
- [Formatting](../foundations/formatting.md)
- [Runtime and project configuration](../foundations/runtime-and-project-configuration.md)
- [Equivalent-output search](../../problem-solving/patterns/equivalent-output-search.md)
- [Runtime-oracle search](../../research/runtime-oracle-search.md)

## Verification

Both complete programs were compiled and executed with .NET SDK 10.0.400 and
C# 14. Their 119-byte outputs were compared byte for byte. Source was measured
as UTF-8 without BOM and without a trailing newline.

## Measurement summary

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Embedded names | program | 152 | 152 |
| Runtime enum table | program | 63 | 63 |
| Saving | | 89 | 89 |

## Entry metadata

- **Entry title:** Runtime metadata as an implicit data table
- **Status:** `compiled`
- **Categories:** `obscure`, `runtime-and-project-configuration`, `data-packing-and-lookups`
- **Mechanisms:** `runtime-oracle`, `metadata`, `library-substitution`
- **Minimum runtime:** .NET 5 for generic `Enum.GetNames<TEnum>()`
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `program`
- **Typical impact:** Very large when output matches existing metadata
- **Sources:**
  - <https://learn.microsoft.com/dotnet/api/system.enum.getnames>
  - <https://learn.microsoft.com/dotnet/api/system.type.name>
  - <https://learn.microsoft.com/dotnet/api/system.type.getmembers>
  - <https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo.invariantculture>
