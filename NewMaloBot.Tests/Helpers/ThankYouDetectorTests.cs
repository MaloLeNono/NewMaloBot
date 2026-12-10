using NewMaloBot.Helpers;

namespace NewMaloBot.Tests.Helpers;

public class ThankYouDetectorTests
{
    [Theory]
    [InlineData("thanks")]
    [InlineData("thank you")]
    [InlineData("thank u")]
    [InlineData("thankyou")]
    [InlineData("thank you so much")]
    [InlineData("many thanks")]
    [InlineData("much appreciated")]
    [InlineData("appreciate it")]
    [InlineData("cheers")]
    public void ContainsThankYou_DetectsCommonWaysToSayThankYou(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("ty")]
    [InlineData("tysm")]
    [InlineData("tyvm")]
    [InlineData("thx")]
    [InlineData("thnx")]
    [InlineData("tyty")]
    public void ContainsThankYou_DetectsAbbreviations(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("tyyy")]
    [InlineData("ttyy")]
    [InlineData("thxxx")]
    [InlineData("thannnks")]
    [InlineData("thankkk")]
    [InlineData("thanksss")]
    public void ContainsThankYou_DetectsRepeatedLetters(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("thnak you")]
    [InlineData("tahnks")]
    [InlineData("thamks")]
    [InlineData("thansk")]
    [InlineData("thabk you")]
    public void ContainsThankYou_DetectsTypos(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("merci")]
    [InlineData("mrc")]
    [InlineData("gracias")]
    [InlineData("obrigado")]
    [InlineData("obrigada")]
    public void ContainsThankYou_DetectsOtherLanguages(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("THANKS")]
    [InlineData("Thank You")]
    [InlineData("TYSM")]
    [InlineData("Merci")]
    public void ContainsThankYou_IgnoresCase(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("ok thanks man")]
    [InlineData("thanks!")]
    [InlineData("ty :)")]
    [InlineData("(thanks)")]
    [InlineData("that works, thank you for the help")]
    public void ContainsThankYou_DetectsThankYouInsideASentence(string message)
    {
        Assert.True(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("type")]
    [InlineData("Tyler")]
    [InlineData("party")]
    [InlineData("pretty")]
    [InlineData("thanksgiving")]
    [InlineData("thanos")]
    [InlineData("mercy")]
    public void ContainsThankYou_IgnoresWordsThatOnlyContainAThankYou(string message)
    {
        Assert.False(ThankYouDetector.ContainsThankYou(message));
    }

    [Theory]
    [InlineData("")]
    [InlineData("hello")]
    [InlineData("than")]
    [InlineData("think")]
    [InlineData("cheer")]
    [InlineData("I appreciate")]
    public void ContainsThankYou_IgnoresMessagesWithoutAThankYou(string message)
    {
        Assert.False(ThankYouDetector.ContainsThankYou(message));
    }
}
