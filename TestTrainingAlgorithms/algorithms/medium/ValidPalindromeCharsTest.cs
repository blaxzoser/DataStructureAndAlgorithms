using NUnit.Framework;
using TrainingAlgorithms.algorithms.medium;

namespace TestTrainingAlgorithms.algorithms.medium
{
    public class ValidPalindromeCharsTest
    {
        ValidPalindromeChars validPalindrome;

        [SetUp]
        public void Setup()
        {
            validPalindrome = new ValidPalindromeChars();
        }

        [TestCase(new[] { 'a', 'b', 'a' }, true)]
        [TestCase(new[] { 'a', 'b', 'c', 'a' }, true)]
        [TestCase(new[] { 'c', 'b', 'b', 'c', 'c' }, true)]
        [TestCase(new[] { 'd', 'e', 'e', 'e', 'e' }, true)]
        [TestCase(new[] { 'e', 'e', 'e', 'e', 'd' }, true)]
        [TestCase(new[] { 'a', 'b' }, true)]
        [TestCase(new[] { 'a' }, true)]
        [TestCase(new char[] { }, true)]
        [TestCase(new[] { 'a', 'b', 'c' }, false)]
        [TestCase(new[] { 'a', 'b', 'c', 'd', 'a' }, false)]
        public void ShouldCheckPalindromeWithOneDeletion(char[] input, bool output)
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
