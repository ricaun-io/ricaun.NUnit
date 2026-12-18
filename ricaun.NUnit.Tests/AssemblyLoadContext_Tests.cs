#if NET
using NUnit.Framework;
using ricaun.NUnit.Tests.Utils;
using System;
using System.IO;
using System.Linq;
using System.Runtime.Loader;

namespace ricaun.NUnit.Tests;

public class AssemblyLoadContext_Tests
{
    [Test]
    public void AssemblyLoadContext_IsCollectible_Should_Succeed()
    {
        var samplePath = GenerateAssemblyUtils.CreateSample(out var libPath);

        new AssemblyLoadContext("plugin", isCollectible: true)
            .LoadFromAssemblyPath(libPath);

        var result = TestEngine.TestAssembly(samplePath);
        Console.WriteLine(result);
        foreach (var test in result.Tests.SelectMany(t => t.Tests))
            Console.WriteLine($"{test.Name}: Success={test.Success} {test.Message}");

        Assert.True(result.Success);
    }

    public static void Show()
    {
        foreach (var context in AssemblyLoadContext.All)
        {
            Console.WriteLine($"Context: {context}");
            foreach (var assembly in context.Assemblies.OrderBy(e => e.ToString()))
            {
                if (Path.GetDirectoryName(assembly.Location) != Path.GetDirectoryName(typeof(object).Assembly.Location))
                    Console.WriteLine($" Assembly: {assembly}");
            }
        }
        Console.WriteLine("--------------");
    }
}
#endif