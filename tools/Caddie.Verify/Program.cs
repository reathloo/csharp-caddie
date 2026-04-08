using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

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
        registryPath ??= Path.Combine(root, "verification", "cases.json");
        registryPath = Path.GetFullPath(registryPath);

        var registry = JsonSerializer.Deserialize<Registry>(
            File.ReadAllText(registryPath, new UTF8Encoding(false, true)), JsonOptions)
            ?? throw new InvalidDataException("Verification registry is empty.");

        if (registry.FormatVersion != 1)
            throw new InvalidDataException($"Unsupported registry format {registry.FormatVersion}.");
        if (registry.Cases.Count == 0)
            throw new InvalidDataException("Verification registry contains no cases.");
        if (registry.Cases.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != registry.Cases.Count)
            throw new InvalidDataException("Verification case ids must be unique.");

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

    static async Task<List<string>> VerifyCaseAsync(string root, VerificationCase item)
    {
        var failures = new List<string>();

        if (string.IsNullOrWhiteSpace(item.Id) || item.Id.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
            failures.Add("id must contain only ASCII letters, digits, and hyphens");
        if (item.Scope is not ("expression" or "statement" or "function" or "program"))
            failures.Add($"unsupported measurement scope: {item.Scope}");
        if (!File.Exists(Path.Combine(root, item.Entry)))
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
        var run = await RunProcessAsync("dotnet", directory, assembly);
        return new(true, run.ExitCode, run.Stdout, run.Stderr, "");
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
sealed record Verification(string Program);
readonly record struct ProcessResult(int ExitCode, string Stdout, string Stderr);
readonly record struct ExecutionResult(
    bool Compiled, int ExitCode, string Stdout, string Stderr, string Diagnostics);
