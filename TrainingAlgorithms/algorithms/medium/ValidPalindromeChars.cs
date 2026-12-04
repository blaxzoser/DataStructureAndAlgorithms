using System;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // VALID PALINDROME WITH ONE DELETION ON char[] (rep 1 of ValidPalindromeOneDeletion)
    // ============================================================================
    // Same skeleton as CanBePalindrome, line for line. Same guard, same
    // 'while (left < right)', same "first mismatch -> try skip left OR skip right",
    // same helper IsPalindrome(left, right).
    //
    //   THE ONE CHANGE:   string  ->  char[]
    //                     input.Length stays input.Length (arrays have Length)
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class ValidPalindromeChars
    {
        // ========================================================================
        // SAMPLE 1: Can the char array be a palindrome after deleting at most one char?
        // ========================================================================
        // Compare exact characters (case matters). Deleting means skipping ONE cell.
        //
        // ['a','b','a']           -> true  (already a palindrome)
        // ['a','b','c','a']       -> true  (skip 'b' or 'c')
        // ['a','b','c']           -> false (one deletion is not enough)
        // ['c','b','b','c','c']   -> true  (skip the last 'c')
        // ['d','e','e','e','e']   -> true  (skip the first 'd')
        // ['e','e','e','e','d']   -> true  (skip the last 'd')
        // ['a','b']               -> true  (skip one of them)
        // ['a']                   -> true
        // []                      -> true
        // ['a','b','c','d','a']   -> false
        // null                    -> false
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(1)
        // Expected time to solve: 15 min
        // Pattern: Two Pointers + one deletion (ValidPalindromeOneDeletion)
        // Topic: Arrays + Two Pointers
        // Tip 1: Write CanBePalindrome from memory and change ONLY the type.
        //        guard -> left/right at the ends -> while (left < right) ->
        //        mismatch: return IsPalindrome(chars, left+1, right) || IsPalindrome(chars, left, right-1)
        //        -> match: left++, right-- -> return true.
        // Tip 2: On the FIRST mismatch do NOT move both pointers and do NOT count:
        //        you return the answer right there, using the helper twice.
        // ========================================================================
        public bool CanBePalindrome(char[] chars)
        {
            if (chars == null)
                return false;

            if (chars.Length <= 2)
                return true;

           int right = chars.Length - 1;
           int left = 0;
           while (left < right) {

                if (chars[left] != chars[right]) { 
                    return isPalindrome(chars, left + 1, right)   // skip left
                        || isPalindrome(chars, left, right - 1);  // skip right   
                }
                left++;
                right--;
           }

           return true;
        }

        public static bool isPalindrome(char[] chars,int left, int right) {
            while (left < right)
            {
                if (chars[left] != chars[right]) return false;

                left++;
                right--;
            }

            return true;
        }

    }
}
