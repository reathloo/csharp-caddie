# Current code.golf C# platform profile

This page records a time-sensitive external platform profile. It does not replace
C# Caddie's stable C# 14 / .NET 10 reference environment.

> [!WARNING]
> Verified from the public code.golf repository at commit
> [`889f0cf`](https://github.com/code-golf/code-golf/tree/889f0cffffb82df7f94fc3aa9ece12de7914dd9a)
> on 2026-11-28. Recheck the runner before relying on it for a submission.

The live [code.golf About page](https://code.golf/about) reported **C# 15.0 on
.NET 11.0.1** on 2026-12-18. The table below remains the repository-backed
snapshot at the pinned commit; the version difference demonstrates why live and
source snapshots must be recorded separately.

## Compiler and runtime

| Property | Observed profile |
|---|---|
| Language | C# 15, `LanguageVersion.Latest` |
| Runtime | .NET 11.0.0 |
| Source form | top-level C# source read from standard input |
| Output kind | console application |
| Optimization | Roslyn `Release` optimization |
| Unsafe code | enabled |
| Globalization | invariant mode enabled |

The platform configuration reports `C# 15.0 on .NET 11.0.0`. C# Caddie entries
verified under C# 14 / .NET 10 therefore need a separate platform check before
claiming the same behavior or score.

## Supplied global usings

The runner injects these namespaces:

```csharp
System
System.Collections.Generic
System.IO
System.Linq
System.Net.Http
System.Threading
System.Threading.Tasks
```

Practical consequences:

- `Console`, `GC`, `DateTime`, and other `System` types need no qualification.
- LINQ extension methods such as `Any`, `Sum`, `LeftJoin`, and `Shuffle` are in scope.
- top-level code receives the implicit `args` parameter.
- `System.Numerics` and `System.Text.RegularExpressions` are **not** globally
  imported, even though their assemblies are referenced.

## Referenced capabilities

The runner explicitly references assemblies containing:

- the C# runtime binder required by `dynamic`;
- `System.Dynamic.ExpandoObject`;
- `System.Numerics.BigInteger`;
- `System.Text.RegularExpressions.Regex`;
- collections and LINQ.

Assembly availability does not erase namespace cost. A `BigInteger` or `Regex`
technique still needs a qualification, import, alias, or a context that infers the
type without spelling it.

## Site-specific opportunities

| Opportunity | Why it exists | Required caution |
|---|---|---|
| top-level `args` | wrapper supplies the entry point and arguments | whole-program profile only |
| LINQ terminals | `System.Linq` is globally imported | enumeration and overload behavior still matter |
| `dynamic` | runtime binder assembly is referenced | binding changes to runtime |
| unsafe pointers | compilation enables unsafe code | runner memory behavior and termination |
| invariant formatting | globalization invariant mode is set | do not generalize to ordinary .NET environments |
| .NET 11 APIs | current runtime exposes newer library shapes | profile can change without the stable corpus changing |

## Reproduction boundary

The repository source establishes configuration, not the behavior of every future
deployment. A reproducible platform claim should record:

1. the code.golf repository commit;
2. the C# runner source and language configuration;
3. the submission source and measured score;
4. any diagnostics observed during compilation;
5. the date the live environment was checked.

## Sources

- [C# runner source at the verified commit](https://github.com/code-golf/code-golf/blob/889f0cffffb82df7f94fc3aa9ece12de7914dd9a/langs/c-sharp/c-sharp.cs)
- [C# runner project at the verified commit](https://github.com/code-golf/code-golf/blob/889f0cffffb82df7f94fc3aa9ece12de7914dd9a/langs/c-sharp/c-sharp.csproj)
- [Language configuration at the verified commit](https://github.com/code-golf/code-golf/blob/889f0cffffb82df7f94fc3aa9ece12de7914dd9a/config/data/langs.toml#L376-L399)
- [code.golf C# wiki](https://code.golf/wiki/langs/c-sharp)
