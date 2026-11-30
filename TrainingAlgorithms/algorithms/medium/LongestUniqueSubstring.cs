using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // RETURN THE LONGEST UNIQUE SUBSTRING (rep 3 of LongestSubstringWithoutRepeating)
    // ============================================================================
    // Same skeleton as LengthOfLongest, line for line. Same HashSet, same
    // 'while (Contains)' BEFORE adding, same Remove(left).
    //
    //   THE ONE CHANGE:   return the SUBSTRING, not its length. So instead of
    //                     best = Math.Max(...), remember WHERE the best window
    //                     starts (bestStart) when a bigger one appears.
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class LongestUniqueSubstring
    {
        // ========================================================================
        // SAMPLE 1: The longest substring with all different characters
        // ========================================================================
        // If two pieces have the same length, return the FIRST one found.
        //
        // "abcabcbb" -> "abc"
        // "bbbbb"    -> "b"
        // "pwwkew"   -> "wke"     ("kew" is just as long but comes later)
        // "abba"     -> "ab"      ("ba" is just as long but comes later)
        // "dvdf"     -> "vdf"
        // "aab"      -> "ab"
        // "abcdef"   -> "abcdef"
        // " "        -> " "
        // "" or null -> ""
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(n)
        // Expected time to solve: 15 min
        // Pattern: Sliding window + Seen set (LongestSubstringWithoutRepeating)
        // Topic: Strings + Hashing + Sliding window
        // Tip 1: Write LengthOfLongest from memory. Keep 2 ints: best (length)
        //        and bestStart (where it starts). Replace the Math.Max line with:
        //        if (right - left + 1 > best) { best = right - left + 1; bestStart = left; }
        //        Use '>' (not '>='), so a later window of the same size doesn't win.
        // Tip 2: At the end: return text.Substring(bestStart, best);
        //        Substring takes (start, LENGTH), not (start, end).
        // ========================================================================
        public string Find(string text)
        {
            // OK: null / "" check first.
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            //***************************************************************************************************
            // WRONG (try 1): passed 7/10, failed "pwwkew", "dvdf", "aab"
            //
            //HashSet<string> memory = new HashSet<string>();
            //int left = 0;
            //int right = 0;
            //while (left < text.Length) {                       // MISTAKE 1
            //
            //    if (!memory.Contains(text[right].ToString()))  // MISTAKE 2
            //    {
            //        memory.Add(text[right].ToString());
            //        right++;                                   // MISTAKE 3
            //    }
            //
            //    left++;                                        // MISTAKE 1
            //}
            //
            //return string.Concat(memory);                      // MISTAKE 4
            //
            // MISTAKE 1: the loop is driven by 'left' ('while (left < ...)' + 'left++' every pass).
            //   WHY WRONG: in a sliding window 'right' is the walker. It moves EVERY step and
            //   GROWS the window. 'left' moves ONLY to SHRINK it, when a letter repeats.
            //   Here 'left' just counts passes, it never means "start of the window".
            //
            // MISTAKE 2: 'if (!Contains) Add', and nothing is ever Removed.
            //   WHY WRONG: when the letter is already inside, nothing happens. The old copy
            //   never leaves the set, so the same check fails again on every pass.
            //   "pwwkew": right stops on the 2nd 'w', memory stays { p, w } -> returns "pw".
            //
            // MISTAKE 3: 'right++' is inside the 'if'.
            //   WHY WRONG: after the first repeat the 'if' is never true again, so 'right'
            //   gets stuck. In the skeleton 'right++' is the LAST line and always runs.
            //
            // MISTAKE 4: 'return string.Concat(memory)'.
            //   WHY WRONG (2 reasons):
            //   a) 'memory' holds the CURRENT window, not the BEST one.
            //      "abcdd" ends with memory = { d }, but the answer is "abcd".
            //   b) A HashSet has NO order. Even with the right letters, they could come
            //      out shuffled ("bca"). You can't build the answer from the set.
            //
            // Why "abcabcbb" passed anyway: memory filled to { a, b, c }, got stuck the same
            // way, and { a, b, c } happened to be the answer. Passing by luck.
            //***************************************************************************************************
            // WRONG (try 2): skeleton right, but the LAST line was 'left++' instead of 'right++'.
            // Failed 8/10 (only null and "" passed, they return before the loop).
            //
            //    memory.Add(letter);
            //    if (right - left + 1 > best) { best = right - left + 1; bestStart = left; }
            //    left++;                                        // MISTAKE 5
            //
            // MISTAKE 5: 'left++' at the bottom of the loop.
            //   WHY WRONG: 'right' never moves, so 'letter' is ALWAYS text[0].
            //   "abc": pass 1 adds "a", left = 1. Pass 2: "a" is still in the set, so the
            //   shrink loop removes text[1] = "b" (not there, Remove does nothing), left = 2,
            //   then text[2], text[3] -> IndexOutOfRangeException. "a" never leaves the set.
            //   Same mix-up as MISTAKE 1: only the SHRINK loop moves 'left'.
            //   The outer loop says 'while (right < ...)', so 'right' MUST move in it,
            //   or the loop can never end.
            //***************************************************************************************************

            // GOOD: same skeleton as LengthOfLongest, line for line.
            HashSet<string> memory = new HashSet<string>();
            int best = 0;        // length of the best window so far
            int bestStart = 0;   // THE ONE CHANGE: where the best window starts
            int left = 0;
            int right = 0;

            while (right < text.Length)               // FIX 1: 'right' drives the loop
            {
                string letter = text[right].ToString();

                // FIX 2: shrink from the left until the old copy of 'letter' is gone.
                //   "pwwkew", right = 2 (2nd 'w'):
                //     remove "p" (left 0 -> 1) -> old "w" still inside, keep going
                //     remove "w" (left 1 -> 2) -> old "w" gone, stop
                while (memory.Contains(letter))
                {
                    memory.Remove(text[left].ToString());
                    left++;
                }

                memory.Add(letter);                   // now it's safe to add

                // FIX 4: remember the best window by its START + LENGTH.
                //   '>' (not '>='): a later window of the SAME size doesn't replace it,
                //   so "pwwkew" -> "wke" (found first), not "kew".
                int size = right - left + 1;
                if (size > best)
                {
                    best = size;
                    bestStart = left;
                }

                right++;                              // FIX 3 + 5: 'right', always, last line
            }

            // FIX 4: cut the best window from the TEXT (the set has no order).
            //   Substring(start, LENGTH), not (start, end).
            return text.Substring(bestStart, best);
        }
    }
}
