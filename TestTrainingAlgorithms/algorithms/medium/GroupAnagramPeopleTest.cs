using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;
using TrainingAlgorithms.POCOS;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class GroupAnagramPeopleTest
    {
        GroupAnagramPeople groupAnagramPeople;

        [SetUp]
        public void Setup()
        {
            groupAnagramPeople = new GroupAnagramPeople();
        }

        // Groups can come in any order, and the people inside a group too.
        // Expected groups are written by NAME as "name,name|name" and compared after sorting.
        [TestCase(new[] { "dan", "and", "lia", "nad", "ali", "max" }, "ali,lia|and,dan,nad|max")]
        [TestCase(new[] { "sam", "mas", "Sam" }, "Sam|mas,sam")]
        [TestCase(new[] { "eva", "eva" }, "eva,eva")]
        [TestCase(new[] { "ana", "bob", "eva" }, "ana|bob|eva")]
        [TestCase(new[] { "eva" }, "eva")]
        [TestCase(new[] { "" }, "")]
        public void ShouldGroupAnagramPeople(string[] names, string output)
        {
            Assert.AreEqual(output, Normalize(groupAnagramPeople.Group(ToPeople(names))));
        }

        [Test]
        public void ShouldKeepTheSamePersonObjects()
        {
            var dan = new Person("dan", 25, "Lima");
            var ana = new Person("ana", 40, "Cusco");
            var nad = new Person("nad", 31, "Piura");

            var groups = groupAnagramPeople.Group(new List<Person> { dan, ana, nad });
            var danGroup = groups.Single(g => g.Contains(dan));

            Assert.AreEqual(2, groups.Count);
            Assert.AreEqual(2, danGroup.Count);
            Assert.IsTrue(danGroup.Contains(nad));
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsEmpty()
        {
            Assert.IsEmpty(groupAnagramPeople.Group(new List<Person>()));
        }

        [Test]
        public void ShouldReturnEmptyWhenListIsNull()
        {
            Assert.IsEmpty(groupAnagramPeople.Group(null));
        }

        private static List<Person> ToPeople(string[] names) =>
            names.Select(n => new Person(n, 30, "Lima")).ToList();

        private static string Normalize(IList<IList<Person>> groups)
        {
            var sortedGroups = groups
                .Select(g => string.Join(",", g.Select(p => p.Name).OrderBy(n => n, StringComparer.Ordinal)))
                .OrderBy(g => g, StringComparer.Ordinal);
            return string.Join("|", sortedGroups);
        }
    }
}
