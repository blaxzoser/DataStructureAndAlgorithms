using NUnit.Framework;
using TrainingAlgorithms.algorithms.easy;

namespace TestTrainingAlgorithms.algorithms.easy
{
    public class CompressWordsTest
    {
        private CompressWords compressWords;

        [SetUp]
        public void Setup()
        {
            compressWords = new CompressWords();
        }

        [TestCase("go go up no no no no no go go go", "go2up1no5go3")]
        [TestCase("go go go", "go3")]
        [TestCase("go go go up up up", "go3up3")]
        [TestCase("go go up up up", "go2up3")]
        [TestCase("go up no", "go up no")]
        [TestCase("go go", "go2")]
        [TestCase("go", "go")]
        [TestCase("go go GO GO GO", "go2GO3")]
        [TestCase("", "")]
        public void ShouldCompress(string input, string output)
        {
            Assert.AreEqual(output, compressWords.Compress(input));
        }

        [Test]
        public void ShouldReturnNullForNull()
        {
            Assert.IsNull(compressWords.Compress(null));
        }
    }
}
