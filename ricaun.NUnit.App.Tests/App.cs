namespace ricaun.NUnit.App.Tests
{
    public class App
    {
        const string AppName = "ricaun.NUnit.App.exe";
        public static string Run(string args) => Run(new[] { args });
        public static string Run(string[] args) => Run(args, out _);
        public static string Run(string args, out int exitCode) => Run(new[] { args }, out exitCode);
        public static string Run(string[] args, out int exitCode)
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