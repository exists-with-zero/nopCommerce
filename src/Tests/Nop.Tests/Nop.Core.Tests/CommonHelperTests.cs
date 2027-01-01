using FluentAssertions;
using Nop.Core;
using NUnit.Framework;

namespace Nop.Tests.Nop.Core.Tests;

[TestFixture]
public class CommonHelperTests
{
    [Test]
    public void CanGetTypedValue()
    {
        CommonHelper.To<int>("1000").Should().BeOfType(typeof(int));
        CommonHelper.To<int>("1000").Should().Be(1000);
    }

    [TestCase("abcdef", 2, "...", "ab")]
    [TestCase("abcdef", 1, "...", "a")]
    [TestCase("abcdef", 0, "...", "")]
    public void EnsureMaximumLengthShouldNotExceedMaximumWhenPostfixIsLonger(string str, int maxLength, string postfix, string expected)
    {
        var result = CommonHelper.EnsureMaximumLength(str, maxLength, postfix);

        result.Should().Be(expected);
        result.Length.Should().BeLessThanOrEqualTo(maxLength);
    }

    [TestCase(null, 2, "...", null)]
    [TestCase("", 2, "...", "")]
    [TestCase("ab", 2, "...", "ab")]
    [TestCase("abcdef", 6, "...", "abcdef")]
    [TestCase("abcdef", 5, "...", "ab...")]
    [TestCase("abcdef", 3, "...", "...")]
    [TestCase("abcdef", 3, null, "abc")]
    [TestCase("abcdef", 3, "", "abc")]
    public void CanEnsureMaximumLength(string str, int maxLength, string postfix, string expected)
    {
        CommonHelper.EnsureMaximumLength(str, maxLength, postfix).Should().Be(expected);
    }
}