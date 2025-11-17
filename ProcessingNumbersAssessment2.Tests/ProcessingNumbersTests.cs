using NUnit.Framework;
using static ProcessingNumbersAssessment2.ProcessingNumbers;

namespace ProcessingNumbersAssessment2.Tests;

[TestFixture]
public class ProcessingNumbersTests
{
    [TestCase(757U, true)]
    [TestCase(989U, true)]
    [TestCase(777U, true)]
    [TestCase(99U, true)]
    [TestCase(585U, true)]
    [TestCase(989U, true)]
    [TestCase(8888U, true)]
    [TestCase(9889U, true)]
    [TestCase(5798975U, true)]
    [TestCase(3459543U, true)]
    [TestCase(234575432U, true)]
    [TestCase(1234554321U, true)]
    [TestCase(2234554322U, true)]
    [TestCase(3234554323U, true)]
    [TestCase(4234554324U, true)]
    [TestCase(988U, false)]
    [TestCase(889U, false)]
    [TestCase(268U, false)]
    [TestCase(951U, false)]
    [TestCase(861U, false)]
    [TestCase(12345U, false)]
    [TestCase(2132U, false)]
    [TestCase(98579U, false)]
    [TestCase(98986U, false)]
    [TestCase(123456789U, false)]

    public void IsNumberPalindromeCorrect(uint number, bool expected)
    {
        Assert.That(expected == IsNumberPalindrome(number), "distance between digit is not correct");
    }

    [TestCase(1U, 0)]
    [TestCase(2U, 0)]
    [TestCase(23U, 0)]
    [TestCase(22U, 1)]
    [TestCase(122U, 1)]
    [TestCase(222U, 2)]
    [TestCase(32224222U, 4)]
    [TestCase(45227829U, 1)]
    [TestCase(22222222U, 7)]
    [TestCase(1234526278U, 0)]
    [TestCase(2134226228U, 2)]
    public void OccurrenceOf22InDecimalRepresentationCorrect(uint number, int expected)
    {
        Assert.That(expected == CountOccurrenceOf22InDecimalNumberRepresentaion(number), $"Incorrect number of ocurence 22 in decimal number representation {number}");
    }
}