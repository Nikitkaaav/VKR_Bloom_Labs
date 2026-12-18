using System.Text.RegularExpressions;

namespace Bloom.Validation.Domain;

public sealed class Formulation
{
    public const int MaxLength = 500;
    private static readonly Regex WordPattern = new(@"[\p{L}\p{M}]+(?:[-‐‑][\p{L}\p{M}]+)*", RegexOptions.Compiled);
    private readonly string[] _words;

    private Formulation(string[] words, byte selectedLevel)
    {
        _words = words;
        SelectedLevel = selectedLevel;
    }

    public byte SelectedLevel { get; }
    public string InitialWord => _words[0];

    public static Formulation? TryCreate(string? text, int selectedLevel)
    {
        if (selectedLevel is < 1 or > 6 || string.IsNullOrWhiteSpace(text) || text.Length > MaxLength)
            return null;

        var normalized = text.Normalize().TrimStart();
        var words = Tokenize(normalized);
        if (words.Length == 0 || !char.IsLetter(normalized[0]))
            return null;

        return new Formulation(words, (byte)selectedLevel);
    }

    public bool StartsWith(string phrase) =>
        MatchesAt(Tokenize(phrase), 0);

    public bool ContainsObject(string phrase)
    {
        var fragment = Tokenize(phrase);
        for (int start = 1; start <= _words.Length - fragment.Length; start++)
        {
            if (MatchesAt(fragment, start))
                return true;
        }

        return false;
    }

    private bool MatchesAt(string[] fragment, int start) =>
        fragment.Length > 0 &&
        _words.AsSpan(start).StartsWith(fragment);

    private static string[] Tokenize(string text) =>
        WordPattern.Matches(text.Normalize().ToLowerInvariant())
            .Select(match => match.Value)
            .ToArray();
}
