using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ricaun.NUnit.Services
{
    /// <summary>
    /// WildcardPattern
    /// <code>https://stackoverflow.com/questions/30299671/matching-strings-with-wildcard</code>
    /// </summary>
    internal class WildcardPattern
    {
        private readonly string _expression;
        private readonly Regex _regex;

        /// <summary>
        /// WildcardPattern
        /// </summary>
        /// <param name="pattern"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public WildcardPattern(string pattern)
        {
            if (string.IsNullOrEmpty(pattern)) throw new ArgumentNullException(nameof(pattern));

            _expression = "^" + Regex.Escape(pattern)
                .Replace("\\\\\\?", "??").Replace("\\?", ".").Replace("??", "\\?")
                .Replace("\\\\\\*", "**").Replace("\\*", ".*").Replace("**", "\\*") + "$";
            _regex = new Regex(_expression, RegexOptions.Compiled);
        }

        /// <summary>
        /// IsMatch
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool IsMatch(string value)
        {
            return _regex.IsMatch(value);
        }

        /// <summary>
        /// Match
        /// </summary>
        /// <param name="pattern"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool Match(string pattern, string value)
        {
            //return new WildcardPattern(pattern).IsMatch(value);
            if (WildcardPatterns.TryGetValue(pattern, out var wildcardPattern))
                return wildcardPattern.IsMatch(value);

            wildcardPattern = new WildcardPattern(pattern);
            WildcardPatterns[pattern] = wildcardPattern;
            return wildcardPattern.IsMatch(value);
        }

        /// <summary>
        /// Check if the pattern contains wildcard characters (* or ?)
        /// </summary>
        /// <param name="pattern">The pattern to check for wildcard characters.</param>
        /// <returns>True if the pattern contains wildcard characters, otherwise false.</returns>
        public static bool IsWildcard(string pattern)
        {
            return pattern.Contains("*") || pattern.Contains("?");
        }

        static Dictionary<string, WildcardPattern> WildcardPatterns = new Dictionary<string, WildcardPattern>();
    }
}
