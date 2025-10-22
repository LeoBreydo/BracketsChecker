using System;
using System.Linq;

namespace PalindromeChecker
{
    /// <summary>
    /// Provides methods for checking if strings are palindromes.
    /// </summary>
    public static class PalindromeChecker
    {
        /// <summary>
        /// Checks if a string is a palindrome (case-sensitive, includes all characters).
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if the string is a palindrome, false otherwise</returns>
        public static bool IsPalindrome(string input)
        {
            if (string.IsNullOrEmpty(input))
                return true; // Empty string is considered a palindrome

            int left = 0;
            int right = input.Length - 1;

            while (left < right)
            {
                if (input[left] != input[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }

        /// <summary>
        /// Checks if a string is a palindrome with options for case sensitivity and alphanumeric filtering.
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <param name="ignoreCase">Whether to ignore case differences</param>
        /// <param name="alphanumericOnly">Whether to consider only alphanumeric characters</param>
        /// <returns>True if the string is a palindrome, false otherwise</returns>
        public static bool IsPalindrome(string input, bool ignoreCase, bool alphanumericOnly)
        {
            if (string.IsNullOrEmpty(input))
                return true;

            string processed = input;

            // Apply case insensitivity if requested
            if (ignoreCase)
                processed = processed.ToLower();

            // Filter to alphanumeric only if requested
            if (alphanumericOnly)
                processed = new string(processed.Where(char.IsLetterOrDigit).ToArray());

            return IsPalindrome(processed);
        }

        /// <summary>
        /// Checks if a string is a palindrome, ignoring case.
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if the string is a palindrome (case-insensitive), false otherwise</returns>
        public static bool IsPalindromeIgnoreCase(string input)
        {
            return IsPalindrome(input, ignoreCase: true, alphanumericOnly: false);
        }

        /// <summary>
        /// Checks if a string is a palindrome, considering only alphanumeric characters and ignoring case.
        /// Useful for phrases like "A man, a plan, a canal: Panama".
        /// </summary>
        /// <param name="input">The string to check</param>
        /// <returns>True if the string is a palindrome, false otherwise</returns>
        public static bool IsPalindromeAlphanumeric(string input)
        {
            return IsPalindrome(input, ignoreCase: true, alphanumericOnly: true);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Palindrome Checker Demo ===\n");

            // Test cases for basic palindrome checking
            Console.WriteLine("Basic Palindrome Checks (case-sensitive):");
            TestPalindrome("racecar", PalindromeChecker.IsPalindrome);
            TestPalindrome("hello", PalindromeChecker.IsPalindrome);
            TestPalindrome("madam", PalindromeChecker.IsPalindrome);
            TestPalindrome("", PalindromeChecker.IsPalindrome);
            TestPalindrome("a", PalindromeChecker.IsPalindrome);
            TestPalindrome("ab", PalindromeChecker.IsPalindrome);
            TestPalindrome("aba", PalindromeChecker.IsPalindrome);

            Console.WriteLine("\nCase-Insensitive Checks:");
            TestPalindrome("RaceCar", PalindromeChecker.IsPalindromeIgnoreCase);
            TestPalindrome("Madam", PalindromeChecker.IsPalindromeIgnoreCase);
            TestPalindrome("Hello", PalindromeChecker.IsPalindromeIgnoreCase);

            Console.WriteLine("\nAlphanumeric Only Checks (phrases):");
            TestPalindrome("A man, a plan, a canal: Panama", PalindromeChecker.IsPalindromeAlphanumeric);
            TestPalindrome("race a car", PalindromeChecker.IsPalindromeAlphanumeric);
            TestPalindrome("Was it a car or a cat I saw?", PalindromeChecker.IsPalindromeAlphanumeric);
            TestPalindrome("No 'x' in Nixon", PalindromeChecker.IsPalindromeAlphanumeric);

            Console.WriteLine("\n=== Demo Complete ===");
        }

        static void TestPalindrome(string input, Func<string, bool> checker)
        {
            bool result = checker(input);
            Console.WriteLine($"  \"{input}\" => {result}");
        }
    }
}
