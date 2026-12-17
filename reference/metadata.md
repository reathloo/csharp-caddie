# Metadata and classification

Every technique page uses two metadata layers:

1. A compact blockquote directly below the H1 heading shows `level`, `applicability`, `risk`, and `obscurity` on one line.
2. A complete `Entry metadata` section closes the page and records the remaining classification, environment, measurement, and source details.

This keeps the technique visible near the top while preserving consistent labels for navigation and later automation. Metadata does not replace the prose explanation.

## Compact header

Use exactly this order and keep the fields on one Markdown line:

```markdown
> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric
```

The line may wrap on a narrow display, but it should not be formatted as a table or a vertical list.

## Final metadata fields

| Field | Meaning |
|---|---|
| `Entry title` | Reader-facing technique or group name |
| `status` | Evidence level defined by the status model |
| `categories` | Navigation categories |
| `mechanisms` | Underlying shortening mechanisms |
| `Minimum C#` | Earliest required C# version, when known |
| `Minimum runtime` | Earliest required .NET runtime, when known |
| `Reference environment` | C# and .NET versions used for the documented reference profile |
| `Measurement scopes` | Supported comparison scopes |
| `Typical impact` | Typical kind of source-length effect |
| `Sources` | Provenance and supporting references |

The final section uses labelled list items rather than another table. Put `Sources` last and use nested bullets for links. If no source has been recorded, write `None recorded.` explicitly.

## Classification values

Use these values consistently:

- `level`: `foundational`, `intermediate`, `advanced`, `expert`
- `applicability`: `general`, `common-constraint`, `narrow-special-case`
- `risk`: `safe`, `assumption-sensitive`, `implementation-dependent`, `exploit-like`
- `obscurity`: `familiar`, `uncommon`, `obscure`, `esoteric`
- `impact`: `local`, `structural`, `data-dependent`

The values are editorial aids. They are not empirical measurements of difficulty or rarity.

## Folder placement

The three technique folders are browsing routes rather than replacements for
metadata:

- `foundations/` contains broad language and library mechanics;
- `advanced/` contains structural, representation-heavy, or proof-sensitive techniques;
- `obscure/` contains rare or especially environment-sensitive leverage.

An Expert-level entry can live in `advanced/`, while a short, simple compiler
quirk can live in `obscure/`. Choose one primary file location and use
categories and the central catalog for every secondary topic.

