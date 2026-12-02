using System;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // VALID PALINDROME WITH ONE DELETION ON WORDS (rep 4 of ValidPalindromeOneDeletion)
    // ============================================================================
    // Same skeleton as CanBePalindrome, line for line. Same guard, same
    // 'while (left < right)', same "first mismatch -> try skip left OR skip right",
    // same helper IsPalindrome(left, right).
    //
    //   THE ONE CHANGE:   string of letters  ->  string sentence of words
    //                     add ONE line after the guard: string[] words = sentence.Split(' ');
    //                     then the cells are words, not letters
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class ValidPalindromeWords
    {
        // ========================================================================
        // SAMPLE 1: Can the sentence read the same both ways, by WORDS, after
        //           deleting at most one word?
        // ========================================================================
        // Words are separated by a single space. Compare exact words (case matters).
        //
        // "red blue red"                   -> true  (already a palindrome)
        // "red blue green red"             -> true  (skip 'blue' or 'green')
        // "red blue green"                 -> false (one deletion is not enough)
        // "cat dog dog cat cat"            -> true  (skip the last 'cat')
        // "dog cat cat cat cat"            -> true  (skip the first 'dog')
        // "cat cat cat cat dog"            -> true  (skip the last 'dog')
        // "red blue"                       -> true  (skip one of them)
        // "red"                            -> true
        // ""                               -> true
        // "red blue green yellow red"      -> false
        // null                             -> false
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(n) (for the words array)
        // Expected time to solve: 15 min
        // Pattern: Two Pointers + one deletion (ValidPalindromeOneDeletion)
        // Topic: Strings + Two Pointers
        // Tip 1: Write CanBePalindrome from memory, split into words after the guard,
        //        then change ONLY the type of the cells.
        //        guard -> Split -> left/right at the ends -> while (left < right) ->
        //        mismatch: return IsPalindrome(words, left+1, right) || IsPalindrome(words, left, right-1)
        //        -> match: left++, right-- -> return true.
        // Tip 2: On the FIRST mismatch do NOT move both pointers and do NOT count:
        //        you return the answer right there, using the helper twice.
        //        Compare words with != (string equality), not char by char.
        // ========================================================================
        public bool CanBePalindrome(string sentence)
        {
            throw new NotImplementedException();
        }
    }
}
