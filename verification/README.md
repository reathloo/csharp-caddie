# Reproducing technique evidence

[C# Caddie](../README.md)

The verification registry keeps measured snippets and their behavioral harnesses
in one file. The CLI hides temporary project creation, compilation, execution,
output comparison, report generation, documentation checks, and cleanup behind
a small command set.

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
| regenerate the registry report | `dotnet run --project tools/Caddie.Verify -- report` |
| reject a stale registry report | `dotnet run --project tools/Caddie.Verify -- check-report` |
| check local links and registered sources | `dotnet run --project tools/Caddie.Verify -- check-docs` |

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

The registry covers independently constructed technique and combination
examples, including complete programs that are not challenge submissions. Add
another object to `cases.json` instead of creating a new test project. The
`{{SOURCE}}` marker identifies where the measured snippet is
inserted into its unmeasured verification harness. A program case may also set
an `arguments` array; every string becomes one command-line argument passed
unchanged to both compiled variants.

Passing differential tests establish equivalence on the registered harness, not
global optimality or correctness outside the documented equivalence domain.

## Keep the report and documentation synchronized

```sh
dotnet run --project tools/Caddie.Verify -- report
dotnet run --project tools/Caddie.Verify -- check-report
dotnet run --project tools/Caddie.Verify -- check-docs
```

`report` generates [`report.md`](report.md) from the exact registered sources
and declared profiles. It records counts and savings; it does not claim that a
case has passed. Run `verify` for behavioral evidence. `check-report` fails when
the committed report differs from the registry.

`check-docs` checks relative Markdown link targets, confirms that every
registered page contains its exact Baseline and Golfed source, and requires that
the page is marked `tested` or `verified`. It intentionally does not validate
external URLs, prose claims, heading anchors, source authority, or mathematical
proofs. Those remain review tasks.

## Interpret the evidence

A passing registry entry confirms the declared source counts and equal observed
behavior for its harness. The documentation's broader mathematical constraints,
source attribution, and any earlier experiments still require separate review.
See the [status model](../docs/reference/status-model.md) before changing an
entry's evidence label.
