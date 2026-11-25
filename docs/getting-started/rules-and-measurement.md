# Rules and measurement

Every claim of “shorter” needs a declared unit and source boundary.

## Characters are not bytes

ASCII source normally uses one UTF-8 byte per character. Non-ASCII characters can use multiple bytes. A visually short Unicode identifier or lookup character may therefore lose to a longer-looking ASCII representation.

Record both values when Unicode is involved:

| Source | Characters | UTF-8 bytes |
|---|---:|---:|
| `A` | 1 | 1 |
| `Ä` | 1 | 2 |

## Count the same scope

The project recognizes expression, statement, function, and program scopes. A transformation can save bytes locally while making the complete program longer because it introduces a declaration, import, cast, decoder, or project setting.

## File conventions

The reference program profile uses:

- UTF-8 without BOM;
- LF line endings;
- the complete `.cs` source file;
- all necessary whitespace and punctuation;
- declared project configuration.

Platform challenges may use different rules. Document them as separate profiles rather than silently mixing their scores.

## Measure exact source

Do not estimate from formatted prose. Count the exact snippet shown under the same normalization rules for both variants. Later verification tooling will automate this process; Phase 1 measurements remain editorial and must be treated accordingly.

