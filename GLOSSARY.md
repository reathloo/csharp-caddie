# CSharp Caddie

Canonical language for describing and comparing C# code-golf techniques.

## Entries

**Technique**:
A reusable principle or transformation that can reduce source length under stated constraints.
_Avoid_: Trick, hack, optimization (when source length is the only property being improved)

**Baseline**:
The concrete source form against which a golfed variant is measured; it is not claimed to be the only normal or idiomatic implementation.
_Avoid_: Normal code, original code

**Golfed variant**:
A shorter alternative to a baseline within the same measurement scope and stated behavioral contract.
_Avoid_: Better code, optimized code

**Constraint**:
A condition that must hold for a technique or equivalence claim to remain valid.
_Avoid_: Caveat (when the condition is required, not optional)

**Measurement scope**:
The exact source unit counted as an expression, statement, function, or complete program.
_Avoid_: Code size (without a declared scope)

**Character count**:
The number of Unicode scalar values in the exact source being measured under the project’s counting convention.
_Avoid_: Length (without specifying the unit)

**UTF-8 byte count**:
The number of bytes used by the exact source after UTF-8 encoding without a byte-order mark.
_Avoid_: File size (unless the complete file is the measurement scope)

**Candidate**:
A potentially useful technique or research direction that has not yet met the requirements for the main reference.
_Avoid_: Technique (when no concrete shortening has been demonstrated)

**Case study**:
A step-by-step transformation that combines multiple techniques in a larger expression, function, algorithm, or program.
_Avoid_: Technique (when the value lies in the sequence and interaction of several techniques)

**Equivalence domain**:
The declared inputs, types, environment, and observable behavior for which a baseline and golfed variant are claimed to match.
_Avoid_: Same behavior (without boundaries)

