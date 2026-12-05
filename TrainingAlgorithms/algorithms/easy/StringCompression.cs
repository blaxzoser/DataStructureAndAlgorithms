using System;

namespace TrainingAlgorithms.algorithms.easy
{
    // ============================================================================
    // STRING COMPRESSION (base exercise)
    // ============================================================================
    // Write each group of equal neighbours as value + count.
    // If the result is not smaller (>=), return the original.
    //
    //   "aabcccccaaa" -> "a2b1c5a3"
    //   "aaa" -> "a3"
    //   "aaabbb" -> "a3b3"
    //   "aabbb" -> "a2b3"
    //   "abc" -> "abc"
    //   "aa" -> "aa"
    //   "a" -> "a"
    //   "aaAAA" -> "a2A3"
    //   "" -> ""
    //   null -> null
    //
    // Difficulty: Easy
    // Goal: Time O(n), Space O(n)
    // Expected time to solve: 15 min
    // Pattern: two pointers, same direction (group window: start / end)
    // Topic: string, StringBuilder
    // Tip 1: start = first of the group. Move end while input[end] == input[start].
    //        Append value + (end - start), then start = end.
    // Tip 2: Not smaller includes equal length: use >=. Put end < input.Length FIRST.
    // ============================================================================
    public class StringCompression
    {
        public string Compress(string input)
        {
            throw new NotImplementedException();
        }
    }
}
