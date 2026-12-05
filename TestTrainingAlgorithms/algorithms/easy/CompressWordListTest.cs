using NUnit.Framework;
using System.Collections.Generic;
using TrainingAlgorithms.algorithms.easy;

namespace TestTrainingAlgorithms.algorithms.easy
{
    public class CompressWordListTest
    {
        private CompressWordList compressWordList;

        [SetUp]
        public void Setup()
        {
            compressWordList = new CompressWordList();
        }

        [TestCase(new string[] { "go", "go", "up", "no", "no", "no", "no", "no", "go", "go", "go" }, "go2up1no5go3")]
        [TestCase(new string[] { "go", "go", "go" }, "go3")]
        [TestCase(new string[] { "go", "go", "go", "up", "up", "up" }, "go3up3")]
        [TestCase(new string[] { "go", "go", "up", "up", "up" }, "go2up3")]
        [TestCase(new string[] { "go", "up", "no" }, "goupno")]
        [TestCase(new string[] { "go", "go" }, "go2")]
        [TestCase(new string[] { "go" }, "go")]
        [TestCase(new string[] { "go", "go", "GO", "GO", "GO" }, "go2GO3")]
        [TestCase(new string[0], "")]
        public void ShouldCompress(string[] input, string output)
        {
            Assert.AreEqual(output, compressWordList.Compress(new List<string>(input)));
        }

        [Test]
        public void ShouldReturnNullForNull()
        {
            Assert.IsNull(compressWordList.Compress(null));
        }
    }
}
