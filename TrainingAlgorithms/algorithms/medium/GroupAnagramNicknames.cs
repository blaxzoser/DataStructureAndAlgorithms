using System;
using System.Collections.Generic;
using TrainingAlgorithms.POCOS;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // GROUP ANAGRAM NICKNAMES (rep 4 of GroupAnagrams)
    // ============================================================================
    // Same skeleton as GroupAnagrams.Group, line for line. Same
    // Dictionary<string, List<string>>, same key = sorted letters
    // (ToCharArray, Array.Sort, new string), same ContainsKey -> new list -> Add,
    // same "copy groups.Values into the result" at the end.
    //
    //   THE ONE CHANGE:   string[] words  ->  List<Person> people
    //                     each word is person.Name (.Length -> .Count in the guard)
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class GroupAnagramNicknames
    {
        // ========================================================================
        // SAMPLE 1: Group the people whose nicknames are anagrams; return the names
        // ========================================================================
        // Person.Name holds a nickname. Return groups of NAMES (strings).
        // Groups in any order, names inside a group in any order. Case sensitive.
        //
        // people named ["amy","may","tom","yam","mot","bob"]
        //   -> [["amy","may","yam"], ["tom","mot"], ["bob"]]
        // ["eva","ave","vea","zoe"]  -> [["eva","ave","vea"], ["zoe"]]
        // ["ana","naa","Ana"]        -> [["ana","naa"], ["Ana"]]   ('A' != 'a')
        // ["bob","bob"]              -> [["bob","bob"]]            (same name = same key)
        // ["ana","bob","eva"]        -> [["ana"], ["bob"], ["eva"]] (no anagrams)
        // ["eva"]                    -> [["eva"]]
        // [""]                       -> [[""]]
        // [] or null                 -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n * k log k) (n people, k = longest name), Space O(n * k)
        // Expected time to solve: 15 min
        // Pattern: Grouping with a Dictionary, key = sorted letters (GroupAnagrams)
        // Topic: Objects + Hashing + Sorting
        // Tip 1: Write GroupAnagrams.Group from memory; wherever it says word,
        //        write person.Name: foreach (Person person in people),
        //        person.Name.ToCharArray(), groups[key].Add(person.Name).
        // Tip 2: The result is new List<IList<string>>(), NOT List<List<string>>.
        //        No HashSet, no while: one foreach is enough.
        // ========================================================================
        public IList<IList<string>> Group(List<Person> people)
        {
            throw new NotImplementedException();
        }
    }
}
