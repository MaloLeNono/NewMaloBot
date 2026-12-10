using NewMaloBot.Helpers;

namespace NewMaloBot.Tests.Helpers;

public class UwuifierTests
{
    private const string Suffix = " :3";

    [Theory]
    [InlineData("hello", "hewwo")]
    [InlineData("world", "wowwd")]
    [InlineData("hello world", "hewwo wowwd")]
    public void Uwuify_ReplacesLAndRWithW(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("you", "yuw")]
    [InlineData("this", "dis")]
    [InlineData("that", "dat")]
    [InlineData("the", "da")]
    [InlineData("what", "wut")]
    public void Uwuify_ReplacesWholeWords(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("your", "youw")]
    [InlineData("there", "thewe")]
    [InlineData("whatever", "whatevew")]
    public void Uwuify_DoesNotReplaceWholeWordsInsideLongerWords(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("What's", "Wut's")]
    [InlineData("you,", "yuw,")]
    [InlineData("you!", "yuw~!!")]
    public void Uwuify_ReplacesWholeWordsNextToPunctuation(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("love", "wuv")]
    [InlineData("glove", "gwuv")]
    [InlineData("over", "ovew")]
    public void Uwuify_ReplacesOveExceptBeforeR(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("tough", "tuf")]
    [InlineData("rough", "wuf")]
    [InlineData("though", "though")]
    public void Uwuify_ReplacesOughExceptAfterH(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("You", "Yuw")]
    [InlineData("YOU", "YUW")]
    [InlineData("The", "Da")]
    [InlineData("LOVE", "WUV")]
    [InlineData("Really", "Weawwy")]
    [InlineData("HELLO", "HEWWO")]
    public void Uwuify_KeepsCapitalization(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("hi!", "hi~!!")]
    [InlineData("!!", "~!!~!!")]
    public void Uwuify_ReplacesExclamationMarks(string input, string expected)
    {
        Assert.Equal(expected + Suffix, Uwuifier.Uwuify(input));
    }

    [Theory]
    [InlineData("https://example.com/real")]
    [InlineData("http://example.com/hello")]
    [InlineData("<@123456789>")]
    [InlineData("<:lol:123456789>")]
    [InlineData("<#123456789>")]
    public void Uwuify_LeavesLinksMentionsAndEmojisAlone(string input)
    {
        Assert.Equal(input + Suffix, Uwuifier.Uwuify(input));
    }

    [Fact]
    public void Uwuify_OnlySkipsTheLinkNotTheWholeMessage()
    {
        Assert.Equal("wook https://example.com/real" + Suffix, Uwuifier.Uwuify("look https://example.com/real"));
    }

    [Fact]
    public void Uwuify_KeepsOriginalWhitespace()
    {
        Assert.Equal("hewwo  wowwd\nhewwo" + Suffix, Uwuifier.Uwuify("hello  world\nhello"));
    }

    [Fact]
    public void Uwuify_CutsLongMessagesToFitDiscordLimit()
    {
        string result = Uwuifier.Uwuify(new string('a', 3000));

        Assert.Equal(2000, result.Length);
        Assert.EndsWith(Suffix, result);
    }

    [Fact]
    public void Uwuify_DoesNotCutMessagesThatFit()
    {
        string input = new('a', 1997);

        Assert.Equal(input + Suffix, Uwuifier.Uwuify(input));
    }
}
