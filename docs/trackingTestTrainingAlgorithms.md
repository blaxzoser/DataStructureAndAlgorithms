# Tracking: TestTrainingAlgorithms

Every exercise that has tests in `TestTrainingAlgorithms`. Fill in a row each
time you solve (or re-solve) an exercise.

**How to fill it in**

- **Time**: how long it really took you (expected time in brackets).
- **Date**: when you solved it (`yyyy-mm-dd`).
- **Checked**: `✅` all its tests pass · `❌` tests failing / reviewed with help · empty = not done yet.
- **Notes**: what went wrong, what you learned, what to remember.

Run the tests with:

```bash
dotnet test TestTrainingAlgorithms/TestTrainingAlgorithms.csproj
```

---

## Easy

| # | Exercise | Test file | Time | Date | Checked | Notes |
|---|---|---|---|---|---|---|
| 1 | `Palindrome.IsPalindrome` | [PalindromeTest.cs](../TestTrainingAlgorithms/algorithms/easy/PalindromeTest.cs) | 15 min (10) | 2026-10-18 | ✅ | Use `while` instead of `do...while`: no special case for `""` |
| 2 | `Palindrome.IsValidPalindrome` | [PalindromeTest.cs](../TestTrainingAlgorithms/algorithms/easy/PalindromeTest.cs) | 30 min (15) | 2026-10-18 | ✅ | Built a clean copy (Space O(n)) and crashes on `null` |
| 3 | `Palindrome.IsPalindromeNumber` | [PalindromeTest.cs](../TestTrainingAlgorithms/algorithms/easy/PalindromeTest.cs) | 20 min (15) | 2026-10-18 | ❌ | Only checked the last digit; solution written by Claude. Re-do it from memory |
| 4 | `Palindrome.Sample1Refactor` | [PalindromeTest.cs](../TestTrainingAlgorithms/algorithms/easy/PalindromeTest.cs) | (10) | | | Reference solution by Claude. Re-write it from memory to check it stuck |
| 5 | `Palindrome.Sample2Refactor` | [PalindromeTest.cs](../TestTrainingAlgorithms/algorithms/easy/PalindromeTest.cs) | (15) | | | Reference solution by Claude. Key: the 2 inner `while` loops that skip |
| 6 | `ReverseOnlyLetters.Reverse` | [ReverseOnlyLettersTest.cs](../TestTrainingAlgorithms/algorithms/easy/ReverseOnlyLettersTest.cs) | 40 min (15) | 2026-10-24 | ✅ | First try used if/else if and hung when both sides were symbols. Rewrote with the 2 inner whiles. Also missed `)` and a `!` |
| 7 | `ReverseVowels.Reverse` | [ReverseVowelsTest.cs](../TestTrainingAlgorithms/algorithms/easy/ReverseVowelsTest.cs) | 20 min (15) | 2026-10-24 | ✅ | Loop with the 2 inner whiles written from memory, plus helper `IsVowel`. Fixed `text.ToString()` → `new string(text)` and removed `ToLower()` (it changed the output) |
| 12 | `UniqueCharacters.IsUnique` | [UniqueCharactersTest.cs](../TestTrainingAlgorithms/algorithms/easy/UniqueCharactersTest.cs) | 30 min (10) | 2026-10-24 | ✅ | New pattern: seen set. Correct with `HashSet` + `Contains`/`Add`. The `Length == 1 \|\| ""` check isn't needed (the loop handles it), and `if (!hash.Add(c)) return false;` does check + add in one call |
| 13 | `UniqueCharacters.IsUniqueNoExtraSpace` | [UniqueCharactersTest.cs](../TestTrainingAlgorithms/algorithms/easy/UniqueCharactersTest.cs) | 12 min (15) | 2026-10-24 | ✅ | Follow-up: no HashSet, compare every pair. Under the expected time. `j = i + 1` avoids comparing a char with itself. Same unneeded `Length == 1` / `""` check as `IsUnique` |
| 14 | `FirstUniqueCharacter.FindIndex` | [FirstUniqueCharacterTest.cs](../TestTrainingAlgorithms/algorithms/easy/FirstUniqueCharacterTest.cs) | 30 min (15) | 2026-10-24 | ✅ | Score 7/10 before the fix. Right shape (count in a `Dictionary`, then 2nd pass over the string), but checked `> 1` (first repeated) instead of `== 1` (first unique). Extra `Length == 1` check again |
| 15 | `ValidAnagram.IsAnagram` | [ValidAnagramTest.cs](../TestTrainingAlgorithms/algorithms/easy/ValidAnagramTest.cs) | 20 min (15) | 2026-10-25 | ✅ | Fixed: all 11 pass (~9/10). Before the fix: score 5/10, 3 of 11 tests failed (every "true" case). Right idea (count first, subtract second, `Count == 0`), but `Add(c, i)` stores the INDEX instead of 1, and the 2nd loop reads `source[i]` (first string) instead of `second[i]`. The "false" tests passed by accident |
| 16 | `RansomNote.CanConstruct` | [RansomNoteTest.cs](../TestTrainingAlgorithms/algorithms/easy/RansomNoteTest.cs) | 20 min (15) | 2026-10-25 | ❌ | Score 6/10, 2 of 10 tests fail (`NullReferenceException` on `null`). Main logic is right (count the note, use up with the magazine, `Count == 0`). The 5 special-case lines at the top cause the bugs: `.Trim()` / `.Length` run before the `null` checks. One line `if (note == null \|\| magazine == null) return false;` replaces all 5 |
| 19 | `AssignCookies.MaxContentChildren` | [AssignCookiesTest.cs](../TestTrainingAlgorithms/algorithms/easy/AssignCookiesTest.cs) | (15) | | | First greedy (simpler than `ContainerWithMostWater`): sort both, give each cookie to the least greedy sad child |
| 42 | `StringCompression.Compress` | [StringCompressionTest.cs](../TestTrainingAlgorithms/algorithms/easy/StringCompressionTest.cs) | (15) | | | Base exercise: `string`, group window `start`/`end` |
| 43 | `CompressChars.Compress` | [CompressCharsTest.cs](../TestTrainingAlgorithms/algorithms/easy/CompressCharsTest.cs) | (15) | 2026-12-04 | ❌ | Try 1: 2 of 10 pass (`[]`, `null`). Inner `while` used `||` and `<` instead of `end < n && same`; appended `input[right]` not `input[left]`; `left++` instead of `left = right`; `>` instead of `>=`; `input.ToString()` |
| 44 | `CompressNumbers.Compress` | [CompressNumbersTest.cs](../TestTrainingAlgorithms/algorithms/easy/CompressNumbersTest.cs) | (15) | | | Rep 2 of `StringCompression`, identical skeleton. Only change: `string` -> `int[]` |
| 45 | `CompressNumberList.Compress` | [CompressNumberListTest.cs](../TestTrainingAlgorithms/algorithms/easy/CompressNumberListTest.cs) | (15) | | | Rep 3 of `StringCompression`, identical skeleton. Only change: `string` -> `List<int>` (`.Count`) |
| 46 | `CompressWordList.Compress` | [CompressWordListTest.cs](../TestTrainingAlgorithms/algorithms/easy/CompressWordListTest.cs) | (15) | | | Rep 4 of `StringCompression`, identical skeleton. Only change: `string` -> `List<string>` (`.Count`) |
| 47 | `CompressWords.Compress` | [CompressWordsTest.cs](../TestTrainingAlgorithms/algorithms/easy/CompressWordsTest.cs) | (15) | | | Rep 5 of `StringCompression`, identical skeleton. Only change: `string` -> sentence + `Split(' ')` |

## Medium

| # | Exercise | Test file | Time | Date | Checked | Notes |
|---|---|---|---|---|---|---|
| 8 | `ValidPalindromeOneDeletion.CanBePalindrome` | [ValidPalindromeOneDeletionTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromeOneDeletionTest.cs) | (15) | | | |
| 9 | `ContainerWithMostWater.MaxArea` | [ContainerWithMostWaterTest.cs](../TestTrainingAlgorithms/algorithms/medium/ContainerWithMostWaterTest.cs) | (15) | | | |
| 17 | `LongestSubstringWithoutRepeating.LengthOfLongest` | [LongestSubstringWithoutRepeatingTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestSubstringWithoutRepeatingTest.cs) | (15) | | | |
| 18 | `GroupAnagrams.Group` | [GroupAnagramsTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupAnagramsTest.cs) | (15) | 2026-12-01 | ✅ | 8/8 pass, solved after seeing the `GroupRefactor` reference. First try didn't compile: `return new List<List<string>>()` (must be `List<IList<string>>`), no final `return`, and a `HashSet` + `while` from the seen-set pattern that crashes on `""`/past the end. Re-do it from memory with reps #32-#36 |
| 20 | `BoatsToSavePeople.MinBoats` | [BoatsToSavePeopleTest.cs](../TestTrainingAlgorithms/algorithms/medium/BoatsToSavePeopleTest.cs) | (15) | | | Practice for `ContainerWithMostWater`: sort + two pointers, the heaviest always boards, the lightest only if it fits |
| 24 | `ThreeSumClosest.FindClosestSum` | [ThreeSumClosestTest.cs](../TestTrainingAlgorithms/algorithms/medium/ThreeSumClosestTest.cs) | (30) | | | Second round of `ThreeSum`: sort + fix one + two pointers, but return the sum closest to a target. No duplicate skipping; keep one `best` variable, start it with the first 3 sorted numbers |
| 25 | `MaximumUniqueSubarraySum.MaxSum` | [MaximumUniqueSubarraySumTest.cs](../TestTrainingAlgorithms/algorithms/medium/MaximumUniqueSubarraySumTest.cs) | 20 min (15) | 2026-11-24 | ❌ | **Score 4/10**, 2 of 10 tests pass (only `[]` and `[5]`, thanks to the early returns); 7 throw `IndexOutOfRange`, `null` throws `NullReference`. Right pieces (HashSet, left/right, sum, best, shrink `while`, `Math.Max`) but **left and right swapped**: the shrink loop did `right++` (should be `left++`), `Add(numbers[left])` (should be `[right]`), and the outer loop did `left++` (use `for (right...)`). Also: `null` check after `.Length` again; `sum =+ x` is `sum = +x` (use `+=`); re-summing the window with a loop is O(n²) and had the wrong bound (`i < size`): keep a running sum, `+=` on enter, `-=` on leave. Extra `Length == 1` check again. Fixed version given in chat, to re-type |
| 26 | `MaximumSumDistinctSubarrayOfLengthK.MaxSum` | [MaximumSumDistinctSubarrayOfLengthKTest.cs](../TestTrainingAlgorithms/algorithms/medium/MaximumSumDistinctSubarrayOfLengthKTest.cs) | (15-20) | | | Third round of the window: `MaxSum` with a FIXED size k. Shrink on a repeat OR when full (`right - left == k` before adding); count `best` only when size `== k`. Shrink loop always uses `numbers[left]` |
| 27 | `LongestSubstringKDistinct.LengthOfLongest` | [LongestSubstringKDistinctTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestSubstringKDistinctTest.cs) | (20) | | | **LATER**: do it after #28–#30 are solved cleanly. It changes 2 things at once (`HashSet` → `Dictionary<char,int>` counts, AND add first / shrink after with `while (counts.Count > k)`). A count that hits 0 must be REMOVED. First try (2026-11-24) hung: `=+`, `left++` at the end, `text[left]` vs `text[right]` mixed up |
| 28 | `LongestUniqueNumbers.LengthOfLongest` | [LongestUniqueNumbersTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestUniqueNumbersTest.cs) | 15 min (10) | 2026-11-24 | ✅ | **Score 9/10**: 10/10 tests pass on the first run, no help. Rep 1 of `LengthOfLongest`, identical skeleton (`int[]` instead of `string`). Null check first, no `Length == 1` case, `Remove(numbers[left])` + `left++` only inside the while, `Add(numbers[right])`, no `=+`: all 4 old mistakes fixed. Only gap: 5 min over the 10 min target |
| 29 | `LongestUniqueWords.LengthOfLongest` | [LongestUniqueWordsTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestUniqueWordsTest.cs) | (10-15) | | | Rep 2 of `LengthOfLongest`, identical skeleton. Only change: `Split(' ')` first, then loop over words |
| 30 | `LongestUniqueSubstring.Find` | [LongestUniqueSubstringTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestUniqueSubstringTest.cs) | (15) | 2026-11-30 | ❌ | Rep 3 of `LengthOfLongest`, identical skeleton. Only change: return the substring (`bestStart` + `Substring(start, length)`), `>` so the first one wins. Try 1 (7/10): loop driven by `left`, `if (!Contains)` with no Remove, built the answer from the HashSet (no order, current window not best). Try 2 (0/8): skeleton right but last line `left++` instead of `right++` → crash. Fixed with help. **`right++` is ALWAYS the last line; `left` moves ONLY in the shrink loop** |
| 31 | `LongestUniqueSongs.Find` | [LongestUniqueSongsTest.cs](../TestTrainingAlgorithms/algorithms/medium/LongestUniqueSongsTest.cs) | (15) | | | Rep of `LongestUniqueSubstring.Find`, identical skeleton. Only change: `string` -> `List<string>` (`.Count`, `songs[right]`), return `songs.GetRange(bestStart, best)` instead of `Substring` (same start + length) |
| 32 | `GroupAnagramNames.Group` | [GroupAnagramNamesTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupAnagramNamesTest.cs) | (15) | | | Rep 1 of `GroupAnagrams.Group`, identical skeleton. Only change: `string[]` -> `List<string>` (`.Count` in the guard) |
| 33 | `GroupAnagramWords.Group` | [GroupAnagramWordsTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupAnagramWordsTest.cs) | (15) | | | Rep 2 of `GroupAnagrams.Group`, identical skeleton. Only change: `string sentence`, `Split(' ')` after the guard |
| 34 | `GroupDigitAnagrams.Group` | [GroupDigitAnagramsTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupDigitAnagramsTest.cs) | (15) | | | Rep 3 of `GroupAnagrams.Group`, identical skeleton. Only change: `int[]`, groups hold `int` (`Dictionary<string, List<int>>`), letters = `number.ToString()` digits |
| 35 | `GroupAnagramNicknames.Group` | [GroupAnagramNicknamesTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupAnagramNicknamesTest.cs) | (15) | | | Rep 4 of `GroupAnagrams.Group`, identical skeleton. Only change: `List<Person>`, the word is `person.Name` |
| 36 | `GroupAnagramPeople.Group` | [GroupAnagramPeopleTest.cs](../TestTrainingAlgorithms/algorithms/medium/GroupAnagramPeopleTest.cs) | (15) | | | Rep 5 of `GroupAnagrams.Group`, identical skeleton. Only change: `List<Person>`, groups hold the `Person` (`Dictionary<string, List<Person>>`), key from `person.Name` |
| 37 | `ValidPalindromeChars.CanBePalindrome` | [ValidPalindromeCharsTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromeCharsTest.cs) | (15) | | | Rep 1 of `ValidPalindromeOneDeletion.CanBePalindrome`, identical skeleton. Only change: `string` -> `char[]`. Helper `IsPalindrome(chars, left, right)`; on the FIRST mismatch return the helper for skip-left OR skip-right (no counter, don't move both pointers) |
| 38 | `ValidPalindromeNumbers.CanBePalindrome` | [ValidPalindromeNumbersTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromeNumbersTest.cs) | (15) | | | Rep 2 of `ValidPalindromeOneDeletion.CanBePalindrome`, identical skeleton. Only change: `string` -> `int[]` |
| 39 | `ValidPalindromeNumberList.CanBePalindrome` | [ValidPalindromeNumberListTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromeNumberListTest.cs) | (15) | | | Rep 3 of `ValidPalindromeOneDeletion.CanBePalindrome`, identical skeleton. Only change: `string` -> `List<int>` (`.Count` instead of `.Length`, skip a cell, never `RemoveAt`) |
| 40 | `ValidPalindromeWords.CanBePalindrome` | [ValidPalindromeWordsTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromeWordsTest.cs) | (15) | | | Rep 4 of `ValidPalindromeOneDeletion.CanBePalindrome`, identical skeleton. Only change: `string sentence`, `Split(' ')` after the guard, cells are words |
| 41 | `ValidPalindromePeople.CanBePalindrome` | [ValidPalindromePeopleTest.cs](../TestTrainingAlgorithms/algorithms/medium/ValidPalindromePeopleTest.cs) | (15) | | | Rep 5 of `ValidPalindromeOneDeletion.CanBePalindrome`, identical skeleton. Only change: `List<Person>`, compare `people[i].Name` (also in the helper) |

## Hard

| # | Exercise | Test file | Time | Date | Checked | Notes |
|---|---|---|---|---|---|---|
| 10 | `ValidPalindromeSkipAndDelete.CanBeValidPalindrome` | [ValidPalindromeSkipAndDeleteTest.cs](../TestTrainingAlgorithms/algorithms/hard/ValidPalindromeSkipAndDeleteTest.cs) | (15) | | | |
| 11 | `TrappingRainWater.Trap` | [TrappingRainWaterTest.cs](../TestTrainingAlgorithms/algorithms/hard/TrappingRainWaterTest.cs) | (15) | | | |
| 21 | `EmailGenerator.Generate` | [EmailGeneratorTest.cs](../TestTrainingAlgorithms/algorithms/hard/EmailGeneratorTest.cs) | 90 min (60 → 30 after simplifying) | 2026-11-08 | ✅ | **Score 6/10**: 15/15 tests pass, but 90 min vs 60 expected and it needed help 3 times. **Common mistakes (check before submitting):** (1) `TakeWhile` where a `Where` filter was needed, and an `IEnumerable<char>` inside `$"{...}"` prints the type name: use `string.Concat(...)`. (2) `Select((i, v) => ...)`: the order is (element, index). (3) `return null` inside `Select` for empty entries, then `string.Join` still adds `, `: filter with `Where(!IsNullOrWhiteSpace)` BEFORE the `Select`; `IsNullOrEmpty` lets `" "` through. (4) Handling name shapes one by one (`Length == 1/2/3`): the last name is always `words[^1]`/`words[Length - 1]` and the first is `words[0]`, so 4+ words still work. (5) Building the output from `[0]`+`[1]`+`[2]`: use `string.Join(" ", words)`. (6) Letters-only filter applied in one branch but not the others: clean the last name once, before the `if`s. (7) Case: the dictionary key must ignore case, but the email keeps the last name's case: `Dictionary` with `StringComparer.OrdinalIgnoreCase` instead of `.ToLower()` on every access. (8) `ContainsKey` + 3 times the key lookup: `TryGetValue` once, `count + 1`. |
| 22 | `UsernameGenerator.Generate` | [UsernameGeneratorTest.cs](../TestTrainingAlgorithms/algorithms/hard/UsernameGeneratorTest.cs) | (60) | | | Practice for `EmailGenerator`: some usernames are already taken, so find the smallest FREE number (HashSet + Dictionary "next number") |
| 23 | `ThreeSum.CountTriplets` | [ThreeSumTest.cs](../TestTrainingAlgorithms/algorithms/hard/ThreeSumTest.cs) | (60) | | | Sort + fix one + two pointers moved by the sum (`IsSumPairEqualToTarget`), skip repeats with `Sample2Refactor`'s inner whiles. Counts unique triplets |

---

## Summary

| Level | Total | ✅ | ❌ | Pending |
|---|---|---|---|---|
| Easy | 19 | 8 | 3 | 8 |
| Medium | 23 | 2 | 2 | 19 |
| Hard | 5 | 1 | 0 | 4 |
| **All** | **47** | **11** | **5** | **31** |
