using System;
using System.Collections.Generic;
using TrainingAlgorithms.POCOS;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // GROUP ANAGRAM PEOPLE (rep 5 of GroupAnagrams)
    // ============================================================================
    // Same skeleton as GroupAnagrams.Group, line for line. Same Dictionary with a
    // string key = sorted letters (ToCharArray, Array.Sort, new string), same
    // ContainsKey -> new list -> Add, same "copy groups.Values into the result".
    //
    //   THE ONE CHANGE:   string[] words  ->  List<Person> people
    //                     the groups hold the Person: Dictionary<string, List<Person>>
    //                     the key comes from person.Name
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class GroupAnagramPeople
    {
        // ========================================================================
        // SAMPLE 1: Group the PEOPLE whose nicknames are anagrams
        // ========================================================================
        // Same as GroupAnagramNicknames, but each group holds the Person objects
        // themselves (their Age and City come along). Groups in any order, people
        // inside a group in any order. Case sensitive.
        //
        // people named ["dan","and","lia","nad","ali","max"]
        //   -> [[dan, and, nad], [lia, ali], [max]]
        // ["sam","mas","Sam"]        -> [[sam, mas], [Sam]]        ('S' != 's')
        // ["eva","eva"]              -> [[eva, eva]]               (2 people, same name)
        // ["ana","bob","eva"]        -> [[ana], [bob], [eva]]      (no anagrams)
        // ["eva"]                    -> [[eva]]
        // [""]                       -> [[""]]
        // [] or null                 -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n * k log k) (n people, k = longest name), Space O(n * k)
        // Expected time to solve: 15 min
        // Pattern: Grouping with a Dictionary, key = sorted letters (GroupAnagrams)
        // Topic: Objects + Hashing + Sorting
        // Tip 1: Write GroupAnagrams.Group from memory and change ONLY the types:
        //        result = new List<IList<Person>>(), groups = Dictionary<string, List<Person>>,
        //        key from person.Name, groups[key].Add(person).
        // Tip 2: The KEY is still a string (sorted letters of the name); only the
        //        VALUES are Person. Add the person, not person.Name.
        // ========================================================================
        public IList<IList<Person>> Group(List<Person> people)
        {
            throw new NotImplementedException();
        }
    }
}
