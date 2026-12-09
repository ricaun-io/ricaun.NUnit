using ricaun.NUnit.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ricaun.NUnit
{
    /// <summary>
    /// TestEngineFilter
    /// </summary>
    public static class TestEngineFilter
    {
        /// <summary>
        /// CancellationToken TimeOut for Task Tests (default: 1 Minute)
        /// </summary>
        public static TimeSpan CancellationTokenTimeOut { get; set; } =
#if DEBUG
            TimeSpan.FromSeconds(1);
#else
            TimeSpan.FromMinutes(1);
#endif
        /// <summary>
        /// TestNames
        /// </summary>
        internal static List<string> TestNames { get; private set; } = new List<string>();

        /// <summary>
        /// Wildcards
        /// </summary>
        internal static List<string> Wildcards { get; private set; } = new List<string>();

        /// <summary>
        /// ExplicitEnabled (default: false)
        /// </summary>
        public static bool ExplicitEnabled { get; set; } = false;

        /// <summary>
        /// Gets all filter names.
        /// </summary>
        /// <remarks>The returned array preserves the source sequence order.</remarks>
        /// <returns>An array containing the test names followed by the wildcard names.</returns>
        public static string[] GetNames()
        {
            return TestNames.Concat(Wildcards).ToArray();
        }

        /// <summary>
        /// Add Test <paramref name="names"/> and enable <see cref="ExplicitEnabled"/>
        /// </summary>
        /// <param name="names"></param>
        public static void AddRange(string[] names)
        {
            foreach (var name in names)
            {
                Add(name);
            }
        }

        /// <summary>
        /// Add Test <paramref name="name"/> and enable <see cref="ExplicitEnabled"/>
        /// </summary>
        /// <param name="name"></param>
        public static void Add(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            ExplicitEnabled = true;
            HasNames.Clear();

            if (WildcardPattern.IsWildcard(name))
                Wildcards.Add(name);
            else
                TestNames.Add(name);
        }
        /// <summary>
        /// Reset and disable <see cref="ExplicitEnabled"/>
        /// </summary>
        public static void Reset()
        {
            HasNames.Clear();
            TestNames.Clear();
            Wildcards.Clear();
            ExplicitEnabled = false;
        }

        /// <summary>
        /// HasName
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static bool HasName(string name)
        {
            if (string.IsNullOrEmpty(name)) 
                return false;

            if (TestNames.Count == 0 && Wildcards.Count == 0)
                return true;

            if (HasNames.TryGetValue(name, out var match))
            {
                return match;
            }

            var result = TestNames.Contains(name) || Wildcards.Any(e => WildcardPattern.Match(e, name));
            HasNames[name] = result;
            return result;
        }

        static Dictionary<string, bool> HasNames = new Dictionary<string, bool>();
    }
}
