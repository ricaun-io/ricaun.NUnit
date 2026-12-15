using NUnit.Framework;

namespace ricaun.NUnit.App.Tests
{
    public class Tests
    {
        #region Folder and File Paths
        private static string Folder => Path.GetDirectoryName(typeof(Tests).Assembly.Location);
        public static IEnumerable<string> GetSamples() => GetDllFilesInFolder("Samples");
        public static string GetSamplePath(string fileName) => GetDllFilesPath(fileName, "Samples");
        public static IEnumerable<string> GetRevit() => GetDllFilesInFolder("Revit");
        public static string GetRevitPath(string fileName) => GetDllFilesPath(fileName, "Revit");
        private static IEnumerable<string> GetDllFilesInFolder(string folderName)
        {
            var folder = Path.Combine(Folder, folderName);
            var files = Directory.GetFiles(folder, "*.dll", SearchOption.AllDirectories);
            if (files.Length == 0)
            {
                return new[] { "No files found in the folder." };
            }
            return files.Select(e => Path.GetFileName(e));
        }
        private static string GetDllFilesPath(string fileName, string folderName)
        {
            var folder = Path.Combine(Folder, folderName);
            var file = Directory.GetFiles(folder, fileName, SearchOption.AllDirectories).FirstOrDefault();
            if (file == null)
            {
                throw new FileNotFoundException($"The sample file '{fileName}' was not found in the {folderName} folder.");
            }
            return file;
        }
        #endregion

        [TestCaseSource(nameof(GetSamples))]
        public void RunAppSample(string sample)
        {
            var samplePath = GetSamplePath(sample);

            var expectedExitCode = sample.Contains("Fail") ? -1 : 0;

            var result = App.Run(samplePath, out var exitCode);
            Console.WriteLine(result);
            Assert.AreEqual(expectedExitCode, exitCode);
        }

        [TestCaseSource(nameof(GetRevit))]
        public void RunAppRevit(string revit)
        {
            var revitPath = GetRevitPath(revit);
            var result = RunAppRevit(revitPath, null, out var exitCode);
        }

        [TestCaseSource(nameof(GetRevit))]
        public void RunAppRevit_BR(string revit)
        {
            var revitPath = GetRevitPath(revit);
            var result = RunAppRevit(revitPath, "pt-BR", out var exitCode);
        }

        [TestCaseSource(nameof(GetRevit))]
        public void RunAppRevit_ES(string revit)
        {
            var revitPath = GetRevitPath(revit);
            var result = RunAppRevit(revitPath, "es-ES", out var exitCode);
        }

        private string RunAppRevit(string revitPath, string culture, out int exitCode)
        {
#if NET
            var directoryResolver = @"C:\Program Files\Autodesk\Revit 2025";
#else
            var directoryResolver = @"C:\Program Files\Autodesk\Revit 2024";
#endif
            if (!Directory.Exists(directoryResolver))
            {
                Assert.Ignore($"The directory '{directoryResolver}' does not exist. Skipping the test.");
            }

            var runTests = false;
            var result = App.Run(new[] { revitPath }, culture, directoryResolver, runTests, out exitCode);
            Console.WriteLine(result);
            Assert.AreEqual(0, exitCode);
            return result;
        }
    }
}