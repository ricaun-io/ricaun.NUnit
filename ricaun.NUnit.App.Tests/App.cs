namespace ricaun.NUnit.App.Tests
{
    public class App
    {
        const string AppName = "ricaun.NUnit.App.exe";
        public static string Run(string args) => Run(args, out var exitCode);
        public static string Run(string args, out int exitCode) => Run(new[] { args }, null, null, true, out exitCode);
        public static string Run(string[] args, string culture, string directoryResolver, bool runTests, out int exitCode)
        {
            var assembly = typeof(App).Assembly;
            var appFile = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(assembly.Location), AppName);
            if (!System.IO.File.Exists(appFile))
            {
                throw new System.IO.FileNotFoundException($"The application file '{AppName}' was not found in the output directory.");
            }
            var process = new System.Diagnostics.Process();
            process.StartInfo.FileName = appFile;
            process.StartInfo.Arguments = string.Join(" ", args);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;

            process.StartInfo.EnvironmentVariables["RICAUN_DEFAULT_CULTURE"] = culture;
            process.StartInfo.EnvironmentVariables["RICAUN_DIRECTORY_RESOLVER"] = directoryResolver;
            process.StartInfo.EnvironmentVariables["RICAUN_RUN_TESTS"] = runTests ? "1" : null;

            process.Start();
            process.WaitForExit(1000);

            var output = process.StandardOutput.ReadToEnd();
            var error = process.StandardError.ReadToEnd();
            exitCode = process.ExitCode;
            var message = $"Exit Code: {exitCode}\nOutput:\n{output}\nError:\n{error}";
            return message;
        }
    }
}