using ricaun.NUnit;
using System.Globalization;

public static class Program
{
    public static void Main(string[] args)
    {
        var culture = CultureInfo.InvariantCulture;
        var cultureName = Environment.GetEnvironmentVariable("RICAUN_DEFAULT_CULTURE");
        try
        {
            culture = CultureInfo.GetCultureInfo(cultureName);
        }
        catch { }
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;

        var directoryResolver = Environment.GetEnvironmentVariable("RICAUN_DIRECTORY_RESOLVER");



        TestEngine.Initialize(out var message);
        Console.WriteLine(message);
        Console.WriteLine("--------------");
        if (!string.IsNullOrEmpty(culture.Name))
        {
            Console.WriteLine($"Current Culture: {culture.Name}");
            Console.WriteLine("--------------");
        }
        if (!string.IsNullOrEmpty(directoryResolver))
        {
            Console.WriteLine($"Directory Resolver: {directoryResolver}");
            Console.WriteLine("--------------");
        }
        Context.Show();

        if (args.Length == 0)
        {
            Console.WriteLine("Please provide the assembly file path.");
            return;
        }
        var file = args[0];

        var testNames = TestEngine.GetTestFullNames(file, directoryResolver);
        Console.WriteLine($"Found {testNames.Length} tests:");
        if (testNames.Length < 10)
        {
            Console.WriteLine("--------------");
            //Console.WriteLine(string.Join(" ", testNames));
            foreach (var testName in testNames)
            {
                Console.WriteLine(testName);
            }
        }
        Console.WriteLine("--------------");
        if (TestEngine.Exceptions.Any())
        {
            foreach (var exception in TestEngine.Exceptions)
            {
                Console.WriteLine(exception);
            }
            Console.WriteLine("--------------");
        }

        Context.Show();

        var runTests = Environment.GetEnvironmentVariable("RICAUN_RUN_TESTS");
        if (string.IsNullOrEmpty(runTests))
        {
            Console.WriteLine("--------------");
            Console.WriteLine("Skipping test execution.");
            return;
        }

        var testStopwatch = System.Diagnostics.Stopwatch.StartNew();

        if (testNames.Length > 1)
        {
            //TestEngineFilter.Add(testNames[0]);
            TestEngineFilter.Add("*.Test1");
            for (int i = 0; i < 1000; i++)
            {
                TestEngineFilter.Add(Guid.NewGuid().ToString());
            }
        }

        var textResult = string.Empty;
        TestEngine.Result = new TestModelResult((test) =>
        {
            textResult += $"Execute: {testStopwatch.Elapsed} \t{test.FullName}";
            textResult += Environment.NewLine;
        });

        var testAssembly = TestEngine.TestAssembly(file);
        Console.WriteLine(testAssembly);
        Console.WriteLine("--------------");
        if (TestEngine.Exceptions.Any())
        {
            foreach (var exception in TestEngine.Exceptions)
            {
                Console.WriteLine(exception);
            }
            Console.WriteLine("--------------");
            Environment.Exit(-1);
        }

        Console.Write(textResult);
        Console.WriteLine($"Execute Total: {testStopwatch.Elapsed}");

        Context.Show();

        if (testAssembly.TestCount == 0)
        {
            Console.WriteLine("No tests found.");
            Environment.Exit(-1);
        }

        if (!testAssembly.Success)
        {
            Console.WriteLine("Test failed.");
            Environment.Exit(-1);
        }
    }
}