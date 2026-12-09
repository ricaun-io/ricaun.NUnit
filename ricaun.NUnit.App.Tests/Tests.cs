using NUnit.Framework;

namespace ricaun.NUnit.App.Tests
{
    public class Tests
    {
        private static string Folder => Path.GetDirectoryName(typeof(Tests).Assembly.Location);
        public static IEnumerable<string> GetSamples()
        {
            var folder = Path.Combine(Folder, "Samples");
            var files = Directory.GetFiles(folder, "*.dll", SearchOption.AllDirectories);
            if (files.Length == 0)
            {
                return new[] { "No files found in the folder." };
            }
            return files.Select(e => Path.GetFileName(e));
        }
        public static string GetSamplePath(string sample)
        {
            var folder = Path.Combine(Folder, "Samples");
            var file = Directory.GetFiles(folder, sample, SearchOption.AllDirectories).FirstOrDefault();
            if (file == null)
            {
                throw new FileNotFoundException($"The sample file '{sample}' was not found in the Samples folder.");
            }
            return file;
        }

        [TestCaseSource(nameof(GetSamples))]
        public void RunAppSample(string sample)
        {
            var samplePath = GetSamplePath(sample);

            var expectedExitCode = sample.Contains("Fail") ? -1 : 0;

            var result = App.Run(new[] { samplePath }, out var exitCode);
            Console.WriteLine(result);
            Assert.AreEqual(expectedExitCode, exitCode);
        }
    }
}