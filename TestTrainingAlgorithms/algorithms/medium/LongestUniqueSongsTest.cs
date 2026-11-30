using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class LongestUniqueSongsTest
    {
        LongestUniqueSongs longestUniqueSongs;

        [SetUp]
        public void Setup()
        {
            longestUniqueSongs = new LongestUniqueSongs();
        }

        [TestCase(new[] { "Hello", "Halo", "Yellow", "Hello", "Halo", "Yellow", "Halo", "Halo" }, new[] { "Hello", "Halo", "Yellow" })]
        [TestCase(new[] { "Halo", "Halo", "Halo", "Halo", "Halo" }, new[] { "Halo" })]
        [TestCase(new[] { "Perfect", "Wonderwall", "Wonderwall", "Karma", "Numb", "Wonderwall" }, new[] { "Wonderwall", "Karma", "Numb" })]
        [TestCase(new[] { "Hello", "Halo", "Halo", "Hello" }, new[] { "Hello", "Halo" })]
        [TestCase(new[] { "Faded", "Vogue", "Faded", "Creep" }, new[] { "Vogue", "Faded", "Creep" })]
        [TestCase(new[] { "Hello", "Hello", "Halo" }, new[] { "Hello", "Halo" })]
        [TestCase(new[] { "Hello", "Halo", "Yellow", "Faded", "Numb", "Creep" }, new[] { "Hello", "Halo", "Yellow", "Faded", "Numb", "Creep" })]
        [TestCase(new[] { "Halo", "halo" }, new[] { "Halo", "halo" })]
        [TestCase(new[] { "Hello" }, new[] { "Hello" })]
        [TestCase(new string[0], new string[0])]
        public void ShouldFindLongestStretchOfUniqueSongs(string[] songs, string[] output)
        {
            CollectionAssert.AreEqual(output, longestUniqueSongs.Find(songs.ToList()));
        }

        [Test]
        public void ShouldReturnEmptyWhenSongsIsNull()
        {
            CollectionAssert.IsEmpty(longestUniqueSongs.Find(null));
        }
    }
}
