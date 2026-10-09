using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

return await CaddieVerifier.RunAsync(args);

static class CaddieVerifier
{
    static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static async Task<int> RunAsync(string[] args)
    {
        try
        {
            AssertMetricSemantics();

            return args.FirstOrDefault() switch
            {
                "measure" when args.Length == 2 => Measure(args[1]),
                "verify" when args.Length <= 2 => await VerifyAsync(args.ElementAtOrDefault(1)),
                "report" when args.Length <= 3 => Report(
                    args.ElementAtOrDefault(1), args.ElementAtOrDefault(2), check: false),
                "check-report" when args.Length <= 3 => Report(
                    args.ElementAtOrDefault(1), args.ElementAtOrDefault(2), check: true),
                "check-docs" when args.Length <= 2 => CheckDocs(args.ElementAtOrDefault(1)),
                _ => Usage()
            };
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"ERROR: {exception.Message}");
            return 1;
        }
    }

    static int Measure(string path)
    {
        var source = File.ReadAllText(path, new UTF8Encoding(false, true));
        var metrics = SourceMetrics.From(source);
        Console.WriteLine($"{path}: {metrics.Characters} characters, {metrics.Utf8Bytes} UTF-8 bytes");
        return 0;
    }

    static async Task<int> VerifyAsync(string? registryPath)
    {
        var root = FindRepositoryRoot();
        var registry = LoadRegistry(root, registryPath);

        var failures = 0;
        foreach (var item in registry.Cases)
        {
            var result = await VerifyCaseAsync(root, item);
            if (result.Count == 0)
            {
                var baseline = SourceMetrics.From(item.Baseline.Source);
                var golfed = SourceMetrics.From(item.Golfed.Source);
                Console.WriteLine(
                    $"PASS {item.Id} [{item.Scope}]  {baseline.Utf8Bytes}->{golfed.Utf8Bytes} bytes  " +
                    $"({baseline.Characters}->{golfed.Characters} chars)");
            }
            else
            {
                failures++;
                Console.Error.WriteLine($"FAIL {item.Id}");
                foreach (var message in result)
                    Console.Error.WriteLine($"  {message}");
            }
        }

        Console.WriteLine($"Verified {registry.Cases.Count - failures}/{registry.Cases.Count} cases.");
        return failures == 0 ? 0 : 1;
    }

    static int Report(string? registryPath, string? reportPath, bool check)
    {
        var root = FindRepositoryRoot();
        var registry = LoadRegistry(root, registryPath);
        reportPath = Path.GetFullPath(reportPath ?? Path.Combine(root, "verification", "report.md"));
        var report = BuildReport(registry);

        if (check)
        {
            if (!File.Exists(reportPath))
                throw new FileNotFoundException($"Generated report is missing: {reportPath}");
            var existing = File.ReadAllText(reportPath, new UTF8Encoding(false, true));
            if (!string.Equals(existing, report, StringComparison.Ordinal))
                throw new InvalidDataException(
                    "Generated verification report is out of date. Run the report command and commit the result.");
            Console.WriteLine($"Verification report is current: {Path.GetRelativePath(root, reportPath)}");
            return 0;
        }

        File.WriteAllText(reportPath, report, new UTF8Encoding(false));
        Console.WriteLine($"Wrote {Path.GetRelativePath(root, reportPath)} for {registry.Cases.Count} cases.");
        return 0;
    }

    static int CheckDocs(string? registryPath)
    {
        var root = FindRepositoryRoot();
        var registry = LoadRegistry(root, registryPath);
        var failures = new List<string>();
        var markdownFiles = Directory.EnumerateFiles(root, "*.md", SearchOption.AllDirectories)
            .Where(path => !path.Split(Path.DirectorySeparatorChar).Contains(".git", StringComparer.Ordinal))
            .ToArray();

        var linkPattern = new Regex(@"\[[^\]]*\]\((?<target>[^)]+)\)", RegexOptions.CultureInvariant);
        foreach (var markdownPath in markdownFiles)
        {
            var content = File.ReadAllText(markdownPath, new UTF8Encoding(false, true));
            foreach (Match match in linkPattern.Matches(content))
            {
                var target = match.Groups["target"].Value.Trim();
                if (target.StartsWith('<') && target.EndsWith('>'))
                    target = target[1..^1];
                if (target.Length == 0 || target[0] == '#' ||
                    target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
                    continue;

                target = target.Split('#', 2)[0];
                var resolved = Path.GetFullPath(Uri.UnescapeDataString(target), Path.GetDirectoryName(markdownPath)!);
                if (!File.Exists(resolved) && !Directory.Exists(resolved))
                    failures.Add($"missing link target: {Path.GetRelativePath(root, markdownPath)} -> {target}");
            }
        }

        foreach (var item in registry.Cases)
        {
            var entryPath = ResolveWithinRoot(root, item.Entry);
            if (!File.Exists(entryPath))
            {
                failures.Add($"registered entry does not exist: {item.Entry}");
                continue;
            }

            var content = File.ReadAllText(entryPath, new UTF8Encoding(false, true));
            if (!content.Contains(item.Baseline.Source, StringComparison.Ordinal))
                failures.Add($"registered baseline is absent from {item.Entry}");
            if (!content.Contains(item.Golfed.Source, StringComparison.Ordinal))
                failures.Add($"registered golfed source is absent from {item.Entry}");
            if (!Regex.IsMatch(content, @"Status:\*{0,2}\s*`?(tested|verified)`?",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                failures.Add($"registered entry is not marked tested or verified: {item.Entry}");
        }

        if (failures.Count > 0)
        {
            foreach (var failure in failures)
                Console.Error.WriteLine($"FAIL {failure}");
            return 1;
        }

        Console.WriteLine(
            $"Documentation checks passed: {markdownFiles.Length} Markdown files, {registry.Cases.Count} registered entries.");
        return 0;
    }

    static async Task<List<string>> VerifyCaseAsync(string root, VerificationCase item)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(item.Id) || item.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            failures.Add("id must contain only ASCII letters, digits, and hyphens");
        if (item.Scope is not ("expression" or "statement" or "function" or "program"))
            failures.Add($"unsupported measurement scope: {item.Scope}");
        if (!File.Exists(ResolveWithinRoot(root, item.Entry)))
            failures.Add($"entry does not exist: {item.Entry}");
        if (!item.Verification.Program.Contains("{{SOURCE}}", StringComparison.Ordinal))
            failures.Add("verification.program must contain {{SOURCE}}");

        CheckMetrics("baseline", item.Baseline, failures);
        CheckMetrics("golfed", item.Golfed, failures);
        if (failures.Count > 0)
            return failures;

        var scratch = Path.Combine(Path.GetTempPath(), $"caddie-verify-{item.Id}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(scratch);

        try
        {
            var baseline = await CompileAndRunAsync(scratch, "Baseline", item, item.Baseline.Source);
            var golfed = await CompileAndRunAsync(scratch, "Golfed", item, item.Golfed.Source);

            if (!baseline.Compiled)
                failures.Add($"baseline compilation failed: {OneLine(baseline.Diagnostics)}");
            if (!golfed.Compiled)
                failures.Add($"golfed compilation failed: {OneLine(golfed.Diagnostics)}");
            if (!baseline.Compiled || !golfed.Compiled)
                return failures;

            if (baseline.ExitCode != golfed.ExitCode)
                failures.Add($"exit code differs: baseline={baseline.ExitCode}, golfed={golfed.ExitCode}");
            if (!string.Equals(baseline.Stdout, golfed.Stdout, StringComparison.Ordinal))
                failures.Add($"stdout differs: baseline SHA-256={Digest(baseline.Stdout)}, golfed SHA-256={Digest(golfed.Stdout)}");
            if (!string.Equals(baseline.Stderr, golfed.Stderr, StringComparison.Ordinal))
                failures.Add($"stderr differs: baseline SHA-256={Digest(baseline.Stderr)}, golfed SHA-256={Digest(golfed.Stderr)}");
        }
        catch (Exception exception)
        {
            failures.Add($"verification execution failed: {exception.Message}");
        }
        finally
        {
            Directory.Delete(scratch, true);
        }

        return failures;
    }

    static void CheckMetrics(string label, Variant variant, List<string> failures)
    {
        var actual = SourceMetrics.From(variant.Source);
        if (actual.Characters != variant.Characters)
            failures.Add($"{label} character count: expected {variant.Characters}, measured {actual.Characters}");
        if (actual.Utf8Bytes != variant.Utf8Bytes)
            failures.Add($"{label} UTF-8 count: expected {variant.Utf8Bytes}, measured {actual.Utf8Bytes}");
    }

    static async Task<ExecutionResult> CompileAndRunAsync(
        string scratch, string variantName, VerificationCase item, string source)
    {
        var directory = Path.Combine(scratch, variantName);
        Directory.CreateDirectory(directory);
        var projectName = $"Case{variantName}";
        var projectPath = Path.Combine(directory, $"{projectName}.csproj");
        var programPath = Path.Combine(directory, "Program.cs");

        var project = $$"""
            <Project Sdk="Microsoft.NET.Sdk">
              <PropertyGroup>
                <OutputType>Exe</OutputType>
                <TargetFramework>{{item.Profile.TargetFramework}}</TargetFramework>
                <LangVersion>{{item.Profile.LanguageVersion}}</LangVersion>
                <ImplicitUsings>{{(item.Profile.ImplicitUsings ? "enable" : "disable")}}</ImplicitUsings>
                <Nullable>disable</Nullable>
                <WarningLevel>0</WarningLevel>
              </PropertyGroup>
            </Project>
            """;

        File.WriteAllText(projectPath, project, new UTF8Encoding(false));
        File.WriteAllText(
            programPath,
            item.Verification.Program.Replace("{{SOURCE}}", source, StringComparison.Ordinal),
            new UTF8Encoding(false));

        var build = await RunProcessAsync("dotnet", directory,
            "build", projectPath, "-c", "Release", "--nologo", "-v:q",
            "-p:RestoreIgnoreFailedSources=true");
        if (build.ExitCode != 0)
            return new(false, build.ExitCode, "", "", build.Stdout + build.Stderr);

        var assembly = Path.Combine(directory, "bin", "Release", item.Profile.TargetFramework, $"{projectName}.dll");
        var arguments = new List<string> { assembly };
        arguments.AddRange(item.Verification.Arguments ?? []);
        var run = await RunProcessAsync("dotnet", directory, [.. arguments]);
        return new(true, run.ExitCode, run.Stdout, run.Stderr, "");
    }

    static Registry LoadRegistry(string root, string? registryPath)
    {
        registryPath = Path.GetFullPath(registryPath ?? Path.Combine(root, "verification", "cases.json"));
        var registry = JsonSerializer.Deserialize<Registry>(
            File.ReadAllText(registryPath, new UTF8Encoding(false, true)), JsonOptions)
            ?? throw new InvalidDataException("Verification registry is empty.");

        if (registry.FormatVersion != 1)
            throw new InvalidDataException($"Unsupported registry format {registry.FormatVersion}.");
        if (registry.Cases.Count == 0)
            throw new InvalidDataException("Verification registry contains no cases.");
        if (registry.Cases.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != registry.Cases.Count)
            throw new InvalidDataException("Verification case ids must be unique.");
        return registry;
    }

    static string BuildReport(Registry registry)
    {
        var report = new StringBuilder();
        report.AppendLine("# Generated verification registry report");
        report.AppendLine();
        report.AppendLine("> Generated by `Caddie.Verify`; do not edit this file manually.");
        report.AppendLine();
        report.AppendLine("This report records exact registered source metrics. A row is behavioral evidence only after the `verify` command passes.");
        report.AppendLine();
        report.AppendLine("| Case | Scope | Profile | Baseline | Golfed | Saving | Harness |");
        report.AppendLine("|---|---|---|---:|---:|---:|---|");
        foreach (var item in registry.Cases)
        {
            var baseline = SourceMetrics.From(item.Baseline.Source);
            var golfed = SourceMetrics.From(item.Golfed.Source);
            var arguments = item.Verification.Arguments?.Count ?? 0;
            var harness = arguments == 0 ? "embedded" : $"{arguments} argument{(arguments == 1 ? "" : "s")}";
            report.AppendLine(
                $"| [{item.Id}](../{item.Entry}) | {item.Scope} | {item.Profile.LanguageVersion} / {item.Profile.TargetFramework} | " +
                $"{baseline.Utf8Bytes} B / {baseline.Characters} ch | {golfed.Utf8Bytes} B / {golfed.Characters} ch | " +
                $"{baseline.Utf8Bytes - golfed.Utf8Bytes} B / {baseline.Characters - golfed.Characters} ch | {harness} |");
        }
        return report.ToString();
    }

    static string ResolveWithinRoot(string root, string relativePath)
    {
        var resolved = Path.GetFullPath(relativePath, root);
        var prefix = root.EndsWith(Path.DirectorySeparatorChar) ? root : root + Path.DirectorySeparatorChar;
        if (!resolved.StartsWith(prefix, StringComparison.Ordinal))
            throw new InvalidDataException($"Path escapes the repository root: {relativePath}");
        return resolved;
    }

    static async Task<ProcessResult> RunProcessAsync(string fileName, string workingDirectory, params string[] arguments)
    {
        var start = new ProcessStartInfo(fileName)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };
        start.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";
        start.Environment["DOTNET_NOLOGO"] = "1";
        foreach (var argument in arguments)
            start.ArgumentList.Add(argument);

        using var process = Process.Start(start)
            ?? throw new InvalidOperationException($"Could not start {fileName}.");
        var stdout = process.StandardOutput.ReadToEndAsync();
        var stderr = process.StandardError.ReadToEndAsync();
        var completion = process.WaitForExitAsync();
        if (await Task.WhenAny(completion, Task.Delay(TimeSpan.FromSeconds(60))) != completion)
        {
            process.Kill(true);
            await completion;
            throw new TimeoutException($"{fileName} exceeded the 60-second limit.");
        }
        return new(process.ExitCode, await stdout, await stderr);
    }

    static string FindRepositoryRoot()
    {
        for (var directory = new DirectoryInfo(Directory.GetCurrentDirectory()); directory != null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "verification", "cases.json")))
                return directory.FullName;

        throw new DirectoryNotFoundException("Run from inside the CSharp Caddie repository or pass a registry path.");
    }

    static void AssertMetricSemantics()
    {
        var probe = SourceMetrics.From("A😀");
        if (probe != new SourceMetrics(2, 5))
            throw new InvalidOperationException("Source metric self-check failed.");
    }

    static string Digest(string value) => Convert.ToHexString(
        System.Security.Cryptography.SHA256.HashData(Encoding.UTF8.GetBytes(value)))[..12];

    static string OneLine(string value) => string.Join(" ", value.Split(
        ['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

    static int Usage()
    {
        Console.Error.WriteLine("Usage:");
        Console.Error.WriteLine("  dotnet run --project tools/Caddie.Verify -- measure <file>");
        Console.Error.WriteLine("  dotnet run --project tools/Caddie.Verify -- verify [registry.json]");
        Console.Error.WriteLine("  dotnet run --project tools/Caddie.Verify -- report [registry.json] [report.md]");
        Console.Error.WriteLine("  dotnet run --project tools/Caddie.Verify -- check-report [registry.json] [report.md]");
        Console.Error.WriteLine("  dotnet run --project tools/Caddie.Verify -- check-docs [registry.json]");
        return 2;
    }
}

readonly record struct SourceMetrics(int Characters, int Utf8Bytes)
{
    public static SourceMetrics From(string source) =>
        new(source.EnumerateRunes().Count(), Encoding.UTF8.GetByteCount(source));
}

sealed record Registry(int FormatVersion, List<VerificationCase> Cases);
sealed record VerificationCase(
    string Id,
    string Entry,
    string Scope,
    CompilationProfile Profile,
    Variant Baseline,
    Variant Golfed,
    Verification Verification);
sealed record CompilationProfile(string TargetFramework, string LanguageVersion, bool ImplicitUsings);
sealed record Variant(string Source, int Characters, int Utf8Bytes);
sealed record Verification(string Program, List<string>? Arguments = null);
readonly record struct ProcessResult(int ExitCode, string Stdout, string Stderr);
readonly record struct ExecutionResult(
    bool Compiled, int ExitCode, string Stdout, string Stderr, string Diagnostics);
