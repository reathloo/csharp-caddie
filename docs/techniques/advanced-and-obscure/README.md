# Advanced and obscure techniques

This section is intentionally selective. An entry belongs here when its shortening mechanism is unlikely to be obvious to a typical C# developer and the complete example demonstrates more than cosmetic token removal.

- [Compound assignment as an implicit cast and single evaluation](compound-assignment-conversions.md)
- [Modern C# syntax with structural savings](modern-language-shortcuts.md)
- [Generic-math APIs directly on primitive types](primitive-generic-math.md)
- [Modern LINQ operators that erase whole lambdas or groupings](modern-linq-operators.md)
- [Packed bitsets and multi-bit lookup literals](packed-bitset-lookups.md)
- [Strings as inverse maps and finite-state encoders](inverse-string-lookups.md)
- [Break-even aliasing for repeated long calls](break-even-aliasing.md)
- [Search-synthesized hashes for finite-domain lookups](search-synthesized-hash-lookups.md)
- [Exceptions as loop sentinels and implicit bounds tests](exception-terminated-iteration.md)
- [Weaving state changes through value expressions](side-effect-expression-weaving.md)
- [Floating sentinels, masked shifts, and overflow state machines](numeric-domain-abuse.md)
- [ASCII low-bit projections as parsers and case folders](ascii-low-bit-projections.md)
- [Unsafe pointer walking with terminator sentinels](unsafe-pointer-sentinels.md)

## Admission criteria

A new advanced entry should satisfy at least one condition:

- exploit a little-known compiler or overload-resolution rule;
- replace a structural construct rather than only whitespace;
- encode several values or branches in one literal;
- expose a modern BCL API with a materially shorter call shape;
- depend on a narrow but precisely useful equivalence domain;
- combine with other techniques in a non-obvious way.

Familiar shortcuts remain available in the foundational categories, but they are not the main research target.
