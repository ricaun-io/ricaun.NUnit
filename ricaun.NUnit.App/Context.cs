#if NET
using System.Runtime.Loader;
#endif

public static class Context
{
    public static void Show()
    {
#if NET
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
#endif
    }
}