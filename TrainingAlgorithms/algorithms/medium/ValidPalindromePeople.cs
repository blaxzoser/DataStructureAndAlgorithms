using System;
using System.Collections.Generic;
using TrainingAlgorithms.POCOS;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // VALID PALINDROME WITH ONE DELETION ON List<Person> (rep 5 of ValidPalindromeOneDeletion)
    // ============================================================================
    // Same skeleton as CanBePalindrome, line for line. Same guard, same
    // 'while (left < right)', same "first mismatch -> try skip left OR skip right",
    // same helper IsPalindrome(left, right).
    //
    //   THE ONE CHANGE:   string  ->  List<Person>
    //                     .Length -> .Count
    //                     input[i] -> people[i].Name  (compare the NAMES)
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class ValidPalindromePeople
    {
        // ========================================================================
        // SAMPLE 1: Can the list of people be a palindrome BY NAME after deleting
        //           at most one person?
        // ========================================================================
        // Only person.Name is compared (Age and City are ignored). Case matters.
        // Deleting means skipping ONE person (do not call RemoveAt).
        //
        // Ana, Bob, Ana                     -> true  (already a palindrome)
        // Ana, Bob, Eva, Ana                -> true  (skip Bob or Eva)
        // Ana, Bob, Eva                     -> false (one deletion is not enough)
        // Eva, Dan, Dan, Eva, Eva           -> true  (skip the last Eva)
        // Max, Eva, Eva, Eva, Eva           -> true  (skip Max)
        // Eva, Eva, Eva, Eva, Max           -> true  (skip Max)
        // Ana, Bob                          -> true  (skip one of them)
        // Ana                               -> true
        // (empty list)                      -> true
        // Ana, Bob, Eva, Dan, Ana           -> false
        // null                              -> false
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(1)
        // Expected time to solve: 15 min
        // Pattern: Two Pointers + one deletion (ValidPalindromeOneDeletion)
        // Topic: Lists of objects + Two Pointers
        // Tip 1: Write CanBePalindrome from memory and change ONLY the type
        //        (.Count, and people[left].Name instead of input[left]).
        //        guard -> left/right at the ends -> while (left < right) ->
        //        mismatch: return IsPalindrome(people, left+1, right) || IsPalindrome(people, left, right-1)
        //        -> match: left++, right-- -> return true.
        // Tip 2: On the FIRST mismatch do NOT move both pointers and do NOT count:
        //        you return the answer right there, using the helper twice.
        //        The helper compares .Name too, not the Person objects.
        // ========================================================================
        public bool CanBePalindrome(List<Person> people)
        {
            throw new NotImplementedException();
        }
    }
}
