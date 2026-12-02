using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class GroupAnagramNamesTest
    {
        GroupAnagramNames groupAnagramNames;

        [SetUp]
        public void Setup()
        {
            groupAnagramNames = new GroupAnagramNames();
        }

        // Groups can come in any order, and the names inside a group too.
        // Expected groups are written as "name,name|name" and compared after sorting.
        [TestCase(new[] { "mary", "army", "tom", "myra", "mot", "bob" }, "army,mary,myra|bob|mot,tom")]
        [TestCase(new[] { "lia", "ali", "ail", "zoe" }, "ail,ali,lia|zoe")]
        [TestCase(new[] { "ana", "naa", "Ana" }, "Ana|ana,naa")]
        [TestCase(new[] { "bob", "bob", "bob" }, "bob,bob,bob")]
        [TestCase(new[] { "ana", "bob", "eva" }, "ana|bob|eva")]
        [TestCase(new[] { "eva" }, "eva")]
        [TestCase(new[] { "" }, "")]
        public void ShouldGroupAnagramNames(string[] names, string output)
        {
            Assert.AreEqual(output, Normalize(groupAnagramNames.Group(names.ToList())));
        }

        [Test]
        public void ShouldReturnOneGroupWithEmptyName()
        {
            Assert.AreEqual(1, groupAnagramNames.Group(new List<string> { "" }).Count);
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsEmpty()
        {
            Assert.IsEmpty(groupAnagramNames.Group(new List<string>()));
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsNull()
        {
            Assert.IsEmpty(groupAnagramNames.Group(null));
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
