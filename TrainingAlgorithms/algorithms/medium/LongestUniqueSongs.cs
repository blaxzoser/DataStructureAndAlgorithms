using System;
using System.Collections.Generic;

namespace TrainingAlgorithms.algorithms.medium
{
    // ============================================================================
    // LONGEST PLAYLIST WITH NO REPEATED SONG (rep of LongestUniqueSubstring)
    // ============================================================================
    // Same skeleton as LongestUniqueSubstring.Find, line for line. Same HashSet,
    // same 'while (Contains)' BEFORE adding, same Remove(left) + left++, same
    // 'if (size > best) { best = size; bestStart = left; }', same right++ last.
    //
    //   THE ONE CHANGE:   string text        ->  List<string> songs
    //                     text[right] letter ->  songs[right] song
    //                     text.Length        ->  songs.Count
    //                     text.Substring(bestStart, best)
    //                                        ->  songs.GetRange(bestStart, best)
    //                     (same 2 numbers: START and LENGTH)
    //
    // Total practice time: ~15 min
    // ============================================================================
    public class LongestUniqueSongs
    {
        // ========================================================================
        // SAMPLE 1: The radio played these songs in order. Return the longest
        //           stretch (next to each other) where no song repeats.
        // ========================================================================
        // If two stretches have the same length, return the FIRST one found.
        // Song names are case sensitive ("Halo" and "halo" are different).
        //
        // [Hello, Halo, Yellow, Hello, Halo, Yellow, Halo, Halo] -> [Hello, Halo, Yellow]
        // [Halo, Halo, Halo, Halo, Halo]                         -> [Halo]
        // [Perfect, Wonderwall, Wonderwall, Karma, Numb, Wonderwall]
        //                                     -> [Wonderwall, Karma, Numb]
        //                                        ("Karma, Numb, Wonderwall" is just as long but later)
        // [Hello, Halo, Halo, Hello]          -> [Hello, Halo]    (like "abba")
        // [Faded, Vogue, Faded, Creep]        -> [Vogue, Faded, Creep]
        // [Hello, Hello, Halo]                -> [Hello, Halo]
        // [Hello, Halo, Yellow, Faded, Numb, Creep] -> all 6
        // [Halo, halo]                        -> [Halo, halo]     (case sensitive)
        // [Hello]                             -> [Hello]
        // [] or null                          -> []
        //
        // Difficulty: Medium (rep)
        // Goal: Time O(n), Space O(n)
        // Expected time to solve: 15 min
        // Pattern: Sliding window + Seen set (LongestUniqueSubstring)
        // Topic: Lists + Hashing + Sliding window
        // Tip 1: Write LongestUniqueSubstring.Find from memory and change ONLY the types.
        //        while (right < songs.Count) { string song = songs[right];
        //          while (memory.Contains(song)) { memory.Remove(songs[left]); left++; }
        //          memory.Add(song); size -> if (size > best) {...} right++; }
        // Tip 2: Your 2 mistakes last time:
        //        - 'right++' is ALWAYS the last line. 'left' moves ONLY inside the inner while.
        //        - Don't return the HashSet: it has no order and holds the CURRENT window.
        //          Remember bestStart + best, then: return songs.GetRange(bestStart, best);
        //        Guard: a List has no IsNullOrEmpty -> if (songs == null || songs.Count == 0)
        // ========================================================================
        public List<string> Find(List<string> songs)
        {
            if(songs == null || songs.Count == 0) 
                return new List<string>();

            List<string> memory = new List<string>();
            int left = 0;
            int maxSize = 0;
            int bestStart = 0;

            for (int right = 0; right < songs.Count; right++)
            {
                while (memory.Contains(songs[right]))
                {
                    memory.Remove(songs[left]);
                    left++;
                }

                memory.Add(songs[right]);

                int size = right - left +1;
                if(size > maxSize) { 
                    maxSize = size;
                    bestStart = left;
                }
                
            }
           return songs.GetRange(bestStart, maxSize);
        }
    }
}
