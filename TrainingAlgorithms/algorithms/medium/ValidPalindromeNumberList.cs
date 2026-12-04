using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // VALID PALINDROME WITH ONE DELETION ON List<int> (rep 3 of ValidPalindromeOneDeletion)
    // ============================================================================
    // Same skeleton as CanBePalindrome, line for line. Same guard, same
    // 'while (left < right)', same "first mismatch -> try skip left OR skip right",
    // same helper IsPalindrome(left, right).
    //
    //   THE ONE CHANGE:   string  ->  List<int>
    //                     .Length -> .Count
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class ValidPalindromeNumberList
    {
        // ========================================================================
        // SAMPLE 1: Can the list be a palindrome after deleting at most one number?
        // ========================================================================
        // Compare exact values. Deleting means skipping ONE cell (do not call RemoveAt).
        // (Same samples as "aba", "abca", ... with a=1, b=2, c=3, d=4, e=5.)
        //
        // [1,2,1]       -> true  (already a palindrome)
        // [1,2,3,1]     -> true  (skip 2 or 3)
        // [1,2,3]       -> false (one deletion is not enough)
        // [3,2,2,3,3]   -> true  (skip the last 3)
        // [4,5,5,5,5]   -> true  (skip the first 4)
        // [5,5,5,5,4]   -> true  (skip the last 4)
        // [1,2]         -> true  (skip one of them)
        // [1]           -> true
        // []            -> true
        // [1,2,3,4,1]   -> false
        // null          -> false
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(1)
        // Expected time to solve: 15 min
        // Pattern: Two Pointers + one deletion (ValidPalindromeOneDeletion)
        // Topic: Lists + Two Pointers
        // Tip 1: Write CanBePalindrome from memory and change ONLY the type
        //        (a list uses .Count where the string used .Length).
        //        guard -> left/right at the ends -> while (left < right) ->
        //        mismatch: return IsPalindrome(numbers, left+1, right) || IsPalindrome(numbers, left, right-1)
        //        -> match: left++, right-- -> return true.
        // Tip 2: On the FIRST mismatch do NOT move both pointers and do NOT count:
        //        you return the answer right there, using the helper twice.
        // ========================================================================
        public bool CanBePalindrome(List<int> numbers)
        {
            if (numbers == null) return false;

            if (numbers.Count == 0) return true;

            int right = numbers.Count - 1;
            int left = 0;

            while (left < right) {

                if (numbers[left] != numbers[right]) {
                    return IsPalindromo(numbers,left+1,right) || IsPalindromo(numbers, left, right-1);
                }
                right--;
                left++;
            }

            return true;
        }

        private static bool IsPalindromo(List<int> numbers, int left, int right) {
            while (left < right)
            { 
                if(numbers[left] != numbers[right]) { return false; }
                left++;
                right--;
            }
            return true;
        }




    }
}
