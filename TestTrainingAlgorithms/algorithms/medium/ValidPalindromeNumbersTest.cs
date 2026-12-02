using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class ValidPalindromeNumbersTest
    {
        ValidPalindromeNumbers validPalindrome;

        [SetUp]
        public void Setup()
        {
            validPalindrome = new ValidPalindromeNumbers();
        }

        [TestCase(new[] { 1, 2, 1 }, true)]
        [TestCase(new[] { 1, 2, 3, 1 }, true)]
        [TestCase(new[] { 3, 2, 2, 3, 3 }, true)]
        [TestCase(new[] { 4, 5, 5, 5, 5 }, true)]
        [TestCase(new[] { 5, 5, 5, 5, 4 }, true)]
        [TestCase(new[] { 1, 2 }, true)]
        [TestCase(new[] { 1 }, true)]
        [TestCase(new int[] { }, true)]
        [TestCase(new[] { 1, 2, 3 }, false)]
        [TestCase(new[] { 1, 2, 3, 4, 1 }, false)]
        public void ShouldCheckPalindromeWithOneDeletion(int[] input, bool output)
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
