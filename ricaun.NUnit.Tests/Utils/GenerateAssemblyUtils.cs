#if NET
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Loader;

namespace ricaun.NUnit.Tests.Utils;

public class GenerateAssemblyUtils
{
    public static string Sample => """
                                   using NUnit.Framework;
                                   public class Tests
                                   {
                                       [Test]
                                       public void Hello() => Assert.AreEqual("Hello, Ada", Lib.Hello("Ada"));
                                   }
                                   """;

    public static string Lib => """
                                public class Lib
                                {
                                    public static string Hello(string name) => $"Hello, {name}";
                                }
                                """;

    /// <summary>
    /// Generate Sample with Lib reference.
    /// </summary>
    /// <param name="libPath">The output path of the generated Lib assembly.</param>
    /// <returns>The output path of the generated Sample assembly.</returns>
    public static string CreateSample(out string libPath)
    {
        libPath = Create(Lib, "Lib");
        return Create(Sample, "Sample", libPath);
    }

    public static string Create(string source, string assemblyName = null, string referenceFilePath = null)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);

        var references = AssemblyLoadContext.Default.Assemblies
            .Where(x => !x.IsDynamic && !string.IsNullOrEmpty(x.Location))
            .Select(x => MetadataReference.CreateFromFile(x.Location))
            .ToList();

        if (!string.IsNullOrEmpty(referenceFilePath))
        {
            if (File.Exists(referenceFilePath))
                references.Add(MetadataReference.CreateFromFile(referenceFilePath));
        }

        if (string.IsNullOrEmpty(assemblyName))
            assemblyName = $"TestAssembly.{Guid.NewGuid()}";

        var compilation = CSharpCompilation.Create(
            assemblyName,
            new[] { syntaxTree },
            references.ToArray(),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var directory = Path.GetDirectoryName(typeof(GenerateAssemblyUtils).Assembly.Location);

        directory = Path.Combine(directory, "GeneratedAssemblies");
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        var fileName = $"{assemblyName}.dll";
        var filePath = Path.Combine(directory, fileName);
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            var result = compilation.Emit(stream);

            if (!result.Success)
            {
                var errors = string.Join(
                    Environment.NewLine,
                    result.Diagnostics.Where(x => x.Severity == DiagnosticSeverity.Error));

                throw new InvalidOperationException(errors);
            }
        }

        return filePath;
    }


}
#endif