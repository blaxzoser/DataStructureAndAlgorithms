using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.easy
{
    // ============================================================================
    // COMPRESS NUMBERLIST (rep 3 of StringCompression)
    // ============================================================================
    // Same skeleton as StringCompression.Compress, line for line.
    //
    //   THE ONE CHANGE:  string  ->  List<int> (.Count)
    //
    // Group equal NEIGHBOURS as value + count. If the result is not smaller
    // (>=) than the original text, return the original text.
    // Original text = string.Concat(input), the values glued together.
    //
    //   [7, 7, 4, 9, 9, 9, 9, 9, 7, 7, 7] -> "72419573"
    //   [7, 7, 7] -> "73"
    //   [7, 7, 7, 4, 4, 4] -> "7343"
    //   [7, 7, 4, 4, 4] -> "7243"
    //   [7, 4, 9] -> "749"
    //   [7, 7] -> "77"
    //   [7] -> "7"
    //   [7, 7, 2, 2, 2] -> "7223"
    //   [] -> ""
    //   null -> null
    //
    // Difficulty: Easy (rep)
    // Goal: Time O(n), Space O(n)
    // Expected time to solve: 15 min
    // Pattern: two pointers, same direction (group window: start / end)
    // Topic: List<int>, StringBuilder
    // Tip 1: start = first of the group. Move end while input[end] == input[start].
    //        Append value + (end - start), then start = end.
    // Tip 2: A List uses .Count, but the original TEXT uses .Length.
    // ============================================================================
    public class CompressNumberList
    {
        public string Compress(List<int> input)
        {
            throw new NotImplementedException();
        }
    }
}
