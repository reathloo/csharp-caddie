# Fuse several state roles into one representation

> **Level:** Expert · **Applicability:** Representation Dependent · **Risk:** Assumption Sensitive · **Obscurity:** Esoteric

State-role fusion removes declarations and synchronization code by letting one
value satisfy several compatible obligations. An output accumulator can also
hold the current state, a delimiter can provide a sentinel, or an input buffer
can become the working set after its original value is no longer needed.

## Recognition signal

Investigate this pattern when:

- two structures are updated together after every transition;
- a visited set repeats information already present in output;
- the latest output item is also the next transition's input;
- a delimiter, padding value, sign, or terminator can encode state; or
- one value becomes dead before a later phase needs another value.

The proof obligation is precise: one carrier must retain every fact still live,
and each later consumer must recover its fact without losing the source saving.

## Three forms

1. **Phase reuse:** a variable changes meaning after its old value's last read.
2. **Encoded coexistence:** several live fields occupy different bits, digits,
   characters, signs, or regions of one value.
3. **Derived role:** a value is not stored separately because it can be recovered
   from another carrier, such as the latest output item providing current state.

Model information rather than variable names. Two values of the same type are
not automatically fusible, and values of different types may still share a
carrier across non-overlapping phases.

## Candidate worksheet

| Question | Record |
|---|---|
| What separate roles exist? | input, working set, visited state, latest item, output, delimiter, termination |
| Which facts overlap in time? | mark each first write and last read |
| Which facts are derivable? | length, sign, first or last item, delimiter position, output prefix |
| Which carrier preserves the overlap? | bits, base-`B` digits, string regions, tuple components, numeric edge states |
| What updates all roles together? | one assignment, replacement, shift, append, or recurrence |
| What does the judge observe? | final value, stdout, ordering, whitespace, exit behavior |
| What is the smallest collision? | two carrier states needing different futures |
| What overhead appears? | decoder, masks, casts, scans, qualification, sentinel repair |

Reject a fusion as soon as two distinguishable future states collapse to the
same carrier state. That collision is a correctness failure even when samples
pass.

## Cost ledger

Fusion can remove declarations, synchronization assignments, a visited set,
conversion between working state and output, a latest-value local, or explicit
delimiter state. It can add repeated scans, decoding, escaping, casts, and
stronger domain constraints. Count every recovery site at the complete
submission scope.

## Failure boundaries

- A destructive update does not also mark a value as visited unless the same
  operation provably preserves that fact.
- Character recovery fails for multi-character labels unless the carrier stores
  unambiguous boundaries.
- Reusing input is invalid while an observer or later phase still needs its
  original value.
- A delimiter cannot be a sentinel when it can also occur as ordinary data
  without an escape rule.
- Phase reuse is invalid when the two liveness intervals overlap.

## Combination routes

- [LINQ terminal operators as loop shells](../../techniques/advanced-and-obscure/linq-terminal-operators-as-loop-shells.md)
  can supply a writable per-element parameter.
- [Side-effect expression weaving](../../techniques/advanced-and-obscure/side-effect-expression-weaving.md)
  can update the carrier while producing a control value.
- [Tuple expression sequencing](../../techniques/advanced-and-obscure/tuple-expression-sequencing.md)
  can order several carrier updates.
- [Packed bitset lookups](../../techniques/advanced-and-obscure/packed-bitset-lookups.md)
  and [BigInteger digit-vector DP](../../techniques/advanced-and-obscure/big-integer-digit-vectorization.md)
  are numeric encoded-coexistence variants.

## Evidence boundary

This entry records a structural method, not a complete challenge submission.
Promote a concrete application to `tested` only with an independently
constructed example whose carrier invariant, counterexamples, source count,
and differential harness are all published.

## Entry metadata

- **Entry title:** Fuse several state roles into one representation
- **Status:** `draft`
- **Problem signatures:** `parallel-state`, `duplicated-state`, `stored-output`, `phase-local-state`
- **Categories:** `algorithmic-transformations`, `problem-solving`, `data-packing-and-lookups`
- **Mechanisms:** `state-role-fusion`, `liveness`, `derived-state`, `representation-reuse`
- **Measurement scopes:** Technique dependent
- **Typical impact:** Structural
- **Provenance:** Independently written abstraction; complete challenge source intentionally omitted
