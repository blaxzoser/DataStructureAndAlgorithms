using NUnit.Framework;
using TrainingAlgorithms.algorithms.easy;

namespace TestTrainingAlgorithms.algorithms.easy
{
    public class CompressCharsTest
    {
        private CompressChars compressChars;

        [SetUp]
        public void Setup()
        {
            compressChars = new CompressChars();
        }

        [TestCase(new char[] { 'a', 'a', 'b', 'c', 'c', 'c', 'c', 'c', 'a', 'a', 'a' }, "a2b1c5a3")]
        [TestCase(new char[] { 'a', 'a', 'a' }, "a3")]
        [TestCase(new char[] { 'a', 'a', 'a', 'b', 'b', 'b' }, "a3b3")]
        [TestCase(new char[] { 'a', 'a', 'b', 'b', 'b' }, "a2b3")]
        [TestCase(new char[] { 'a', 'b', 'c' }, "abc")]
        [TestCase(new char[] { 'a', 'a' }, "aa")]
        [TestCase(new char[] { 'a' }, "a")]
        [TestCase(new char[] { 'a', 'a', 'A', 'A', 'A' }, "a2A3")]
        [TestCase(new char[0], "")]
        public void ShouldCompress(char[] input, string output)
        {
            Assert.AreEqual(output, compressChars.Compress(input));
        }

        [Test]
        public void ShouldReturnNullForNull()
        {
            Assert.IsNull(compressChars.Compress(null));
        }
    }
}
