# Runtime-oracle search

[C# Caddie](../README.md) · [Research](README.md) · [Runtime metadata as data](../techniques/obscure/runtime-metadata-as-data.md)

The BCL and runtime contain standardized names, tables, formats, and
relationships. An offline search tool can index those outputs and find a short
expression that recovers required payload data. The scanner is a discovery
tool; only the emitted recovery expression counts toward the submission.

## Candidate model

Price every oracle as:

```text
key or type name
+ acquisition call
+ selector or index
+ transform and filtering
+ output adaptation
```

Search families include:

- enum names and values;
- type, namespace, member, and assembly names;
- invariant calendar and number-format tables;
- Unicode casing and category behavior;
- standardized numeric, date, and composite-format output;
- exception and diagnostic data only in explicitly pinned environments.

Index exact outputs and useful substrings under a declared framework, culture,
globalization mode, and assembly set. Rank recovered payload bytes against the
complete C# source needed to obtain them. Always compare formula, literal, and
packing candidates before choosing an oracle.

## Stability tiers

| Tier | Evidence required | Examples |
|---|---|---|
| specified API data and ordering | API contract plus target framework | enum names/values |
| invariant but data-version bound | runtime and Unicode/globalization version | invariant casing or categories |
| deterministic assembly metadata | exact runtime and assembly identity | reflection enumeration order |
| culture, OS, or ICU dependent | complete judge environment | localized calendar data |
| diagnostic, random, process, or machine data | explicit challenge permission and pinned instance | messages, paths, hash seeds |

`CultureInfo.InvariantCulture` is preferable to current culture when its source
cost wins, but invariant data can still depend on the target framework and
Unicode data. `Type.GetMembers` is deterministic from .NET 7 according to
metadata order; deterministic does not mean unchanged across different
assemblies or framework versions.

## Required verification

- exact runtime, assemblies, culture, and globalization mode;
- raw output bytes, capitalization, aliases, empty entries, and order;
- all qualification, imports, slicing, filtering, and conversion costs;
- ordinal versus culture-sensitive string operations;
- behavior under the actual trimmed/AOT profile when applicable.

## Failure boundaries

- spelling the key costs as much as the payload;
- filtering extra elements erases the saving;
- reflection order changes across target assemblies;
- current culture, OS, ICU, or Unicode version changes output;
- exception text, process hashes, paths, or machine state are not contractual;
- `IndexOf(char)` and `IndexOf(string)` use different default comparison
  behavior;
- the challenge forbids environmental or external data.

## Promotion gate

The searcher remains planned. Individual runtime-oracle techniques require a
complete measured example and a stability tier. The established enum example
remains canonical in
[runtime metadata as data](../techniques/obscure/runtime-metadata-as-data.md).

## Sources

- [Microsoft `Enum.GetNames`](https://learn.microsoft.com/dotnet/api/system.enum.getnames)
- [Microsoft `DateTimeFormatInfo.MonthNames`](https://learn.microsoft.com/dotnet/api/system.globalization.datetimeformatinfo.monthnames)
- [Microsoft `CultureInfo.InvariantCulture`](https://learn.microsoft.com/dotnet/api/system.globalization.cultureinfo.invariantculture)
- [Microsoft `Type.GetMembers`](https://learn.microsoft.com/dotnet/api/system.type.getmembers)
- [Microsoft string comparison guidance](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)

