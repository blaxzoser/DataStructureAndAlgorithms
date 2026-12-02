using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class ValidPalindromeWordsTest
    {
        ValidPalindromeWords validPalindrome;

        [SetUp]
        public void Setup()
        {
            validPalindrome = new ValidPalindromeWords();
        }

        [TestCase("red blue red", true)]
        [TestCase("red blue green red", true)]
        [TestCase("cat dog dog cat cat", true)]
        [TestCase("dog cat cat cat cat", true)]
        [TestCase("cat cat cat cat dog", true)]
        [TestCase("red blue", true)]
        [TestCase("red", true)]
        [TestCase("", true)]
        [TestCase("red blue green", false)]
        [TestCase("red blue green yellow red", false)]
        public void ShouldCheckPalindromeWithOneDeletion(string input, bool output)
        {
            Assert.AreEqual(output, validPalindrome.CanBePalindrome(input));
        }

        [Test]
        public void ShouldReturnFalseWhenInputIsNull()
        {
            Assert.IsFalse(validPalindrome.CanBePalindrome(null));
        }
    }
}
