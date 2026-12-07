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
        Console.WriteLine("--------------");
        foreach (var testName in testNames)
        {
            Console.WriteLine(testName);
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

        Context.Show();

        if (testAssembly.TestCount == 0)
        {
            Console.WriteLine("No tests found.");
            Environment.Exit(-1);
        }
    }
}