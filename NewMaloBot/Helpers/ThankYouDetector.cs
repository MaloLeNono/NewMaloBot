using System.Text.RegularExpressions;

namespace NewMaloBot.Helpers;

public static class ThankYouDetector
{
    private static readonly string[] ThankYouVariations =
    [
        "thanks", "thank you", "thank u", "thankyou", "thanku",
        "thanks a lot", "thanks so much", "thank you so much",
        "many thanks", "much appreciated", "appreciate it", "appreciate you", "cheers",
        "ty", "tysm", "tyvm", "thx", "thnx", "thnks", "thks",
        "thank", "thankies", "thankss", "thanksss", "tyty",
        "thamk", "thamks", "thamk you", "thnak", "thnaks", "thnak you",
        "tahnks", "tahnk you", "thakns", "thansk", "thankd", "thnk you", "thabks", "thabk you",
        "merci", "mrc", "gracias", "obrigado", "obrigada"
    ];

    private static readonly Regex ThankYouRegex = new(
        @"\b(" + string.Join("|", ThankYouVariations.Select(Regex.Escape)) + @"|t+y+|thx+|than+k+s*)\b",
        RegexOptions.IgnoreCase | RegexOptions.Compiled
    );
    
    public static bool ContainsThankYou(string message) => ThankYouRegex.IsMatch(message);
}