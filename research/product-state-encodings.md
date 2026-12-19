# Product-state encodings and Cartesian enumeration

[C# Caddie](../README.md) · [Research](README.md) · [Algebraic state encodings](../techniques/obscure/algebraic-state-encodings.md)

Several loop indices, phases, or small automaton components can sometimes share
one integer. Mixed radix, bit fields, and Chinese-remainder residues expose
different transition and decoding costs. This is a research direction until a
complete independently constructed C# comparison demonstrates a win.

## Three encodings

For `a in [0,m)` and `b in [0,n)`, mixed radix stores:

```text
x = a + m*b
a = x mod m
b = floor(x/m)
```

It works for arbitrary positive sizes but pays multiplication or division.
Bit fields replace those operations with shifts and masks when component widths
fit convenient powers of two. Unused codes must remain unreachable or decode to
harmless equivalent behavior.

For pairwise coprime `m` and `n`, the Chinese remainder theorem makes:

```text
x mod mn  ↔  (x mod m, x mod n)
```

a bijection. A single counter through `0..mn-1` therefore visits every component
pair exactly once. With `m=3,n=4`, `(x%3,x%4)` covers all twelve pairs.

## Coprimality is the boundary

If the moduli share a greatest common divisor, only residue pairs compatible
modulo that divisor are reachable. For `m=2,n=4`, only four pairs occur before
the sequence repeats, and both residues have the same parity.

This can be either a failure or the desired coupled phase. State the intended
reachable set instead of assuming every residue combination appears.

## Order is observable unless the contract removes it

CRT enumeration does not generally use the same order as nested loops. It is
valid when:

- output order is explicitly irrelevant;
- the decoded order matches the required traversal;
- values are accumulated by an order-independent operation; or
- a later mapping restores the required order and remains shorter.

If output is streamed in row-major order, visiting the same Cartesian set is
not enough.

## Search objective

For each product state, compare:

```text
initialization
+ transition
+ component extraction
+ bound or termination
+ invalid-code handling
+ output adaptation
```

Search moduli and padded component ranges together. A slightly larger coprime
modulus may simplify `%` constants but introduce invalid component values. Two
remainders can be longer than one division and one remainder; source measurement
must decide.

## Failure boundaries

- non-coprime moduli fail to cover the intended Cartesian product;
- padded ranges emit invalid states;
- changed enumeration order is observed;
- `m*n`, the counter, or an affine update overflows its C# type;
- decoding destroys the saving;
- one component transition depends on information discarded by the shared
  representation;
- a conventional flattened index is shorter.

## Experiment protocol

1. Declare component domains, reachable pairs, and required order.
2. Compare nested loops, flattened mixed radix, bit fields, and CRT counters.
3. Search nearby padded coprime moduli and cheap masks.
4. Exhaust every encoded state and prove reachability/closure.
5. Compile and measure complete candidates under the challenge profile.
6. Compare outputs semantically and, when ordered, byte for byte.

## Bit-permutation synthesis

When a packed state already lives in one `uint` or `ulong`, a required reorder
may be expressible as a fixed network of masks, shifts, rotates, and XORs rather
than per-field extraction. Sirrida's permutation generator demonstrates that a
declared bit permutation can be compiled into butterfly/Beneš-style stages and
specialized for a fixed word width.

For code golf, instruction count is the wrong objective. Search must instead
minimize the emitted C# expression including every mask literal, type suffix,
cast, parenthesis, and `BitOperations` qualification. Include direct table
lookup and ordinary field extraction as candidates; a theoretically compact
network often loses source bytes to its constants.

An admissible experiment must declare:

1. the exact source-to-destination bit map and reachable input masks;
2. `uint` or `ulong` semantics, unchecked overflow, and C# shift-count masking;
3. the generated stage sequence and all constants;
4. exhaustive comparison when the live input bits form a tractable domain;
5. complete-source cost against direct extraction and lookup baselines.

SWAR byte predicates belong to the same experiment family. For example,
zero-byte detection relies on cross-lane borrow behavior and high-bit masks.
It should enter the search only when data is already packed in one word; the
large constants and packing/unpacking adapter usually dominate otherwise.

## Sources

- [Chinese Remainder Theorem lecture notes](https://www.rug.nl/staff/steffen.muller/lecture-notes-group18.pdf)
- [Microsoft C# remainder operator](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators#remainder-operator-)
- [Microsoft integral numeric types and overflow](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)
- [Sirrida bit permutations and code generator](https://programming.sirrida.de/bit_perm.html)
- [Sean Anderson's SWAR byte predicates and bit interleaving](https://graphics.stanford.edu/~seander/bithacks.html)

