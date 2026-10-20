# Exceptions as loop sentinels and implicit bounds tests

> **Level:** Expert · **Applicability:** Narrow Special Case · **Risk:** Exploit Like · **Obscurity:** Esoteric

An array access already performs a bounds check. Under sufficiently narrow rules, its failure can replace the explicit loop condition.

## Nested-array break-even

Assume `i` starts at zero and `a[0]` is the exact sequence to process.

### Baseline

```csharp
for(;i<a[0].Length;)f(a[0][i++]);
```

### Golfed variant

```csharp
try{for(;;)f(a[0][i++]);}catch{}
```


For a one-character sequence variable, the exception form loses two bytes. It becomes competitive when the removed `.Length` access or termination logic is long enough.

## The failed access can mutate state

With `a[i++]`, the postfix increment happens before the array access completes. When the final access throws, `i` has already advanced one position beyond the first invalid index.

That normally looks like an unwanted side effect. In golf code it can be consumed as the next state, a count with an offset, or the termination marker for another phase.

## Other sentinel sources

The same pattern can use any exception that is guaranteed to occur exactly at the desired boundary:

- indexing beyond an array or string;
- `First`, `Last`, or another required lookup finding no matching element;
- consuming an exhausted enumerator through a wrapper that throws;
- parsing a deliberately placed invalid token;
- integer division by a state that eventually becomes zero;
- a null dereference at the end of a linked structure.

These are separate equivalence claims. Do not generalize the array proof to another exception source without testing its exact order of side effects.

The [Topological Sort autopsy](../../combinations/topological-sort-peeling-autopsy.md)
shows a complete-program instance: `Last` selects the next sink until no
unmarked node remains, then its failure terminates the otherwise unbounded
loop. The same `catch{}` also hides unrelated failures, so the narrow input and
body guarantees remain part of the proof.

## Terminal APIs can manufacture the boundary

The terminating exception does not need to come from an index expression.
Sequence APIs can combine the final useful lookup with the failure that ends an
otherwise unbounded loop:

- `First` or `Last` throws when no matching element remains;
- `Single` additionally asserts that no second match exists;
- `Max` and `Min` throw for an empty sequence of non-nullable values;
- parsing can terminate on a deliberately invalid token;
- division can terminate when a state reaches zero.

These APIs are not interchangeable. `FirstOrDefault` and `LastOrDefault` return
a default value on an empty source. `SingleOrDefault` does so only for an empty
source and still throws when more than one element exists. Nullable or
reference-type overloads can also have different empty-input behavior. The
sentinel must be proved against the selected overload and target runtime.

The strongest form makes the required operation generate its own boundary. In
the Topological Sort solution, `Last` both chooses the next node and throws when
there is no next node. Adding a separate probe would lose the structural win.

## Caught versus uncaught termination

There are two distinct techniques:

1. catch the expected exception and continue to a final output or return;
2. leave it uncaught and rely on the judge accepting the resulting process.

The second can remove `try`/`catch`, but it changes exit status and normally
writes diagnostics to standard error. Buffered standard output may or may not
have reached the judge. It is valid only when the platform contract explicitly
makes every difference unobservable. A successful local stdout comparison is
not enough.

When the exception is caught, include the handler in the source ledger. When it
is uncaught, include the platform assumptions in the equivalence domain.

## Exception filters are a separate search candidate

An exception filter can inspect state and perform side effects before a handler
is selected:

```csharp
catch(Exception)when(Test()){}
```

This may fuse classification, mutation, and routing when a `catch` is already
required. It is not automatically shorter: `when(...)` is substantial fixed
syntax, the filter runs during exception dispatch, and a false result continues
the search instead of entering the handler. Exceptions thrown by the filter are
treated as a false filter result. Promote a filter only after a complete program
beats the simpler handler; no such general win is claimed by this page.

## Sentinel audit

Before removing an explicit condition, record all five facts:

| Question | Required evidence |
|---|---|
| Which exact operation fails? | selected expression or API overload |
| At which state does it fail? | invariant or exhausted finite-domain test |
| Which side effects occur first? | C# evaluation order and a targeted run |
| What else can throw earlier? | permitted-input and body audit |
| What does the judge observe? | stdout, stderr, exit status, and flushing contract |

The shortest counterexample is usually an input that makes a different
operation throw first. It demonstrates why `catch{}` is not equivalent to
"catch the intended end condition."

## Complete-source break-even

Compare the entire removed boundary with the entire sentinel mechanism:

```text
explicit condition + bound expression + update
    versus
try/catch or accepted crash + failing operation adaptation
```

Exception termination tends to win when the body already performs the failing
lookup, the bound is expensive to repeat, or the post-failure state is useful.
It tends to lose when a short loop condition was the only removed text or when
the handler exists solely to hide the failure.

## Dangerous catch widening

`catch{}` handles every exception. It cannot distinguish the intended end sentinel from an exception thrown by `f`, an allocation failure, or another invalid access in the loop body.

The technique is valid only when:

- no other exception can occur for permitted inputs; or
- every possible exception is allowed to terminate with the same observable result.

This is one reason challenge-domain assumptions are part of the program, not an informal footnote.

## Related techniques

- [Control flow and loops](../control-flow-and-loops/README.md)
- [Side-effect expression weaving](side-effect-expression-weaving.md)
- [Unsafe pointer sentinels](unsafe-pointer-sentinels.md)
- [LINQ terminal operators as loop shells](linq-terminal-operators-as-loop-shells.md)
- [Common false optimizations](../../pitfalls/common-false-optimizations.md)

## Provenance

Exception-driven termination appears in the public C# code-golf tips corpus.
The nested-array break-even example, side-effect analysis, measurements, and
verification harness on this page were independently constructed for CSharp
Caddie.

## Verification

An array variant was compiled and executed with .NET SDK 10.0.400 and C# 14. It summed `[1,2,3]`, terminated on the first invalid access, and left the post-incremented index at four.

## Measurement summary

### Nested-array break-even

| Form | Scope | Characters | UTF-8 bytes |
|---|---|---:|---:|
| Baseline | statement | 33 | 33 |
| Golfed variant | statement | 32 | 32 |
| Saving | | 1 | 1 |

## Entry metadata

- **Entry title:** Exceptions as loop sentinels and implicit bounds tests
- **Status:** `compiled`
- **Categories:** `advanced-and-obscure`, `control-flow-and-loops`, `algorithmic-transformations`
- **Mechanisms:** `exceptions`, `control-flow`, `side-effects`
- **Minimum C#:** 1.0
- **Minimum runtime:** Not specified
- **Reference environment:** C# 14 · .NET 10
- **Measurement scopes:** `statement`, `function`, `program`
- **Typical impact:** Structural
- **Sources:**
  - <https://codegolf.stackexchange.com/questions/173/tips-for-code-golfing-in-c/>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/statements/exception-handling-statements>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/language-specification/statements#exception-filters>
  - <https://learn.microsoft.com/dotnet/api/system.invalidoperationexception>
  - <https://learn.microsoft.com/dotnet/csharp/language-reference/operators/member-access-operators>
