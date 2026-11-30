# Graph Report - DataStructureAndAlgorithms  (2026-11-30)

## Corpus Check
- 145 files · ~72,528 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 3 file(s) not represented in the graph (top: (none) 3)

## Summary
- 1158 nodes · 2811 edges · 81 communities (36 shown, 45 thin omitted)
- Extraction: 77% EXTRACTED · 23% INFERRED · 0% AMBIGUOUS · INFERRED: 638 edges (avg confidence: 0.88)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `dc29ed9c`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StringProblemsTest
- nunit_framework
- ChatGPTTest
- nunit_framework
- AVL & BST Trees
- Samples.algorithms
- QuickSort
- OtherTest
- Stack
- GroupByExercises
- Value vs Reference Types
- TestTrainingAlgorithms.csproj
- Max Heap
- Dynamic Array
- Linked List
- Arrays & Strings (CtCI)
- ThreeSum
- Loop Patterns
- Hash Table
- ArrayFind Approaches
- Two Pointers Technique
- Console Entry Point
- Main Project File
- TestCase
- LINQ Cheat Sheet
- TrappingRainWaterTest
- Employee
- SkipExercises
- GroupByExercisesTest
- Progress Log
- City
- system
- TrainingAlgorithms.algorithms.easy
- Person
- GroupAnagramsTest
- system_collections_generic
- ContainsExercisesTest
- Test.csproj
- Order
- Easy
- RansomNoteTest
- Medium
- ReverseVowels
- WhereExercises
- ThreeSumClosest
- StringProblems
- ValidPalindromeOneDeletionTest
- List
- Medium
- FibonacciTest
- BubbleSort
- system_text
- LongestSubstringWithoutRepeatingTest
- MergeSort
- Recursion
- ValidAnagramTest
- FirstUniqueCharacterTest
- ReverseOnlyLettersTest
- ArrayDouble
- MaximumUniqueSubarraySumTest
- Half-Reverse Palindrome Number Trick
- CodeWars
- BoatsToSavePeople
- AssignCookiesTest
- LongestUniqueNumbersTest
- LongestUniqueSubstringTest
- LongestUniqueWordsTest
- LongestUniqueSongsTest

## God Nodes (most connected - your core abstractions)
1. `StringProblemsTest` - 65 edges
2. `GroupByExercisesTest` - 57 edges
3. `GroupByExercises` - 33 edges
4. `SelectManyExercisesTest` - 31 edges
5. `GroupBy — [GroupByExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/GroupByExercisesTest.cs)` - 29 edges
6. `TrainingAlgorithms.algorithms.medium` - 26 edges
7. `Person` - 26 edges
8. `Node` - 22 edges
9. `MaxIntHeap` - 21 edges
10. `BinarySearchTree` - 20 edges

## Surprising Connections (you probably didn't know these)
- `1. Which one is it?` --references--> `ReverseOnlyLetters`  [INFERRED]
  TwoPointersAndSlidingWindow.md → TrainingAlgorithms/algorithms/easy/ReverseOnlyLetters.cs
- `1. Which one is it?` --references--> `ReverseVowels`  [INFERRED]
  TwoPointersAndSlidingWindow.md → TrainingAlgorithms/algorithms/easy/ReverseVowels.cs
- `Medium` --references--> `ThreeSum`  [INFERRED]
  docs/trackingTestTrainingAlgorithms.md → TrainingAlgorithms/algorithms/hard/ThreeSum.cs
- `1. Which one is it?` --references--> `ThreeSum`  [INFERRED]
  TwoPointersAndSlidingWindow.md → TrainingAlgorithms/algorithms/hard/ThreeSum.cs
- `2d. Decide which pointer moves (no inner whiles)` --references--> `BoatsToSavePeople`  [INFERRED]
  TwoPointersAndSlidingWindow.md → TrainingAlgorithms/algorithms/medium/BoatsToSavePeople.cs

## Import Cycles
- None detected.

## Hyperedges (group relationships)
- **Two Pointer Pattern Family** — docs_cheatsheet_two_pointers_opposite_ends, docs_cheatsheet_two_pointers_skip, docs_cheatsheet_two_pointers_skip_swap [EXTRACTED 1.00]
- **Palindrome Exercise Series** — docs_cheatsheet_palindrome_ispalindrome, docs_cheatsheet_palindrome_isvalidpalindrome, docs_cheatsheet_palindrome_sample2refactor, docs_cheatsheet_palindrome_ispalindromenumber [INFERRED 0.85]

## Communities (81 total, 45 thin omitted)

### Community 2 - "ChatGPTTest"
Cohesion: 0.11
Nodes (5): Person, Age, Name, ChatGPT, ChatGPTTest

### Community 4 - "AVL & BST Trees"
Cohesion: 0.09
Nodes (15): AVLTree, Node, Height, Key, Left, Right, BinarySearchTree, Root (+7 more)

### Community 7 - "OtherTest"
Cohesion: 0.07
Nodes (6): Compressor, Palindrome, StringDuplicates, Parangram, StringMerger, OtherTest

### Community 8 - "Stack"
Cohesion: 0.10
Nodes (12): Node, Data, Next, Queue, Node, Data, Next, Stack (+4 more)

### Community 9 - "GroupByExercises"
Cohesion: 0.11
Nodes (3): 12. Progress log, GroupBy — [GroupByExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/GroupByExercisesTest.cs), GroupByExercises

### Community 10 - "Value vs Reference Types"
Cohesion: 0.13
Nodes (9): System.Runtime.CompilerServices, Samples.memory, PersonClass, Age, Name, PersonRecord, ValuesTypeVsReferenceType, IsExternalInit (+1 more)

### Community 11 - "TestTrainingAlgorithms.csproj"
Cohesion: 0.10
Nodes (16): netstandard2.0, Microsoft.NET.Sdk, netcoreapp3.1, Microsoft.NET.Test.Sdk (16.5.0), NUnit (3.12.0), NUnit3TestAdapter (3.16.1), Microsoft.NET.Sdk, netcoreapp3.1 (+8 more)

### Community 12 - "Max Heap"
Cohesion: 0.21
Nodes (3): MaxIntHeap, Items, MaxIntHeapTest

### Community 13 - "Dynamic Array"
Cohesion: 0.22
Nodes (4): DynamicArray, IsEmpty, Size, DynamicArrayTest

### Community 14 - "Linked List"
Cohesion: 0.22
Nodes (5): LinkedList, Node, Data, Next, LinkedListTest

### Community 15 - "Arrays & Strings (CtCI)"
Cohesion: 0.16
Nodes (4): PermutationDetector, UniqueCharacters, UrlConverter, ArraysAndStringsTest

### Community 16 - "ThreeSum"
Cohesion: 0.25
Nodes (6): ThreeSumTest, ThreeSum, 2. Two pointers, 2b. + Skip (the 2 inner whiles), 2c. + Skip + Swap, 2d. Decide which pointer moves (no inner whiles)

### Community 18 - "Hash Table"
Cohesion: 0.24
Nodes (6): HashEntry, Key, Next, Value, HashTable, HashTableTest

### Community 20 - "Two Pointers Technique"
Cohesion: 0.23
Nodes (4): Samples.technics.basic, Test.techicsTest.easyTest, TwoPointers, TwoPointersTest

### Community 24 - "LINQ Cheat Sheet"
Cohesion: 0.06
Nodes (29): 10. Pitfalls checklist, 11. Time / Space quick guide, 1. Which operator do I need?, 2. Where — filter, 3. First / FirstOrDefault — take one, 4. Contains / Any / All — yes/no, 5. Skip / Take / SkipWhile / TakeWhile — slices, 6. OrderBy / ThenBy — sort and break ties (+21 more)

### Community 25 - "TrappingRainWaterTest"
Cohesion: 0.08
Nodes (13): TrainingAlgorithms.algorithms.hard, TestTrainingAlgorithms.algorithms.hard, Hard, Summary, Tracking: TestTrainingAlgorithms, EmailGeneratorTest, TrappingRainWaterTest, UsernameGeneratorTest (+5 more)

### Community 26 - "Employee"
Cohesion: 0.12
Nodes (7): ThenBy / ThenByDescending — [ThenByExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/ThenByExercisesTest.cs), ThenByExercisesTest, ThenByExercises, Employee, Department, Name, Salary

### Community 27 - "SkipExercises"
Cohesion: 0.13
Nodes (5): Skip / Take / SkipWhile / TakeWhile — [SkipExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/SkipExercisesTest.cs), UniqueCharactersTest, SkipExercisesTest, UniqueCharacters, SkipExercises

### Community 29 - "Progress Log"
Cohesion: 0.18
Nodes (13): Algorithms Cheat Sheet, C# Quick Reference (Strings, Chars, Loops), LINQ Allocation Cost, Palindrome.IsPalindrome, Palindrome.IsValidPalindrome, Palindrome.Sample2Refactor, Progress Log, ReverseOnlyLetters.Reverse (+5 more)

### Community 30 - "City"
Cohesion: 0.21
Nodes (4): City, Country, IsCapital, Name

### Community 31 - "system"
Cohesion: 0.15
Nodes (3): Test.leetcode, Samples.questions.leetcode.array, TrainingAlgorithms.algorithms.medium

### Community 33 - "Person"
Cohesion: 0.15
Nodes (7): First / FirstOrDefault — [FirstExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/FirstExercisesTest.cs), FirstExercisesTest, FirstExercises, Person, Age, City, Name

### Community 35 - "system_collections_generic"
Cohesion: 0.17
Nodes (4): TrainingLambdasAndLinq.lambdasAndLinq.easy, Test.questions.lamdas, TestTrainingLambdasAndLinq.lambdasAndLinq.easy, TrainingLambdasAndLinq.POCOS

### Community 36 - "ContainsExercisesTest"
Cohesion: 0.13
Nodes (3): Contains / Any / All — [ContainsExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/ContainsExercisesTest.cs), ContainsExercisesTest, ContainsExercises

### Community 37 - "Test.csproj"
Cohesion: 0.14
Nodes (5): netcoreapp3.1, Microsoft.NET.Test.Sdk (16.5.0), NUnit (3.12.0), NUnit3TestAdapter (3.16.1), Microsoft.NET.Sdk

### Community 38 - "Order"
Cohesion: 0.29
Nodes (4): Order, Customer, Id, Products

### Community 39 - "Easy"
Cohesion: 0.18
Nodes (3): PalindromeTest, Palindrome, 2a. Opposite ends (basic)

### Community 42 - "Medium"
Cohesion: 0.23
Nodes (5): LongestSubstringKDistinctTest, MaximumSumDistinctSubarrayOfLengthKTest, LongestSubstringKDistinct, MaximumSumDistinctSubarrayOfLengthK, 3. Sliding window

### Community 43 - "ReverseVowels"
Cohesion: 0.36
Nodes (3): Easy, ReverseVowelsTest, ReverseVowels

### Community 44 - "WhereExercises"
Cohesion: 0.18
Nodes (7): Easy, Rounds, Summary, Tracking: TestTrainingLambdasAndLinq, Where — [WhereExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/WhereExercisesTest.cs), WhereExercisesTest, WhereExercises

### Community 49 - "List"
Cohesion: 0.17
Nodes (9): SelectMany — [SelectManyExercisesTest.cs](../TestTrainingLambdasAndLinq/lambdasAndLinq/easy/SelectManyExercisesTest.cs), SelectManyExercises, Customer, City, Name, Orders, Student, Courses (+1 more)

### Community 50 - "Medium"
Cohesion: 0.48
Nodes (3): Medium, ContainerWithMostWaterTest, ContainerWithMostWater

### Community 51 - "FibonacciTest"
Cohesion: 0.39
Nodes (3): FibonacciMemoized, FibonacciNaive, FibonacciTest

### Community 53 - "system_text"
Cohesion: 0.09
Nodes (8): Samples.questions.lambdas, Samples.questions.interviews, Samples.questions.recursive, Samples.questions.arraysAndStrings, Test.algorithms.questions, Samples.POCOS, Kata, RemoveDuplicates

### Community 69 - "Half-Reverse Palindrome Number Trick"
Cohesion: 0.40
Nodes (3): Edge-Case Checklist, Integer Overflow (int.MaxValue), Palindrome.IsPalindromeNumber

### Community 71 - "BoatsToSavePeople"
Cohesion: 0.25
Nodes (6): BoatsToSavePeopleTest, BoatsToSavePeople, 1. Which one is it?, 4. Tricky cases, 5. Your common mistakes (check before running the tests), Cheat Sheet: Two Pointers and Sliding Window

## Knowledge Gaps
- **67 isolated node(s):** `netcoreapp3.1`, `Microsoft.NET.Sdk`, `Name`, `Age`, `netstandard2.0` (+62 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 124 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **45 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `SelectManyExercisesTest` connect `TestCase` to `List`, `system_collections_generic`, `City`?**
  _High betweenness centrality (0.039) - this node is a cross-community bridge._
- **What connects `netcoreapp3.1`, `Microsoft.NET.Sdk`, `Name` to the rest of the system?**
  _67 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `StringProblemsTest` be split into smaller, more focused modules?**
  _Cohesion score 0.13768115942028986 - nodes in this community are weakly interconnected._
- **Why does `12. Progress log` connect `GroupByExercises` to `Person`, `ContainsExercisesTest`, `WhereExercises`, `.DealCards`, `List`, `LINQ Cheat Sheet`, `Employee`, `SkipExercises`, `GroupByExercisesTest`?**
  _High betweenness centrality (0.034) - this node is a cross-community bridge._
- **Should `ChatGPTTest` be split into smaller, more focused modules?**
  _Cohesion score 0.11 - nodes in this community are weakly interconnected._
- **Why does `LINQ Cheat Sheet` connect `LINQ Cheat Sheet` to `GroupByExercises`?**
  _High betweenness centrality (0.029) - this node is a cross-community bridge._
- **Should `AVL & BST Trees` be split into smaller, more focused modules?**
  _Cohesion score 0.09019607843137255 - nodes in this community are weakly interconnected._