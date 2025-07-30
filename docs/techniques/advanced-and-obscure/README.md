# Advanced and obscure techniques

These entries target mechanisms that are easy to miss even with professional C# experience. Each one saves structure, packs state, or exploits a precisely bounded language/runtime behavior.

> [!WARNING]
> Advanced does not mean universally shorter. Check the input domain, required language version, runtime assumptions, and break-even point before reusing a technique.

## Choose the mechanism

### Encode data or decisions

| When the problem contains... | Investigate... |
|---|---|
| a small Boolean membership set | [Packed bitsets](packed-bitset-lookups.md) |
| a small multi-value lookup | [Inverse string lookups](inverse-string-lookups.md) |
| ASCII with a narrow input domain | [ASCII low-bit projections](ascii-low-bit-projections.md) |
| a fixed table worth synthesizing | [Search-synthesized hashes](search-synthesized-hash-lookups.md) |

### Compress control and state

| When the program needs... | Investigate... |
|---|---|
| a value and mutation in one expression | [Side-effect expression weaving](side-effect-expression-weaving.md) |
| implicit termination at an invalid index | [Exception-terminated iteration](exception-terminated-iteration.md) |
| state hidden in numeric edge behavior | [Numeric-domain abuse](numeric-domain-abuse.md) |
| sentinel traversal without managed bounds checks | [Unsafe pointer sentinels](unsafe-pointer-sentinels.md) |

### Exploit language and library shape

| When repeated syntax is expensive... | Investigate... |
|---|---|
| conversion plus mutation | [Compound-assignment conversions](compound-assignment-conversions.md) |
| a new syntax form replaces structure | [Modern language shortcuts](modern-language-shortcuts.md) |
| a primitive type exposes generic-math APIs | [Primitive generic math](primitive-generic-math.md) |
| a newer LINQ operator removes a lambda or grouping | [Modern LINQ operators](modern-linq-operators.md) |
| a long member or call repeats enough times | [Break-even aliasing](break-even-aliasing.md) |

## Admission criteria

A new advanced entry should satisfy at least one condition:

- exploit a little-known compiler or overload-resolution rule;
- replace a structural construct rather than only whitespace;
- encode several values or branches in one literal;
- expose a modern BCL API with a materially shorter call shape;
- depend on a narrow but precisely useful equivalence domain;
- combine with other techniques in a non-obvious way.

Familiar shortcuts remain in the [foundational categories](../README.md). For a single searchable overview, use the [complete catalog](../catalog.md).
