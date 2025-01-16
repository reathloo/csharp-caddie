# Reference environment

Stable CSharp Caddie examples target:

- .NET 10
- C# 14
- UTF-8 source without a byte-order mark
- LF line endings
- no preview features

This is a reproducibility anchor, not a claim that every technique requires C# 14. Each page should record the earliest version it needs when that is known.

## Configuration-sensitive costs

Source length can change when an environment provides:

- top-level statements;
- implicit or global `using` directives;
- extra referenced assemblies or packages;
- platform-specific input/output helpers;
- a function-submission wrapper;
- interactive-session state.

These conveniences are valid only when the measurement profile explicitly permits them. Hidden project configuration must not be used to make a standalone program appear shorter.

