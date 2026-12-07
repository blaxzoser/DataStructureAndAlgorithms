using System;
using System.Text;

namespace TrainingAlgorithms.algorithms.easy
{
    // ============================================================================
    // COMPRESS CHARS (rep 1 of StringCompression)
    // ============================================================================
    // Same skeleton as StringCompression.Compress, line for line.
    //
    //   THE ONE CHANGE:  string  ->  char[]
    //
    // Group equal NEIGHBOURS as value + count. If the result is not smaller
    // (>=) than the original text, return the original text.
    // Original text = string.Concat(input), the values glued together.
    //
    //   ['a', 'a', 'b', 'c', 'c', 'c', 'c', 'c', 'a', 'a', 'a'] -> "a2b1c5a3"
    //   ['a', 'a', 'a'] -> "a3"
    //   ['a', 'a', 'a', 'b', 'b', 'b'] -> "a3b3"
    //   ['a', 'a', 'b', 'b', 'b'] -> "a2b3"
    //   ['a', 'b', 'c'] -> "abc"
    //   ['a', 'a'] -> "aa"
    //   ['a'] -> "a"
    //   ['a', 'a', 'A', 'A', 'A'] -> "a2A3"
    //   [] -> ""
    //   null -> null
    //
    // Difficulty: Easy (rep)
    // Goal: Time O(n), Space O(n)
    // Expected time to solve: 15 min
    // Pattern: two pointers, same direction (group window: start / end)
    // Topic: char[], StringBuilder
    // Tip 1: start = first of the group. Move end while input[end] == input[start].
    //        Append value + (end - start), then start = end.
    // Tip 2: Return new string(chars) style text, never input.ToString() (gives System.Char[]).
    // ============================================================================
    public class CompressChars
    {
        public string Compress(char[] input)
        {

            if (input == null) return null;

            StringBuilder sb = new StringBuilder();
            int left = 0;

            while (left < input.Length)
            {
                char letter = input[left];      // the letter of this group
                int counter = 0;                // new group, start from 0
                int right = left;

                // while there are letters AND it is still the same letter
                while (right < input.Length && input[right] == letter)
                {
                    counter++;                  // count it
                    right++;                    // look at the next one
                }

                sb.Append($"{letter}{counter}");
                left = right;                   // the next group starts here
            }

            string original = string.Concat(input);
            string compressed = sb.ToString();

            if (compressed.Length >= original.Length)
                return original;

            return compressed;
        }
    }
}
