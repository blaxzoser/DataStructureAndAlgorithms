using NUnit.Framework;
using System.Collections.Generic;
using TrainingAlgorithms.algorithms.easy;

namespace TestTrainingAlgorithms.algorithms.easy
{
    public class CompressNumberListTest
    {
        private CompressNumberList compressNumberList;

        [SetUp]
        public void Setup()
        {
            compressNumberList = new CompressNumberList();
        }

        [TestCase(new int[] { 7, 7, 4, 9, 9, 9, 9, 9, 7, 7, 7 }, "72419573")]
        [TestCase(new int[] { 7, 7, 7 }, "73")]
        [TestCase(new int[] { 7, 7, 7, 4, 4, 4 }, "7343")]
        [TestCase(new int[] { 7, 7, 4, 4, 4 }, "7243")]
        [TestCase(new int[] { 7, 4, 9 }, "749")]
        [TestCase(new int[] { 7, 7 }, "77")]
        [TestCase(new int[] { 7 }, "7")]
        [TestCase(new int[] { 7, 7, 2, 2, 2 }, "7223")]
        [TestCase(new int[0], "")]
        public void ShouldCompress(int[] input, string output)
        {
            Assert.AreEqual(output, compressNumberList.Compress(new List<int>(input)));
        }

        [Test]
        public void ShouldReturnNullForNull()
        {
            Assert.IsNull(compressNumberList.Compress(null));
        }
    }
}
