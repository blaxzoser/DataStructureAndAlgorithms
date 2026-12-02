using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // GROUP DIGIT ANAGRAMS (rep 3 of GroupAnagrams)
    // ============================================================================
    // Same skeleton as GroupAnagrams.Group, line for line. Same Dictionary with a
    // string key = sorted "letters" (ToCharArray, Array.Sort, new string), same
    // ContainsKey -> new list -> Add, same "copy groups.Values into the result".
    //
    //   THE ONE CHANGE:   string[] words  ->  int[] numbers
    //                     the groups hold int: Dictionary<string, List<int>>
    //                     the letters are the digits: number.ToString().ToCharArray()
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class GroupDigitAnagrams
    {
        // ========================================================================
        // SAMPLE 1: Group the numbers that use the same digits
        // ========================================================================
        // Two numbers go together when their digits are an anagram (123, 321, 213).
        // Only non-negative numbers. Groups in any order, numbers inside a group
        // in any order.
        //
        // [123, 321, 45, 213, 54, 7]  -> [[123, 321, 213], [45, 54], [7]]
        // [102, 210, 120, 99]         -> [[102, 210, 120], [99]]
        // [10, 1]                     -> [[10], [1]]     ("01" != "1": NOT anagrams)
        // [11, 11, 11]                -> [[11, 11, 11]]  (same number = same key)
        // [12, 34, 56]                -> [[12], [34], [56]] (no anagrams)
        // [5]                         -> [[5]]
        // [0]                         -> [[0]]
        // [] or null                  -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n * d log d) (n numbers, d = most digits), Space O(n * d)
        // Expected time to solve: 15 min
        // Pattern: Grouping with a Dictionary, key = sorted letters (GroupAnagrams)
        // Topic: Numbers as strings + Hashing + Sorting
        // Tip 1: Write GroupAnagrams.Group from memory and change ONLY the types:
        //        result = new List<IList<int>>(), groups = Dictionary<string, List<int>>,
        //        foreach (int number in numbers), groups[key].Add(number).
        // Tip 2: The KEY is still a string (sorted digits); only the VALUES are int.
        //        char[] chars = number.ToString().ToCharArray(); then the same 2 lines.
        // ========================================================================
        public IList<IList<int>> Group(int[] numbers)
        {
            throw new NotImplementedException();
        }
    }
}
