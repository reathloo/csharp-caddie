# Nim: encode move selection and output in one integer

> **Scope:** Complete top-level program · **Status:** Tested · **Reference environment:** C# 14 / .NET 10; live platform C# 15 / .NET 11

This autopsy follows a measured route from a compact XOR scanner to a 100-byte C# solution for code.golf's Nim hole. The final source was accepted by the live judge and led the C# byte ranking on 2026-12-15. That establishes a current leaderboard result, not a proof of global optimality.

Evidence markers are used throughout:

- **M** — measured locally for this page;
- **S** — supported by the pinned platform source or live challenge page;
- **R** — reported by the supplied optimization record but not independently reproduced here;
- **D** — derived from the declared domain and shown reasoning.

## Challenge contract

- **Input:** Each command-line argument is one Nim position encoded as one to five ASCII digits `1` through `5`, separated by single spaces, for example `"2 4 1"`. The generator starts from sorted multisets, shuffles each retained position, and includes only positions with exactly one winning move. (S)
- **Required output:** For every argument, write the zero-based pile index and number of objects to remove, separated by one space and followed by a newline. (S)
- **Guaranteed domain:** Every pile contains `1..5` objects and every supplied position has exactly one winning move. (S)
- **Submission form:** Complete top-level C# source. The platform supplies `args` and global imports including `System` and `System.Linq`. (S)
- **Scoring:** The final source is ASCII, so its score is 100 characters and 100 UTF-8 bytes when submitted without a BOM or trailing newline. (M; live score S)
- **Environment:** The stable repository reproduction uses C# 14 / .NET 10. The pinned code.golf Dockerfile builds the runner with .NET SDK 11.0.101 and the runner requests `LanguageVersion.Latest`. The live acceptance is the platform check for the final source. (M/S)

For piles `p[j]`, let `x` be their bitwise XOR. Replacing pile `p` by `t` leaves XOR `x^p^t`; this is zero exactly when `t=p^x`. The number removed is therefore

```text
d=p-(p^x)
```

The move is legal and winning exactly when `d>0`. Under the challenge's uniqueness guarantee, exactly one candidate has a positive `d`; all other pile candidates have a negative value. (D)

## Correct readable baseline

```csharp
foreach(var s in args){var p=s.Split(' ').Select(int.Parse).ToArray();var x=p.Aggregate((a,b)=>a^b);for(int i=0;i<p.Length;i++){var n=p[i]^x;if(n<p[i])Console.WriteLine(i+" "+(p[i]-n));}}
```

This version parses the piles, computes their XOR once, and tests every pile. Exactly one target `n=p[i]^x` is smaller than its pile. It is 187 characters / 187 UTF-8 bytes. (M)

## Bottleneck map

| Layer | Source cost | Why it exists | Candidate direction |
|---|---|---|---|
| Parsing | `Split`, `int.Parse`, array materialization | convert one-digit piles | project low ASCII bits directly |
| Global XOR | separate `x` pass and local | every candidate needs the same Nim sum | recompute inside a selector if that removes surrounding state |
| Search | loop and positive test | choose the unique winning pile | give every character a signed score and take `Max` |
| Output | index arithmetic, amount arithmetic, separator | render two fields | encode both fields as decimal digits of the selected score |
| Outer traversal | `foreach` | process every argument | always-false `Any` predicate on the accepted compiler |

The final program deliberately performs quadratic work per argument. The maximum argument length is nine characters, so eliminating source structure is more valuable here than avoiding repeated scans.

## Stage 1 — scan characters instead of parsing piles

```csharp
foreach(var s in args){int i=0,x=0,d;s.Sum(c=>x^=c&7);while((d=s[i]-(s[i++]^x))<0);Console.WriteLine(i/2+" "+d);}
```

ASCII digits `'1'..'5'` expose their values in the low three bits; spaces contribute zero. `Sum` is used only to force the XOR side effects. The scanner then visits alternating digit and space characters until the unique positive difference is found. After reading a digit at offset `2*k`, the incremented index is `2*k+1`, so integer division by two recovers `k`.

Complete measured size: **113 characters / 113 UTF-8 bytes**. (M)

This stage is already tightly golfed, but it still pays for `i`, `x`, `d`, a search loop, a branch, and explicit two-field output.

## Stage 2 — expose old and new character state in one expression

```csharp
args.Any(s=>s.Where((c,i)=>c>s.Sum(b=>c^=b&='G')*0+c&&Console.WriteLine(i/2+" "+(s[i]-c))is GC).Any());
```

The indexed `Where` selector supplies both a character candidate and its offset. The inner `Sum` captures and mutates the outer parameter `c`.

`b&='G'` is not a decorative spelling of `b&7`:

- for the guaranteed space and digit characters, both produce `0..5`;
- `&=` stores the result back into the local `char` parameter `b` and the assignment expression has type `char`;
- the surrounding `c^=` therefore remains a valid `char` compound assignment;
- `c^=b&7` fails because `b&7` has type `int`, which is not implicitly convertible to the outer compound assignment's `char` target.

C# evaluates the left `c` of the comparison before the right operand. The inner scan then changes `c`; `*0` discards `Sum`'s numeric result, and the final `+c` exposes the new state. This removes the explicit XOR local and scan loop.

Both `Where` and the outer `Any` require terminal consumers. The `Console.WriteLine(...)is GC` predicate is an environment-dependent Roslyn behavior that performs output but remains false, so `Any` visits every argument.

Complete measured size: **103 characters / 103 UTF-8 bytes**. (M)

## Stage 3 — telescope the mutation and score every character

The key selector is:

```csharp
s.Sum(b=>c-(c^=b&='G'))
```

Each term reads the old `c`, performs the XOR transition, and subtracts the new state. Across the complete input, all intermediate states cancel. The result is `c_start-c_end`, which is exactly the removal difference `d` for a digit candidate. A space candidate produces `-x` and cannot win.

This is the reusable [telescoping state-difference](../techniques/advanced-and-obscure/telescoping-state-differences.md) mechanism. It removes the zero multiplier and makes every selector return the value needed by the next phase.

The remaining problem is to choose the positive candidate while preserving both output fields. For a character offset `i=2*k`, encode the winning result as:

```text
i+(d^(4*i)) = 10*k+d
```

For a winner, `1<=d<=5` occupies only the low three bits while `4*i=8*k`; XOR therefore acts like addition. Adding `i=2*k` produces `10*k+d`.

For a losing digit, `d` is negative. In two's-complement form its high bits are set, so XOR with `4*i` clears the corresponding index bits and the added `i` cannot make the result positive. Spaces also remain non-positive over the complete bounded domain. Thus `Max()` selects the unique winner and returns a decimal number whose tens digit is the pile index and whose units digit is the removal amount. (D; exhaustively tested M)

The direct form needs parentheses:

```csharp
args.Any(s=>Console.WriteLine($"{s.Select((c,i)=>(s.Sum(b=>c-(c^=b&='G'))^i*4)+i).Max():0 0}")is GC);
```

Complete measured size: **101 characters / 101 UTF-8 bytes**. (M)

Without the parentheses, C# precedence would parse the XOR against the complete following additive expression and change the score.

## Stage 4 — let compound assignment return the encoded score

```csharp
args.Any(s=>Console.WriteLine($"{s.Select((c,i)=>i+=s.Sum(b=>c-(c^=b&='G'))^i*4).Max():0 0}")is GC);
```

`i+=...` is both the addition and the selector result. The indexed `Select` parameter is a fresh local for each candidate, so mutating it cannot alter the next element's index. This saves the final byte.

The custom numeric format `0 0` renders the two mandatory decimal positions with a literal space between them. Values `1..5` become `0 1` through `0 5`; values `11..45` become the required nonzero index and amount. The format therefore performs decimal conversion, leading-zero insertion for pile zero, and field separation in one operation.

Complete measured size: **100 characters / 100 UTF-8 bytes**. (M/S)

## Transformation log

| Stage | Structural change | Characters | UTF-8 bytes | New constraint |
|---:|---|---:|---:|---|
| 0 | Parsed readable baseline | 187 | 187 | one to five one-digit piles |
| 1 | Character projection and explicit winning scan | 113 | 113 | ASCII digits and single spaces |
| 2 | Indexed LINQ pipeline and mutable captured `char` | 103 | 103 | terminal enumeration; Roslyn `void is GC` behavior |
| 3 | Telescoping difference, signed maximum, decimal payload | 101 | 101 | unique winner and bounded index/value proof |
| 4 | Compound assignment returns the payload | **100** | **100** | indexed selector parameter may be mutated locally |

The route removes 87 bytes from the readable baseline and 13 from the compact 113-byte scanner. The decisive change is not lexical cleanup: selection and final rendering are made to consume the same integer.

## Rejected branches and boundaries

| Candidate | Best measured size | Why it lost or failed |
|---|---:|---|
| `MaxBy(b=>b&x)` | 119 (R) | identifies a useful pile but leaves index recovery and amount computation separate |
| Raw-character telescoping with `%16` / `%8` | 103 (R) | avoids the `'G'` mask but needs remainder repairs for selection and amount |
| `(d|i*8)-i*3` score | above 101 route (R) | valid earlier encoding, longer than the XOR score |
| `d^i*5` | invalid | for `"1 3"`, `i=2,d=2` produces 8 instead of encoded output 12 |
| naive `5*i+d` selected by `Max` | invalid | a later negative candidate can still have a larger encoded value; `"2 1"` is a counterexample |

The final source also stops being valid if piles become multi-digit, separators change, a zero-sized pile is admitted, the position can have no winning move, or more than one winning move is accepted. Its `O(m²)` scan is justified only by the nine-character maximum.

## Verification

- **Exact build:** The 100-byte ASCII source compiled locally in Release with .NET SDK 10.0.400 / runtime 10.0.11 under the repository's C# 14 profile. Warnings CS7023 and CS0184 are expected from `is GC`. (M)
- **Exhaustive oracle comparison:** An independent recursive game oracle checked all 1,727 permitted ordered positions with one winning move. (M)
- **Intermediate stages:** The exact 113-, 103-, and 101-byte programs were compiled separately and each matched the same oracle on all 1,727 positions. The 103- and 101-byte stages emitted only the expected CS7023/CS0184 compiler warnings. (M)
- **Order and batching:** 100 additional deterministic runs each selected one ordering from all 120 retained multisets, shuffled the 120 arguments, and compared complete stdout, stderr, and exit status. (M)
- **Central registry:** The exact 187-byte readable Baseline and 100-byte Golfed variant are registered with boundary arguments covering pile zero output, a late winning pile, five piles, and counterexamples to rejected score formulas. (M)
- **Live platform:** code.golf accepted the 100-byte submission; the live C# bytes table placed it first ahead of the previous 101-byte entry on 2026-12-15. (S)
- **Remaining uncertainty:** The expression search covered a bounded grammar, not all C# programs. Neither the local tests nor the live ranking prove a 100-byte global minimum.

## Reusable lessons

- If a transition contributes `old-new`, try a [telescoping aggregate](../techniques/advanced-and-obscure/telescoping-state-differences.md) before storing the old value or final accumulator.
- A compound assignment's result type matters inside a chain. A `char` mask such as `&='G'` can preserve a narrow type where `&7` promotes to `int`; see [compound-assignment conversions](../techniques/advanced-and-obscure/compound-assignment-conversions.md).
- Search score expressions against both obligations: the winner must encode the exact output, and every loser must rank below it. A correct winner formula alone is insufficient.
- Let the selected scalar carry output structure. [Custom numeric formatting](../techniques/formatting/README.md) can split decimal positions and supply mandatory zeroes.
- Recomputing a tiny aggregate can be shorter than retaining it when that makes a selector self-contained.
- Preserve minimal counterexamples such as `"2 1"` and `"1 3"`; they explain why shorter-looking score formulas fail.

## Autopsy metadata

- **Challenge source:** [code.golf Nim](https://code.golf/nim); pinned generator at [`616ea2e`](https://github.com/code-golf/code-golf/blob/616ea2e70240d99b58b937d438f9421eb80abe43/hole/nim.go)
- **Leaderboard evidence:** [C# byte ranking](https://code.golf/rankings/holes/nim/c-sharp/bytes), observed 2026-12-15
- **Solution provenance:** Developed in an AI-assisted optimization session for reathloo; reconstructed and independently verified for C# Caddie from the supplied working record
- **Authors and credits:** reathloo and OpenAI Codex; code.golf hole by CornerMercury
- **Measurement profile:** Complete top-level ASCII program, no BOM, no trailing newline
- **Last verified:** 2026-12-15
- **Related techniques:** [telescoping state differences](../techniques/advanced-and-obscure/telescoping-state-differences.md), [compound assignment](../techniques/advanced-and-obscure/compound-assignment-conversions.md), [LINQ loop shells](../techniques/advanced-and-obscure/linq-terminal-operators-as-loop-shells.md), [`void` predicates](../techniques/advanced-and-obscure/void-calls-as-false-predicates.md), [ASCII projections](../techniques/advanced-and-obscure/ascii-low-bit-projections.md), [formatting](../techniques/formatting/README.md)
- **Platform sources:** [runner](https://github.com/code-golf/code-golf/blob/616ea2e70240d99b58b937d438f9421eb80abe43/langs/c-sharp/c-sharp.cs), [Dockerfile](https://github.com/code-golf/code-golf/blob/616ea2e70240d99b58b937d438f9421eb80abe43/langs/c-sharp/Dockerfile), [test construction](https://github.com/code-golf/code-golf/blob/616ea2e70240d99b58b937d438f9421eb80abe43/hole/0hole.go), [output comparison](https://github.com/code-golf/code-golf/blob/616ea2e70240d99b58b937d438f9421eb80abe43/hole/play.go)
