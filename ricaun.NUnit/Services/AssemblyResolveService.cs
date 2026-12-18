using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;

namespace ricaun.NUnit.Services
{
    /// <summary>
    /// AssemblyResolveService
    /// </summary>
    internal class AssemblyResolveService : IDisposable
    {
        private readonly string directory;
        private readonly bool includeSubDirectories;

        /// <summary>
        /// AssemblyResolveService
        /// </summary>
        /// <param name="directory">Directory to find the Assembly to be loaded.</param>
        /// <param name="includeSubDirectories">Include in the Search in subdirectories.</param>
        public AssemblyResolveService(string directory, bool includeSubDirectories = false)
        {
            this.directory = directory;
            this.includeSubDirectories = includeSubDirectories;
            AppDomain.CurrentDomain.AssemblyResolve += CurrentDomain_AssemblyResolve;
        }

        private Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
        {
            var requestedAssemblyName = new AssemblyName(args.Name);

            Debug.WriteLine($"AssemblyResolve: [Resolve] {requestedAssemblyName}");

            Assembly assembly = ReadExistingAssembly(requestedAssemblyName);

            var requestCultureAssembly = !string.IsNullOrEmpty(requestedAssemblyName.CultureName);
            if (assembly is null && requestCultureAssembly)
                return LoadAssemblyWithCulture(requestedAssemblyName);

            if (assembly is null)
                assembly = LoadAssemblyWithPattern(requestedAssemblyName, requestedAssemblyName.Name);

            if (assembly is null)
                assembly = LoadAssemblyWithPattern(requestedAssemblyName);

            return assembly;
        }

        private Assembly LoadAssemblyWithCulture(AssemblyName name)
        {
            if (string.IsNullOrWhiteSpace(directory))
                return null;

            if (!Directory.Exists(directory))
                return null;

            var directoryCulture = Path.Combine(directory, name.CultureName);
            if (Directory.Exists(directoryCulture))
            {
                var file = Path.Combine(directoryCulture, $"{name.Name}.dll");
                if (File.Exists(file))
                {
                    Debug.WriteLine($"AssemblyResolve: [Load] {name} from {file}");
                    return Assembly.LoadFile(file);
                }
            }
            return null;
        }

        private Assembly LoadAssemblyWithPattern(AssemblyName name, string pattern = "*")
        {
            if (string.IsNullOrWhiteSpace(directory))
                return null;

            if (!Directory.Exists(directory))
                return null;

            var searchOption = includeSubDirectories ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            foreach (var assemblyFile in Directory.GetFiles(directory, $"{pattern}.dll", searchOption))
            {
                try
                {
                    var assemblyName = AssemblyName.GetAssemblyName(assemblyFile);
                    if (IsNameAndCultureEquals(assemblyName, name))
                    {
                        Debug.WriteLine($"AssemblyResolve: [Load] {assemblyName}");
                        return Assembly.LoadFile(assemblyFile);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"AssemblyResolve: [Load Exception] {ex}");
                }
            }
            return null;
        }

        private Assembly ReadExistingAssembly(AssemblyName name)
        {
            var currentDomain = AppDomain.CurrentDomain;
            var assemblies = currentDomain.GetAssemblies();
            foreach (var assembly in assemblies)
            {
                var assemblyName = assembly.GetName();
                if (IsNameAndCultureEquals(assemblyName, name))
                {
#if NET
                    var assemblyLoadContext = System.Runtime.Loader.AssemblyLoadContext.GetLoadContext(assembly);
                    var isIndividualAssemblyLoadContext = "System.Runtime.Loader.IndividualAssemblyLoadContext" == assemblyLoadContext.GetType().FullName;
                    var isDefaultAssemblyLoadContext = assemblyLoadContext == System.Runtime.Loader.AssemblyLoadContext.Default;
                    if (!isDefaultAssemblyLoadContext && !isIndividualAssemblyLoadContext)
                    {
                        Debug.WriteLine("Assembly Context is not valid '{0}'", assemblyLoadContext);
                        continue;
                    }
#endif
                    Debug.WriteLine($"AssemblyResolve: [Loaded] {assemblyName}");
                    return assembly;
                }
            }
            return null;
        }

        private bool IsNameAndCultureEquals(AssemblyName currentName, AssemblyName assemblyName)
        {
            return (string.Equals(currentName.Name, assemblyName.Name, StringComparison.InvariantCultureIgnoreCase) &&
                    string.Equals(CultureToString(currentName.CultureInfo), CultureToString(assemblyName.CultureInfo), StringComparison.InvariantCultureIgnoreCase));
        }

        private string CultureToString(CultureInfo culture)
        {
            if (culture == null) return string.Empty;
            return culture.Name;
        }

        /// <summary>
        /// Dispose
        /// </summary>
        public void Dispose()
        {
            AppDomain.CurrentDomain.AssemblyResolve -= CurrentDomain_AssemblyResolve;
        }
    }

}
