# Product-state encodings and Cartesian enumeration

[C# Caddie](../README.md) · [Research](README.md) · [Algebraic state encodings](../techniques/advanced/algebraic-state-encodings.md)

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

## Sources

- [Chinese Remainder Theorem lecture notes](https://www.rug.nl/staff/steffen.muller/lecture-notes-group18.pdf)
- [Microsoft C# remainder operator](https://learn.microsoft.com/dotnet/csharp/language-reference/operators/arithmetic-operators#remainder-operator-)
- [Microsoft integral numeric types and overflow](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)

