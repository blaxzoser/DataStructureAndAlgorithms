# Algorithms Cheat Sheet

Quick reminders to recognize a problem and pick the right technique.
Update this file every time you finish a new exercise in `TrainingAlgorithms`.
LINQ operators (Where, First, GroupBy, ThenBy, SelectMany…) live in [LinqCheatSheet.md](LinqCheatSheet.md).
Two pointers vs sliding window on one page: [TwoPointersAndSlidingWindow.md](../TwoPointersAndSlidingWindow.md).

---

## 1. How to start any problem

1. Read the examples and write 2–3 of your own, including edge cases.
2. Ask: **what kind of input is it?** (string, array, number, linked list, tree…)
3. Ask: **does it look like one of the patterns below?**
4. Write the simplest working solution first, then improve Time/Space.
5. Run the tests and go through the edge-case checklist (section 5).
6. Before adding a special case (`""`, 1 element), ask: does the main loop already handle it? Usually it does.

---

## 2. Patterns

### Two Pointers (opposite ends)

**Use it when:** the problem compares or swaps things from **both ends** of a
string or array: palindromes, reversing, pair sums on a sorted array.

**Template:**

```csharp
int left = 0;
int right = input.Length - 1;

while (left < right)          // stop when they meet or cross
{
    // compare / swap input[left] and input[right]

    left++;
    right--;
}
```

- Time **O(n)**, Space **O(1)**.
- Prefer `while` over `do...while`: `""` and `"a"` skip the loop, so no special case is needed.
- Return early as soon as the answer is known (`return false` on a mismatch).

### Two Pointers + Skip

**Use it when:** same as above, but some characters **don't count**
(spaces, symbols, upper/lower case).

**Template:**

```csharp
while (left < right)
{
    while (left < right && !Counts(input[left])) left++;    // skip forward
    while (left < right && !Counts(input[right])) right--;  // skip back

    // compare input[left] and input[right]

    left++;
    right--;
}
```

- **Key idea:** skipping still moves the pointers. `left` only goes forward and `right` only goes back.
- Still **O(n)**, even with loops inside a loop: the inner loops don't start over, so each character is visited at most once.
- The inner loops also need `left < right`, or a string of only junk (`".,"`) makes the pointers cross or go out of range.
- Don't build a "clean" copy of the string first: it costs Space O(n).

**Seen in:** `Palindrome.Sample2Refactor`

### Two Pointers + Skip + Swap

**Use it when:** you must reverse / rearrange only SOME elements and leave the
rest in place (only letters, only vowels…).

Same template as Two Pointers + Skip, only the last step changes:

```csharp
char[] chars = input.ToCharArray();          // strings can't be changed
while (left < right)
{
    while (left < right && !Counts(chars[left])) left++;
    while (left < right && !Counts(chars[right])) right--;

    (chars[left], chars[right]) = (chars[right], chars[left]);   // swap instead of compare

    left++;
    right--;
}
return new string(chars);
```

- Don't write `if / else if` for each case (letter/symbol on each side): it's
  easy to forget "both are symbols", and then nothing moves → infinite loop.
  The inner whiles cover every case.
- When `left == right` the swap is with itself: harmless.

**Seen in:** `ReverseOnlyLetters.Reverse` (40 min, first try hung), `ReverseVowels.Reverse`

### Seen set / Frequency count

**Use it when:** the question is about **repeats or counts**: "all unique?",
"first one that doesn't repeat", "same letters?" (anagram), "enough letters?",
"group the ones that match".

| Tool | Good for | Example |
|---|---|---|
| `HashSet<char>` | seen or not seen | `if (!seen.Add(c)) return false;` (`Add` returns `false` if already there) |
| `int[128]` | counts of ASCII chars | `counts[c]++;` (a `char` is a number, so it works as an index) |
| `int[26]` | counts of `'a'..'z'` only | `counts[c - 'a']++;` |
| `Dictionary<char, int>` | counts of any char | `counts[c] = counts.TryGetValue(c, out var n) ? n + 1 : 1;` |
| `Dictionary<string, List<string>>` | grouping by a key | key = sorted letters for anagrams |

- Asking "seen before?" is O(1) with a set or array, so one pass is O(n).
- Without extra memory, the fallback is comparing every pair: O(n²), because the inner loop **starts over** for each element.
- Common shape: **pass 1 counts, pass 2 answers** (first unique), or **+1 / -1 on one array** (anagram).

> Template: fill in after you solve `UniqueCharacters`.

**Seen in:** `UniqueCharacters`, `FirstUniqueCharacter`, `ValidAnagram`, `RansomNote`, `GroupAnagrams` (+ reps `GroupAnagramNames`, `GroupAnagramWords`, `GroupDigitAnagrams`, `GroupAnagramNicknames`, `GroupAnagramPeople`)

**Common mistakes (from `EmailGenerator`, score 6/10, 90 min):**

- `IEnumerable<char>` in `$"{...}"` prints the type name: wrap it in `string.Concat(...)`.
- `TakeWhile` stops at the first failure; to keep only some chars use `Where`.
- `Select((element, index) => ...)`: the element comes first.
- `return null` inside `Select` + `string.Join` = empty slots (`, ,`). Filter with `Where(!IsNullOrWhiteSpace)` BEFORE the `Select`.
- Don't write one branch per size (`Length == 1/2/3`): use `words[0]` and `words[words.Length - 1]`, and `string.Join(" ", words)` to rebuild the name.
- Clean a value ONCE before the `if`s (letters only, lower case), not in some branches only.
- Case-insensitive counts: `new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase)`, not `.ToLower()` on every access.
- Counter: `counts[key] = counts.TryGetValue(key, out var n) ? n + 1 : 1;` (one lookup).


### Sliding window (two pointers, same direction)

**Use it when:** the question asks for the longest / shortest **continuous**
piece (substring, subarray) that follows a rule.

- Both pointers start at the left. `right` grows the window, `left` shrinks it when the rule breaks.
- Window size = `right - left + 1`.
- Still O(n): each pointer only moves forward.

```csharp
for (int right = 0; right < n; right++)      // right ALWAYS moves: a[right] wants to enter
{
    while (/* adding a[right] would break the rule */)
    {
        // a[left] LEAVES: Remove(a[left]) / sum -= a[left] / count--
        left++;
    }
    // a[right] ENTERS: Add(a[right]) / sum += a[right] / count++
    best = Math.Max(best, /* right - left + 1  or  sum */);
}
```

- The shrink loop uses `a[left]` on EVERY line. `a[right]` only appears in the `while` condition.
- The window's summary can be a `HashSet` (already inside?), a `sum` (total inside) or a `Dictionary<char,int>` (how many of each inside).

**Seen in:** `LongestSubstringWithoutRepeating` (+ reps `LongestUniqueNumbers`, `LongestUniqueWords`, `LongestUniqueSubstring`, `LongestUniqueSongs`), `MaximumUniqueSubarraySum`, `MaximumSumDistinctSubarrayOfLengthK` (fixed size k), `LongestSubstringKDistinct` (Dictionary counts instead of a set)

### Two pointers vs Sliding window: how to tell them apart

Both use `left` and `right`. The difference is **what you look at**:

- **Two pointers** look at the **2 cells** the pointers sit on. What's in between doesn't matter.
- **Sliding window** looks at **every cell between** `left` and `right`, and keeps a summary of it.

| | Two pointers | Sliding window |
|---|---|---|
| Question asks for | A **pair** (both ends match, two numbers sum to a target, the best two walls) | The longest / biggest **continuous piece** (substring, subarray) that follows a rule |
| Pointers start | Opposite ends: `left = 0`, `right = n - 1` | Both at 0 |
| Direction | Toward each other | Same direction, left to right |
| Who moves | You decide each step (one `if/else`, or both) | `right` always (`for`), `left` only to fix the window (`while`) |
| Inner `while` does | **Skips** cells that don't count ("step over it") | **Removes** cells from the left until the window is valid ("the window is broken, throw out the oldest") |
| Key tool | Compare `a[left]` with `a[right]` | A summary of the window: `HashSet` / `sum` / `Dictionary` |
| Answer from | The comparison of the 2 cells | `right - left + 1` (size) or `sum` |
| Your exercises | `Palindrome`, `ReverseOnlyLetters`, `ReverseVowels`, `ContainerWithMostWater`, `BoatsToSavePeople`, `ThreeSum` | `LengthOfLongest`, `MaxSum` and the two k versions |

- The inner skip `while`s belong to "Two pointers + Skip" only. `ContainerWithMostWater` and `BoatsToSavePeople` have none: one `if/else` picks which pointer moves.
- Tricky case: same direction but **not** a window (`RemoveDuplicates`: slow pointer writes, fast pointer reads). No summary of the range = not a window.
- **One line:** two pointers look at 2 cells; a sliding window looks at all the cells between them, keeping a running summary as `right` adds and `left` removes.

### Group window (two pointers, same direction)

**Use it when:** you handle **groups of equal neighbours** (compression, runs).

```csharp
int start = 0;
while (start < n)
{
    int end = start;
    while (end < n && a[end] == a[start]) end++;
    // group = [start .. end-1], size = end - start
    start = end;
}
```

- Time **O(n)**: `end` visits each cell once.

**Seen in:** `StringCompression` (+ reps `CompressChars`, `CompressNumbers`, `CompressNumberList`, `CompressWordList`, `CompressWords`)

### Digit manipulation (numbers without strings)

**Use it when:** the problem is about the digits of a number (reverse it,
sum the digits, palindrome number).

```csharp
int lastDigit = number % 10;          // 1234 -> 4
number /= 10;                         // 1234 -> 123
reversed = reversed * 10 + lastDigit; // 12   -> 123
```

- Time **O(log10 n)**: one step per digit.
- Reversing a whole `int` can **overflow** (`2147483647`). Reversing only half avoids it.
- Palindrome trick: stop when `reversed >= number`, then compare
  `number == reversed || number == reversed / 10` (the `/ 10` drops the middle digit when the number has an odd number of digits).

**Seen in:** `Palindrome.IsPalindromeNumber`

---

## 3. C# quick reference

### Strings and chars

| Need | Code |
|---|---|
| Char is a letter | `char.IsLetter(c)` |
| Char is letter or digit | `char.IsLetterOrDigit(c)` |
| Char is a digit | `char.IsDigit(c)` |
| Compare ignoring case | `char.ToLowerInvariant(a) == char.ToLowerInvariant(b)` |
| Null or empty | `string.IsNullOrEmpty(s)` |
| Change characters | `char[] chars = s.ToCharArray();` … `return new string(chars);` |
| Build a string in a loop | `var sb = new StringBuilder(); sb.Append(c); sb.ToString();` |
| Swap two items | `(chars[i], chars[j]) = (chars[j], chars[i]);` |

- Strings are **immutable** in C#: `s[0] = 'x'` doesn't compile. Use a `char[]` or `StringBuilder`.
- `s1 + s2` in a loop creates a new string every time: use `StringBuilder`.
- `chars.ToString()` on a `char[]` returns `"System.Char[]"` (the type name). Use `new string(chars)`.
- Lower-case only for the **check** (`char.ToLowerInvariant(c)` or `"aeiouAEIOU"`), not the whole input, or the output changes too.
- LINQ (`Where`, `Concat`, `Reverse`) is short to write but allocates new collections, so watch the Space.

### Loops

| Loop | Checks the condition | Use when |
|---|---|---|
| `while` | before each round | the loop may run 0 times (most two-pointer problems) |
| `do...while` | after each round | the loop must run at least once |
| `for` | before each round | you know the start, end and step |

---

## 4. Time / Space quick guide

| Complexity | Typical cause |
|---|---|
| O(1) | a few variables, no loops depending on n |
| O(log n) | the input shrinks by half (or /10) each step |
| O(n) | one pass, or pointers that never go back |
| O(n log n) | sorting |
| O(n²) | a loop inside a loop where the inner loop **starts over** each time |

- Space counts the **extra** memory you create: a copy of the string or a new array is O(n).
- Nested loops are **not always** O(n²). Count how many times each pointer can move in total.

---

## 5. Edge-case checklist

- [ ] `null`
- [ ] Empty: `""` / `[]`
- [ ] One element: `"a"` / `[1]`
- [ ] Two elements: `"ab"` / `[1, 2]`
- [ ] Only "junk": `" "`, `".,"`, `"123"`
- [ ] Empty pieces after a `Split` (`"a,,b"`, trailing `,`) and extra spaces inside
- [ ] Upper vs lower case: `"Racecar"`
- [ ] Negative numbers and `0`
- [ ] Numbers ending in `0`: `10`
- [ ] Very large values (overflow): `int.MaxValue`

---

## 6. Progress log

| Exercise | Pattern | Expected | Real | Result | Notes |
|---|---|---|---|---|---|
| `Palindrome.IsPalindrome` | Two Pointers | 10 min | 15 min | ✅ | Use `while` instead of `do...while` |
| `Palindrome.IsValidPalindrome` | Two Pointers + Skip | 15 min | 30 min | ✅ | Built a clean copy (Space O(n)); see `Sample2Refactor` |
| `Palindrome.IsPalindromeNumber` | Digit manipulation | 15 min | 20 min | ❌ → reviewed | Only checked the last digit; review the half-reverse trick |
| `ReverseOnlyLetters.Reverse` | Two Pointers + Skip + Swap | 15 min | 40 min | ✅ | if/else if missed the "both symbols" case (hang); use the 2 inner whiles |
| `ReverseVowels.Reverse` (easy) | Two Pointers + Skip + Swap | 15 min | 20 min | ✅ | Loop from memory (40 → 20 min). `char[].ToString()` gives "System.Char[]": use `new string(chars)`. Don't `ToLower()` the input, only the check |
| `ValidPalindromeOneDeletion.CanBePalindrome` (medium) | Two Pointers + one deletion | 15 min | | | |
| `ValidPalindromeChars.CanBePalindrome` (medium) | Two Pointers + one deletion (rep 1) | 15 min | | | Same skeleton on `char[]`. First mismatch: `return IsPalindrome(skip left) \|\| IsPalindrome(skip right)`, no counter |
| `ValidPalindromeNumbers.CanBePalindrome` (medium) | Two Pointers + one deletion (rep 2) | 15 min | | | Same skeleton on `int[]` |
| `ValidPalindromeNumberList.CanBePalindrome` (medium) | Two Pointers + one deletion (rep 3) | 15 min | | | Same skeleton on `List<int>` (`.Count`) |
| `ValidPalindromeWords.CanBePalindrome` (medium) | Two Pointers + one deletion (rep 4) | 15 min | | | Same skeleton, `Split(' ')` first, cells are words |
| `ValidPalindromePeople.CanBePalindrome` (medium) | Two Pointers + one deletion (rep 5) | 15 min | | | Same skeleton on `List<Person>`, compare `.Name` |
| `ContainerWithMostWater.MaxArea` (medium) | Two Pointers, move the shorter side | 15 min | | | |
| `ValidPalindromeSkipAndDelete.CanBeValidPalindrome` (hard) | Two Pointers + Skip + one deletion | 15 min | | | |
| `TrappingRainWater.Trap` (hard) | Two Pointers, move the shorter side + side max | 15 min | | | |
| `ThreeSum.CountTriplets` (hard) | Sort + fix one + Two Pointers, move by the sum + skip repeats | 60 min | | | Repeats are skipped in 2 places: the fixed number `i`, and `left`/`right` after a match |
| `ThreeSumClosest.FindClosestSum` (medium) | Sort + fix one + Two Pointers, return the closest sum to a target | 30 min | | | Same loop as `ThreeSum`, no skipping repeats; start `best` with the first 3 sorted numbers |
| `UniqueCharacters.IsUnique` (easy) | Seen set | 10 min | 30 min | ✅ | First exercise of a new pattern. Special case for `""`/1 char not needed; `!seen.Add(c)` = check + add |
| `UniqueCharacters.IsUniqueNoExtraSpace` (easy) | Compare every pair | 15 min | 12 min | ✅ | First one under the expected time. `j = i + 1`: never compare a char with itself, never compare a pair twice |
| `FirstUniqueCharacter.FindIndex` (easy) | Frequency count, 2 passes | 15 min | 30 min | ✅ | Unique means count `== 1`, not `> 1`. Walk the STRING in pass 2 (not the dictionary) to get the first one |
| `ValidAnagram.IsAnagram` (easy) | Frequency count, +1/-1 | 15 min | 20 min | ✅ (after fix) | A new count starts at **1**, not at the index `i`. When looping over 2 strings, check each loop reads the right one (copy-paste bug) |
| `RansomNote.CanConstruct` (easy) | Frequency count, use up | 15 min | 20 min | ❌ | `null` checks go FIRST: calling `.Trim()` / `.Length` on `null` crashes. Too many special cases caused the bugs; the main loop already handled `""` |
| `LongestSubstringWithoutRepeating.LengthOfLongest` (medium) | Sliding window + seen set | 15 min | | | |
| `MaximumUniqueSubarraySum.MaxSum` (medium) | Sliding window + seen set + running sum | 15 min | 20 min | ❌ | `right` GROWS the window (outer `for`, `Add(numbers[right])`, `sum +=`); `left` SHRINKS it (inner `while`, `Remove(numbers[left])`, `sum -=`, `left++`). Swapping them crashes. `=+` is not `+=`. `null` check first |
| `MaximumSumDistinctSubarrayOfLengthK.MaxSum` (medium) | Sliding window (fixed size k) + seen set + running sum | 15-20 min | | | Third round of the window: also shrink when full (`right - left == k`), count best only at size k |
| `LongestUniqueNumbers.LengthOfLongest` (medium) | Sliding window + seen set (rep 1) | 10 min | 15 min | ✅ 9/10 | First clean window: 10/10 on the first run. The skeleton stuck once nothing else changed |
| `LongestUniqueWords.LengthOfLongest` (medium) | Sliding window + seen set (rep 2) | 10-15 min | | | Same skeleton, `Split(' ')` first, loop over words |
| `LongestUniqueSubstring.Find` (medium) | Sliding window + seen set (rep 3) | 15 min | | ❌ | Same skeleton, return the piece: `bestStart` + `Substring(start, length)`. Swapped `left++`/`right++` again (as in `MaximumUniqueSubarraySum`): `right` grows (last line, always), `left` shrinks (inner while only). Never build the answer from a HashSet: no order |
| `LongestUniqueSongs.Find` (medium) | Sliding window + seen set (rep of `LongestUniqueSubstring`) | 15 min | | | Same skeleton on a `List<string>`: `.Count`, return `GetRange(bestStart, best)` (start + length, like `Substring`) |
| `LongestSubstringKDistinct.LengthOfLongest` (medium) | Sliding window + frequency count | 20 min | | | LATER (after the 3 reps). Set → `Dictionary<char,int>`; add first, then shrink while `Count > k`; remove a key when its count hits 0 |
| `GroupAnagrams.Group` (medium) | Grouping with a Dictionary | 15 min | | ✅ (after reference) | Result type is `List<IList<string>>`, not `List<List<string>>`. No HashSet/while: one loop, key = sorted letters, `ContainsKey` -> new list -> `Add` |
| `GroupAnagramNames.Group` (medium) | Grouping with a Dictionary (rep 1 of `GroupAnagrams`) | 15 min | | | Same skeleton on a `List<string>` |
| `GroupAnagramWords.Group` (medium) | Grouping with a Dictionary (rep 2 of `GroupAnagrams`) | 15 min | | | Same skeleton, `Split(' ')` first |
| `GroupDigitAnagrams.Group` (medium) | Grouping with a Dictionary (rep 3 of `GroupAnagrams`) | 15 min | | | Same skeleton on `int[]`: key = sorted digits (`ToString()`), values are `int` |
| `GroupAnagramNicknames.Group` (medium) | Grouping with a Dictionary (rep 4 of `GroupAnagrams`) | 15 min | | | Same skeleton on `List<Person>`, word = `person.Name` |
| `GroupAnagramPeople.Group` (medium) | Grouping with a Dictionary (rep 5 of `GroupAnagrams`) | 15 min | | | Same skeleton, groups hold the `Person`; key still from `person.Name` |
| `AssignCookies.MaxContentChildren` (easy) | Greedy: sort + two pointers | 15 min | | | Step back from `ContainerWithMostWater` to learn greedy on a simpler problem |
| `BoatsToSavePeople.MinBoats` (medium) | Greedy: sort + opposite-end pointers | 15 min | | | Second round of "decide which pointer moves", like `MaxArea` |
| `EmailGenerator.Generate` (hard) | Frequency count (repeat number) + string parsing | 60 → 30 min | 90 min | ✅ 6/10 | Needed help 3 times; see "Common mistakes" in the Seen set section. Counter: in the dictionary? yes -> add 1, no -> put 1. Count 1 = no number, 2+ = add it |
| `UsernameGenerator.Generate` (hard) | Seen set + Dictionary "next number to try" | 60 min | | | Practice for `EmailGenerator`: taken usernames mean count + 1 isn't enough, loop to the smallest free number |
| `StringCompression.Compress` (easy) | Two pointers, group window | 15 min | | | base: `string`, group window `start`/`end` |
| `CompressChars.Compress` (easy) | Two pointers, group window (rep 1) | 15 min | | | `char[]` |
| `CompressNumbers.Compress` (easy) | Two pointers, group window (rep 2) | 15 min | | | `int[]` |
| `CompressNumberList.Compress` (easy) | Two pointers, group window (rep 3) | 15 min | | | `List<int>` (`.Count`) |
| `CompressWordList.Compress` (easy) | Two pointers, group window (rep 4) | 15 min | | | `List<string>` (`.Count`) |
| `CompressWords.Compress` (easy) | Two pointers, group window (rep 5) | 15 min | | | sentence + `Split(' ')` |

**Suggested order** (each one reuses the one before it):
`ReverseOnlyLetters` → `ReverseVowels` → `ValidPalindromeOneDeletion` → reps with the identical skeleton: `ValidPalindromeChars` → `ValidPalindromeNumbers` → `ValidPalindromeNumberList` → `ValidPalindromeWords` → `ValidPalindromePeople` → `ValidPalindromeSkipAndDelete`
and `ContainerWithMostWater` → `TrappingRainWater`
and `IsSumPairEqualToTarget` (Samples) + `Sample2Refactor` → `ThreeSum` → `ThreeSumClosest`.

Seen set / frequency count:
`UniqueCharacters` → `FirstUniqueCharacter` → `ValidAnagram` → `RansomNote` → `LongestSubstringWithoutRepeating` → reps with the identical skeleton: `LongestUniqueNumbers` → `LongestUniqueWords` → `LongestUniqueSubstring` → `LongestUniqueSongs` → `MaximumUniqueSubarraySum` → `MaximumSumDistinctSubarrayOfLengthK` → (later) `LongestSubstringKDistinct` → `GroupAnagrams` → reps with the identical skeleton: `GroupAnagramNames` → `GroupAnagramWords` → `GroupDigitAnagrams` → `GroupAnagramNicknames` → `GroupAnagramPeople`
→ `EmailGenerator` → `UsernameGenerator` (hard, ~1 hour each).

Group window (`start` / `end`):
`StringCompression` → `CompressChars` → `CompressNumbers` → `CompressNumberList` → `CompressWordList` → `CompressWords` (all reps keep the same skeleton).

Greedy (sort, then take the best local choice and never undo it):
`AssignCookies` → `BoatsToSavePeople` → back to `ContainerWithMostWater` → `TrappingRainWater`.
