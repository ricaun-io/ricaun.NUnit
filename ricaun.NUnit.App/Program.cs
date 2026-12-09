using ricaun.NUnit;

public static class Program
{
    public static void Main(string[] args)
    {
        TestEngine.Initialize(out var message);
        Console.WriteLine(message);
        Console.WriteLine("--------------");
        Context.Show();

        if (args.Length == 0)
        {
            Console.WriteLine("Please provide the assembly file path.");
            return;
        }
        var file = args[0];

        var testNames = TestEngine.GetTestFullNames(file);
        Console.WriteLine($"Found {testNames.Length} tests:");
        //Console.WriteLine("--------------");
        //Console.WriteLine(string.Join(" ", testNames));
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
    }
}