using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;
using TrainingAlgorithms.POCOS;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class ValidPalindromePeopleTest
    {
        ValidPalindromePeople validPalindrome;

        [SetUp]
        public void Setup()
        {
            validPalindrome = new ValidPalindromePeople();
        }

        // Only the Name is compared: ToPeople gives everybody a different age and city.
        [TestCase(new[] { "Ana", "Bob", "Ana" }, true)]
        [TestCase(new[] { "Ana", "Bob", "Eva", "Ana" }, true)]
        [TestCase(new[] { "Eva", "Dan", "Dan", "Eva", "Eva" }, true)]
        [TestCase(new[] { "Max", "Eva", "Eva", "Eva", "Eva" }, true)]
        [TestCase(new[] { "Eva", "Eva", "Eva", "Eva", "Max" }, true)]
        [TestCase(new[] { "Ana", "Bob" }, true)]
        [TestCase(new[] { "Ana" }, true)]
        [TestCase(new string[] { }, true)]
        [TestCase(new[] { "Ana", "Bob", "Eva" }, false)]
        [TestCase(new[] { "Ana", "Bob", "Eva", "Dan", "Ana" }, false)]
        public void ShouldCheckPalindromeWithOneDeletion(string[] names, bool output)
        {
            Assert.AreEqual(output, validPalindrome.CanBePalindrome(ToPeople(names)));
        }

        [Test]
        public void ShouldNotChangeTheList()
        {
            var people = ToPeople(new[] { "Ana", "Bob", "Eva", "Ana" });

            validPalindrome.CanBePalindrome(people);

            Assert.AreEqual(4, people.Count);
        }

        [Test]
        public void ShouldReturnFalseWhenListIsNull()
        {
            Assert.IsFalse(validPalindrome.CanBePalindrome(null));
        }

        private static List<Person> ToPeople(string[] names) =>
            names.Select((n, i) => new Person(n, 20 + i, "City" + i)).ToList();
    }
}
