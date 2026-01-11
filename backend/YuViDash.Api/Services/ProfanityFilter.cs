namespace YuViDash.Api.Services;

public interface IProfanityFilter
{
    bool ContainsProfanity(string text);
}

public class ProfanityFilter : IProfanityFilter
{
    private readonly HashSet<string> _profanityList;

    public ProfanityFilter()
    {
        // Basic English profanity list (MVP - simplified)
        _profanityList = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "damn", "hell", "crap", "shit", "fuck", "bitch", "ass", "bastard",
            "piss", "dick", "cock", "pussy", "whore", "slut", "fag", "nigger",
            "retard", "idiot", "stupid", "dumb", "kill", "die", "hate", "nazi"
        };
    }

    public bool ContainsProfanity(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return false;

        var lowerText = text.ToLowerInvariant();
        
        // Check for exact matches and partial matches
        return _profanityList.Any(word => 
            lowerText.Contains(word, StringComparison.OrdinalIgnoreCase));
    }
}
