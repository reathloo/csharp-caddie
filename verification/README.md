# Reproducing technique evidence

The verification registry keeps measured snippets and their behavioral harnesses
in one file. The CLI hides temporary project creation, compilation, execution,
output comparison, and cleanup behind two commands.

## Measure an exact source file

```sh
dotnet run --project tools/Caddie.Verify -- measure path/to/source.cs
```

Characters are Unicode scalar values. Bytes are UTF-8 without a byte-order mark,
matching the repository's measurement convention.

## Verify registered comparisons

```sh
dotnet run --project tools/Caddie.Verify -- verify
```

For every entry in [`cases.json`](cases.json), the verifier:

1. checks the declared character and UTF-8-byte counts;
2. creates isolated temporary projects for both variants;
3. compiles them under the declared framework and language version;
4. runs the same behavioral harness around each snippet;
5. compares exit code, standard output, and standard error exactly;
6. removes the temporary projects.

The initial registry covers conservation-law counting, algebraic state
encoding, and `BigInteger` digit-vector DP. Add another object to `cases.json`
instead of creating a new test project. The `{{SOURCE}}` marker identifies where
the measured snippet is inserted into its unmeasured verification harness.

Passing differential tests establish equivalence on the registered harness, not
global optimality or correctness outside the documented equivalence domain.
