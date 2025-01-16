# Metadata and classification

Every technique page begins with YAML front matter. Metadata supports navigation and later automation; it does not replace the prose explanation.

## Required fields

| Field | Meaning |
|---|---|
| `title` | Reader-facing technique or group name |
| `status` | Evidence level defined by the status model |
| `categories` | Navigation categories |
| `mechanisms` | Underlying shortening mechanisms |
| `language-min` | Earliest required C# version, when known |
| `runtime-min` | Earliest required .NET runtime, when known |
| `measurement-scopes` | Supported comparison scopes |
| `level` | Learning difficulty |
| `applicability` | Breadth of useful contexts |
| `risk` | Sensitivity to assumptions or environment |
| `obscurity` | Editorial familiarity estimate |
| `impact` | Typical kind of source-length effect |
| `sources` | Provenance and supporting references |

## Classification values

Use these values consistently:

- `level`: `foundational`, `intermediate`, `advanced`, `expert`
- `applicability`: `general`, `common-constraint`, `narrow-special-case`
- `risk`: `safe`, `assumption-sensitive`, `implementation-dependent`, `exploit-like`
- `obscurity`: `familiar`, `uncommon`, `obscure`, `esoteric`
- `impact`: `local`, `structural`, `data-dependent`

The values are editorial aids. They are not empirical measurements of difficulty or rarity.

