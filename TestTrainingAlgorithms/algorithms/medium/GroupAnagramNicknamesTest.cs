using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;
using TrainingAlgorithms.POCOS;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class GroupAnagramNicknamesTest
    {
        GroupAnagramNicknames groupAnagramNicknames;

        [SetUp]
        public void Setup()
        {
            groupAnagramNicknames = new GroupAnagramNicknames();
        }

        // Groups can come in any order, and the names inside a group too.
        // Expected groups are written as "name,name|name" and compared after sorting.
        [TestCase(new[] { "amy", "may", "tom", "yam", "mot", "bob" }, "amy,may,yam|bob|mot,tom")]
        [TestCase(new[] { "eva", "ave", "vea", "zoe" }, "ave,eva,vea|zoe")]
        [TestCase(new[] { "ana", "naa", "Ana" }, "Ana|ana,naa")]
        [TestCase(new[] { "bob", "bob" }, "bob,bob")]
        [TestCase(new[] { "ana", "bob", "eva" }, "ana|bob|eva")]
        [TestCase(new[] { "eva" }, "eva")]
        [TestCase(new[] { "" }, "")]
        public void ShouldGroupAnagramNicknames(string[] names, string output)
        {
            Assert.AreEqual(output, Normalize(groupAnagramNicknames.Group(ToPeople(names))));
        }

        [Test]
        public void ShouldReturnOneGroupWithEmptyName()
        {
            Assert.AreEqual(1, groupAnagramNicknames.Group(ToPeople(new[] { "" })).Count);
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsEmpty()
        {
            Assert.IsEmpty(groupAnagramNicknames.Group(new List<Person>()));
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsNull()
        {
            Assert.IsEmpty(groupAnagramNicknames.Group(null));
        }

        private static List<Person> ToPeople(string[] names) =>
            names.Select(n => new Person(n, 30, "Lima")).ToList();

        private static string Normalize(IList<IList<string>> groups)
        {
            var sortedGroups = groups
                .Select(g => string.Join(",", g.OrderBy(w => w, StringComparer.Ordinal)))
                .OrderBy(g => g, StringComparer.Ordinal);
            return string.Join("|", sortedGroups);
        }
    }
}
