using System;

namespace TrainingAlgorithms.algorithms.easy
{
    // ============================================================================
    // COMPRESS WORDS (rep 5 of StringCompression)
    // ============================================================================
    // Same skeleton as StringCompression.Compress, line for line.
    //
    //   THE ONE CHANGE:  string  ->  string sentence + Split(' ')
    //
    // Group equal NEIGHBOURS as value + count. If the result is not smaller
    // (>=) than the original text, return the original text.
    // Original text = the sentence itself.
    //
    //   "go go up no no no no no go go go" -> "go2up1no5go3"
    //   "go go go" -> "go3"
    //   "go go go up up up" -> "go3up3"
    //   "go go up up up" -> "go2up3"
    //   "go up no" -> "go up no"
    //   "go go" -> "go2"
    //   "go" -> "go"
    //   "go go GO GO GO" -> "go2GO3"
    //   "" -> ""
    //   null -> null
    //
    // Difficulty: Easy (rep)
    // Goal: Time O(n), Space O(n)
    // Expected time to solve: 15 min
    // Pattern: two pointers, same direction (group window: start / end)
    // Topic: string, StringBuilder
    // Tip 1: start = first of the group. Move end while input[end] == input[start].
    //        Append value + (end - start), then start = end.
    // Tip 2: Split(' ') after the guard; loop over words, compare lengths with sentence.
    // ============================================================================
    public class CompressWords
    {
        public string Compress(string sentence)
        {
            throw new NotImplementedException();
        }
    }
}
