# Measurement profiles

A byte count is meaningful only when its counted source unit and environment are declared.

## Expression

Counts exactly one expression, excluding punctuation that belongs to a surrounding statement.

```csharp
a+1
```

Expression measurements are useful for comparing local syntax, not for claiming the size of a complete submission.

## Statement

Counts a complete C# statement, including required punctuation.

```csharp
a++;
```

## Function

Counts a complete callable submission under a stated signature and calling convention. The entry must say whether a lambda, local function, method declaration, imports, and surrounding type are included.

## Program

Counts the complete source file. A program profile must state at least:

- target framework and language version;
- whether top-level statements are allowed;
- implicit and global usings;
- permitted project files and external packages;
- source encoding and line endings;
- required input/output behavior.

## Character and byte conventions

Phase 1 records two source measures:

- **Characters:** Unicode scalar values in the exact snippet.
- **UTF-8 bytes:** bytes produced by UTF-8 encoding without a byte-order mark.

ASCII-only snippets use one UTF-8 byte per character. Non-ASCII source can require two to four bytes per Unicode scalar value. A C# `char` and a source-code character are not interchangeable concepts: `char` stores one UTF-16 code unit at runtime.

## Comparison rule

Compare variants only when they use the same measurement scope and equivalence domain. Do not compare a bare expression against a complete statement, a platform-provided function against a standalone program, or a character count against a byte count.

