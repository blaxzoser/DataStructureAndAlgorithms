using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // GROUP ANAGRAM WORDS (rep 2 of GroupAnagrams)
    // ============================================================================
    // Same skeleton as GroupAnagrams.Group, line for line. Same
    // Dictionary<string, List<string>>, same key = sorted letters
    // (ToCharArray, Array.Sort, new string), same ContainsKey -> new list -> Add,
    // same "copy groups.Values into the result" at the end.
    //
    //   THE ONE CHANGE:   string[] words  ->  string sentence
    //                     add string[] words = sentence.Split(' '); after the guard
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class GroupAnagramWords
    {
        // ========================================================================
        // SAMPLE 1: Group the words of a sentence that are anagrams of each other
        // ========================================================================
        // Words are separated by ONE space. Groups in any order, words inside a
        // group in any order. Case sensitive.
        //
        // "listen silent tan enlist nat bat"
        //   -> [["listen","silent","enlist"], ["tan","nat"], ["bat"]]
        // "abc bca cab xyz"        -> [["abc","bca","cab"], ["xyz"]]
        // "ab ba Ab"               -> [["ab","ba"], ["Ab"]]        ('A' != 'a')
        // "evil vile live veil"    -> [["evil","vile","live","veil"]] (one group)
        // "the cat sat"            -> [["the"], ["cat"], ["sat"]]  (no anagrams)
        // "a"                      -> [["a"]]
        // "" or null               -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n * k log k) (n words, k = longest word), Space O(n * k)
        // Expected time to solve: 15 min
        // Pattern: Grouping with a Dictionary, key = sorted letters (GroupAnagrams)
        // Topic: Strings + Split + Hashing + Sorting
        // Tip 1: Write GroupAnagrams.Group from memory. The only new line is
        //        string[] words = sentence.Split(' '); then the SAME foreach.
        // Tip 2: Guard first: if (sentence == null || sentence.Length == 0)
        //        return result; BEFORE the Split (Split on null crashes).
        // ========================================================================
        public IList<IList<string>> Group(string sentence)
        {
            throw new NotImplementedException();
        }
    }
}
