using NewMaloBot.Helpers;

namespace NewMaloBot.Tests.Helpers;

public class MorseTranslatorTests
{
    [Fact]
    public void Translate_TranslatesEveryLetter()
    {
        const string expected =
            ".- -... -.-. -.. . ..-. --. .... .. .--- -.- .-.. -- " +
            "-. --- .--. --.- .-. ... - ..- ...- .-- -..- -.-- --..";

        Assert.Equal(expected, MorseTranslator.Translate("abcdefghijklmnopqrstuvwxyz"));
    }

    [Fact]
    public void Translate_TranslatesEveryDigit()
    {
        const string expected = "----- .---- ..--- ...-- ....- ..... -.... --... ---.. ----.";

        Assert.Equal(expected, MorseTranslator.Translate("0123456789"));
    }

    [Theory]
    [InlineData("e", ".")]
    [InlineData("sos", "... --- ...")]
    [InlineData("r2d2", ".-. ..--- -.. ..---")]
    public void Translate_SeparatesLettersWithASpace(string input, string expected)
    {
        Assert.Equal(expected, MorseTranslator.Translate(input));
    }

    [Theory]
    [InlineData("hello world", ".... . .-.. .-.. --- / .-- --- .-. .-.. -..")]
    [InlineData("a b c", ".- / -... / -.-.")]
    public void Translate_SeparatesWordsWithASlash(string input, string expected)
    {
        Assert.Equal(expected, MorseTranslator.Translate(input));
    }

    [Theory]
    [InlineData("SOS", "... --- ...")]
    [InlineData("Hello World", ".... . .-.. .-.. --- / .-- --- .-. .-.. -..")]
    public void Translate_IgnoresCase(string input, string expected)
    {
        Assert.Equal(expected, MorseTranslator.Translate(input));
    }

    [Theory]
    [InlineData(" sos", "... --- ...")]
    [InlineData("sos ", "... --- ...")]
    [InlineData("   sos   ", "... --- ...")]
    public void Translate_IgnoresLeadingAndTrailingSpaces(string input, string expected)
    {
        Assert.Equal(expected, MorseTranslator.Translate(input));
    }

    [Theory]
    [InlineData("sos!", "... --- ...")]
    [InlineData("s.o.s", "... --- ...")]
    [InlineData("a ! b", ".- / / -...")]
    public void Translate_SkipsCharactersWithoutMorse(string input, string expected)
    {
        Assert.Equal(expected, MorseTranslator.Translate(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("!?")]
    [InlineData("é")]
    public void Translate_ReturnsEmptyWhenNothingCanBeTranslated(string input)
    {
        Assert.Equal("", MorseTranslator.Translate(input));
    }
}
