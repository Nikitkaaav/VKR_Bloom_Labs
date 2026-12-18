namespace Bloom.Validation.Domain;

public enum ValidationCode
{
    Correct,
    InvalidInput,
    StopPhrase,
    UnknownInitialVerb,
    WrongVerbLevel,
    ObjectNotAllowed
}

public sealed record ValidationResult(ValidationCode Code, string Message, byte? SuggestedLevel = null)
{
    public bool IsCorrect => Code == ValidationCode.Correct;
}

public sealed record AllowedObject(string Text, IReadOnlyList<byte> Levels);
