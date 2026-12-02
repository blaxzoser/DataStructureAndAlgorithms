using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // GROUP ANAGRAM NAMES (rep 1 of GroupAnagrams)
    // ============================================================================
    // Same skeleton as GroupAnagrams.Group, line for line. Same
    // Dictionary<string, List<string>>, same key = sorted letters
    // (ToCharArray, Array.Sort, new string), same ContainsKey -> new list -> Add,
    // same "copy groups.Values into the result" at the end.
    //
    //   THE ONE CHANGE:   string[] words  ->  List<string> names
    //                     (.Length -> .Count in the guard)
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class GroupAnagramNames
    {
        // ========================================================================
        // SAMPLE 1: Group the usernames that are anagrams of each other
        // ========================================================================
        // Groups in any order, names inside a group in any order. Case sensitive.
        //
        // ["mary","army","tom","myra","mot","bob"]
        //   -> [["mary","army","myra"], ["tom","mot"], ["bob"]]
        // ["lia","ali","ail","zoe"]  -> [["lia","ali","ail"], ["zoe"]]
        // ["ana","naa","Ana"]        -> [["ana","naa"], ["Ana"]]   ('A' != 'a')
        // ["bob","bob","bob"]        -> [["bob","bob","bob"]]      (same name = same key)
        // ["ana","bob","eva"]        -> [["ana"], ["bob"], ["eva"]] (no anagrams)
        // ["eva"]                    -> [["eva"]]
        // [""]                       -> [[""]]
        // [] or null                 -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n * k log k) (n names, k = longest name), Space O(n * k)
        // Expected time to solve: 15 min
        // Pattern: Grouping with a Dictionary, key = sorted letters (GroupAnagrams)
        // Topic: Strings + Hashing + Sorting
        // Tip 1: Write GroupAnagrams.Group from memory and change ONLY the types.
        //        foreach name: key = sorted letters; if key missing -> new list;
        //        groups[key].Add(name). Then copy groups.Values into the result.
        // Tip 2: The result is new List<IList<string>>(), NOT List<List<string>>
        //        (it doesn't compile). No HashSet, no while: one foreach is enough.
        // ========================================================================
        public IList<IList<string>> Group(List<string> names)
        {
            throw new NotImplementedException();
        }
    }
}
