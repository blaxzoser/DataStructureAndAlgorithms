using NUnit.Framework;
using TrainingAlgorithms.algorithms.easy;

namespace TestTrainingAlgorithms.algorithms.easy
{
    public class StringCompressionTest
    {
        private StringCompression stringCompression;

        [SetUp]
        public void Setup()
        {
            stringCompression = new StringCompression();
        }

        [TestCase("aabcccccaaa", "a2b1c5a3")]
        [TestCase("aaa", "a3")]
        [TestCase("aaabbb", "a3b3")]
        [TestCase("aabbb", "a2b3")]
        [TestCase("abc", "abc")]
        [TestCase("aa", "aa")]
        [TestCase("a", "a")]
        [TestCase("aaAAA", "a2A3")]
        [TestCase("", "")]
        public void ShouldCompress(string input, string output)
        {
            Assert.AreEqual(output, stringCompression.Compress(input));
        }

        [Test]
        public void ShouldReturnNullForNull()
        {
            Assert.IsNull(stringCompression.Compress(null));
        }
    }
}
