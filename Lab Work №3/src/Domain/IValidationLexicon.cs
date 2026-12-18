namespace Bloom.Validation.Domain;

public interface IValidationLexicon
{
    Task<LexiconSnapshot> ReadAsync(string initialWord, CancellationToken cancellationToken);
}

public sealed record LexiconSnapshot(
    IReadOnlyList<byte> VerbLevels,
    IReadOnlyList<string> StopPhrases,
    IReadOnlyList<AllowedObject> Objects);
