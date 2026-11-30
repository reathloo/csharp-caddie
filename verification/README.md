# Reproducing technique evidence

[C# Caddie](../README.md)

The verification registry keeps measured snippets and their behavioral harnesses
in one file. The CLI hides temporary project creation, compilation, execution,
output comparison, and cleanup behind two commands.

## Before running

Use the .NET 10 SDK and run the commands from the repository root. The
registered snippets target C# 14; their individual compilation settings live
beside the examples in the registry.

The registry contains executable C# code. Review changes from unfamiliar
contributors before running them; see the [security policy](../SECURITY.md).

| Goal | Command |
|---|---|
| reproduce all registered comparisons | `dotnet run --project tools/Caddie.Verify -- verify` |
| measure one source file | `dotnet run --project tools/Caddie.Verify -- measure path/to/source.cs` |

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

## Interpret the evidence

A passing registry entry confirms the declared source counts and equal observed
behavior for its harness. The documentation's broader mathematical constraints,
source attribution, and any earlier experiments still require separate review.
See the [status model](../docs/reference/status-model.md) before changing an
entry's evidence label.
