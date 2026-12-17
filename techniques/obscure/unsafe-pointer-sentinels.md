# Unsafe pointer walking with terminator sentinels

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Exploit Like · **Obscurity:** Esoteric

When a challenge profile already permits unsafe code and supplies a pointer to terminated character data, pointer movement can replace an index, a length parameter, and repeated indexed access.

## Replace the index with the pointer itself

The following independently constructed functions sum UTF-16 code units until a zero terminator. Both assume that `p` points to a valid terminated buffer.

### Baseline

```csharp
unsafe int S(char*p,int i=0)=>p[i]<1?0:p[i]+S(p,i+1);
```

### Golfed variant

```csharp
unsafe int S(char*p)=>*p<1?0:*p+S(p+1);
```


The pointer is both the cursor and the recursive state. `*p<1` checks the terminator, `*p` yields the current value, and `p+1` advances without another variable.

## Mutate the pointer inside a larger expression

Prefix increment can expose both the new pointer and its pointed-to value.

### Baseline

```csharp
p++;*p
```

### Golfed variant

```csharp
*++p
```

In a comparison chain or Boolean recurrence, this can advance the cursor, load the next character, and provide a value to the enclosing operator with one fragment.

This is especially dense when short-circuiting supplies the base case and a non-short-circuit Boolean operator forces the recursive step.

## Input-contract cost matters

Ordinary C# callers cannot freely turn a managed string into a persistent `char*`. A standalone solution may need:

- an `unsafe` context;
- the compiler option that permits unsafe code;
- a `fixed` statement that pins the string;
- a wrapper guarantee about termination and pointer lifetime.

If those costs belong to the submission, the pointer version can lose. Treat `char*` input and `string` input as different measurement profiles rather than silently excluding the conversion.

## Provenance

Milk's public C# answer to “Is it a Bumpy Word?”, improved with suggestions from Scepheo, demonstrates the stronger combination: a terminated `char*`, pointer mutation inside comparisons, Boolean recurrence, and recursion in one expression. This page does not reproduce that solution; its summation example independently isolates the pointer-state mechanism.

## Constraints

- Reading beyond valid terminated storage is undefined and can crash or expose unrelated memory.
- Embedded zero characters terminate processing early.
- Stack depth grows with this recursive example unless another control structure is used.
- Pointer arithmetic is measured in `char` elements, not bytes.
- The wrapper, compiler flags, and counted scope must be stated.

## Related techniques

- [Exception-terminated iteration](exception-terminated-iteration.md)
- [Strings and text](../foundations/strings-and-text.md)
- [Runtime and unsafe configuration](../foundations/runtime-and-project-configuration.md)
- [Side-effect expression weaving](../advanced/side-effect-expression-weaving.md)

## Verification

The moving-pointer summation function was compiled with unsafe blocks enabled and executed against a fixed `"abc"` string using .NET SDK 10.0.400 and C# 14. It returned 294, the sum of the three UTF-16 code units.

## Measurement summary

### Replace the index with the pointer itself

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | function | 53 | 53 |
| Golfed variant | function | 39 | 39 |
| Saving | | 14 | 14 |

## Entry metadata

- **Entry title:** Unsafe pointer walking with terminator sentinels
- **Status:** `compiled`
- **Categories:** `obscure`, `strings-and-text`, `control-flow-and-loops`
- **Mechanisms:** `unsafe`, `pointers`, `recursion`, `sentinels`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `function`
- **Typical impact:** Structural
- **Sources:**
  - <https://codegolf.stackexchange.com/a/93042>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/unsafe-code>
