using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class GroupAnagramWordsTest
    {
        GroupAnagramWords groupAnagramWords;

        [SetUp]
        public void Setup()
        {
            groupAnagramWords = new GroupAnagramWords();
        }

        // Groups can come in any order, and the words inside a group too.
        // Expected groups are written as "word,word|word" and compared after sorting.
        [TestCase("listen silent tan enlist nat bat", "bat|enlist,listen,silent|nat,tan")]
        [TestCase("abc bca cab xyz", "abc,bca,cab|xyz")]
        [TestCase("ab ba Ab", "Ab|ab,ba")]
        [TestCase("evil vile live veil", "evil,live,veil,vile")]
        [TestCase("the cat sat", "cat|sat|the")]
        [TestCase("a", "a")]
        public void ShouldGroupAnagramWords(string sentence, string output)
        {
            Assert.AreEqual(output, Normalize(groupAnagramWords.Group(sentence)));
        }

        [Test]
        public void ShouldReturnEmptyWhenSentenceIsEmpty()
        {
            Assert.IsEmpty(groupAnagramWords.Group(""));
        }

        [Test]
        public void ShouldReturnEmptyWhenSentenceIsNull()
        {
            Assert.IsEmpty(groupAnagramWords.Group(null));
        }

        private static string Normalize(IList<IList<string>> groups)
        {
            var sortedGroups = groups
                .Select(g => string.Join(",", g.OrderBy(w => w, StringComparer.Ordinal)))
                .OrderBy(g => g, StringComparer.Ordinal);
            return string.Join("|", sortedGroups);
        }
    }
}
