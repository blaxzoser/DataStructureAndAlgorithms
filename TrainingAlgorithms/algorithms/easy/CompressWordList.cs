using System;
using System.Collections.Generic;
using System.Text;

namespace TrainingAlgorithms.algorithms.easy
{
    // ============================================================================
    // COMPRESS WORDLIST (rep 4 of StringCompression)
    // ============================================================================
    // Same skeleton as StringCompression.Compress, line for line.
    //
    //   THE ONE CHANGE:  string  ->  List<string> (.Count)
    //
    // Group equal NEIGHBOURS as value + count. If the result is not smaller
    // (>=) than the original text, return the original text.
    // Original text = string.Concat(input), the values glued together.
    //
    //   ["go", "go", "up", "no", "no", "no", "no", "no", "go", "go", "go"] -> "go2up1no5go3"
    //   ["go", "go", "go"] -> "go3"
    //   ["go", "go", "go", "up", "up", "up"] -> "go3up3"
    //   ["go", "go", "up", "up", "up"] -> "go2up3"
    //   ["go", "up", "no"] -> "goupno"
    //   ["go", "go"] -> "go2"
    //   ["go"] -> "go"
    //   ["go", "go", "GO", "GO", "GO"] -> "go2GO3"
    //   [] -> ""
    //   null -> null
    //
    // Difficulty: Easy (rep)
    // Goal: Time O(n), Space O(n)
    // Expected time to solve: 15 min
    // Pattern: two pointers, same direction (group window: start / end)
    // Topic: List<string>, StringBuilder
    // Tip 1: start = first of the group. Move end while input[end] == input[start].
    //        Append value + (end - start), then start = end.
    // Tip 2: Compare with the length of the glued text, not with input.Count.
    // ============================================================================
    public class CompressWordList
    {
        public string Compress(List<string> input)
        {
            if (input == null)
                return null;

            if(input.Count == 0) 
                return string.Empty;


            int left = 0;
            var right = 0;
            int counter = 0;
            StringBuilder compress = new StringBuilder();

            while (left < input.Count) { 

                var selectGroup = input[left];
                counter = 0;
                
                while (right < input.Count && selectGroup == input[right]) {
                    right++;
                    counter++;
                }

                var newFormat = $"{selectGroup}{counter}";
                compress.Append(newFormat);
                left = right;
            }

            string original = string.Concat(input);
            string compressed = compress.ToString();

            if (compressed.Length >= original.Length)
                return original;


            return compress.ToString();
        }
    }
}
