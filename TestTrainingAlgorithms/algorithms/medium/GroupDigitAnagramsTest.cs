using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class GroupDigitAnagramsTest
    {
        GroupDigitAnagrams groupDigitAnagrams;

        [SetUp]
        public void Setup()
        {
            groupDigitAnagrams = new GroupDigitAnagrams();
        }

        // Groups can come in any order, and the numbers inside a group too.
        // Expected groups are written as "n,n|n" and compared after sorting (as text).
        [TestCase(new[] { 123, 321, 45, 213, 54, 7 }, "123,213,321|45,54|7")]
        [TestCase(new[] { 102, 210, 120, 99 }, "102,120,210|99")]
        [TestCase(new[] { 10, 1 }, "1|10")]
        [TestCase(new[] { 11, 11, 11 }, "11,11,11")]
        [TestCase(new[] { 12, 34, 56 }, "12|34|56")]
        [TestCase(new[] { 5 }, "5")]
        [TestCase(new[] { 0 }, "0")]
        public void ShouldGroupDigitAnagrams(int[] numbers, string output)
        {
            Assert.AreEqual(output, Normalize(groupDigitAnagrams.Group(numbers)));
        }

        [Test]
        public void ShouldReturnEmptyWhenInputIsEmpty()
        {
            Assert.IsEmpty(groupDigitAnagrams.Group(new int[0]));
        }

        [Test]
        public void ShouldReturnEmptyWhenInputIsNull()
        {
            Assert.IsEmpty(groupDigitAnagrams.Group(null));
        }

        private static string Normalize(IList<IList<int>> groups)
        {
            var sortedGroups = groups
                .Select(g => string.Join(",", g.Select(n => n.ToString()).OrderBy(n => n, StringComparer.Ordinal)))
                .OrderBy(g => g, StringComparer.Ordinal);
            return string.Join("|", sortedGroups);
        }
    }
}
