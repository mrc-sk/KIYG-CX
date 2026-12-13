using System.Text;

namespace KIYG_CX
{
    internal static class StartupDiagnostics
    {
        private static readonly (string Language, string[] Commands)[] LanguageCommands =
        {
            ("Python", new[] { "python.exe", "python3.exe", "py.exe" }),
            ("Java", new[] { "java.exe", "javac.exe" }),
            ("JavaScript / Node.js", new[] { "node.exe" }),
            ("TypeScript", new[] { "tsc.exe", "tsc.cmd" }),
            ("C# / .NET", new[] { "dotnet.exe" }),
            ("C / C++", new[] { "cl.exe", "gcc.exe", "clang.exe", "g++.exe" }),
            ("Go", new[] { "go.exe" }),
            ("Rust", new[] { "rustc.exe", "cargo.exe" }),
            ("PHP", new[] { "php.exe" }),
            ("Ruby", new[] { "ruby.exe" }),
            ("Perl", new[] { "perl.exe" }),
            ("R", new[] { "R.exe" }),
            ("Swift", new[] { "swift.exe" }),
            ("Kotlin", new[] { "kotlinc.bat", "kotlinc.exe" }),
            ("Scala", new[] { "scala.bat", "scala.exe" }),
            ("Dart", new[] { "dart.exe" }),
            ("Lua", new[] { "lua.exe" }),
            ("Haskell", new[] { "ghc.exe" }),
            ("Elixir", new[] { "elixir.bat", "elixir.exe" }),
            ("Erlang", new[] { "erl.exe" }),
            ("PowerShell", new[] { "pwsh.exe", "powershell.exe" })
        };

        public static int LanguageCount => LanguageCommands.Length;

        public static bool HasConfigurationFile()
        {
            string applicationDirectory = AppContext.BaseDirectory;
            return Directory.EnumerateFiles(applicationDirectory, "*", SearchOption.TopDirectoryOnly)
                .Any(path => path.EndsWith(".Jsonz", StringComparison.OrdinalIgnoreCase));
        }

        public static void WriteStartupLog(bool hasConfigurationFile)
        {
            string[] pathDirectories = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
                .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
                .Select(path => path.Trim().Trim('"'))
                .Where(path => path.Length > 0)
                .ToArray();

            var log = new StringBuilder();
            log.AppendLine($"[{DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss zzz}] Startup runtime check");
            log.AppendLine($"Application directory: {AppContext.BaseDirectory}");
            log.AppendLine($".Jsonz configuration: {(hasConfigurationFile ? "found" : "not found")}");

            foreach (var (language, commands) in LanguageCommands)
            {
                string? executable = pathDirectories
                    .SelectMany(directory => commands.Select(command => Path.Combine(directory, command)))
                    .FirstOrDefault(File.Exists);

                log.AppendLine(executable is null
                    ? $"{language}: not found on PATH"
                    : $"{language}: found ({executable})");
            }

            string logDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "KIYG-CX",
                "logs");
            Directory.CreateDirectory(logDirectory);
            File.AppendAllText(Path.Combine(logDirectory, "startup.log"), log.ToString(), Encoding.UTF8);
        }
    }
}
