namespace Bloom.Validation.Domain;

public sealed class StopPhraseRule : IValidationRule
{
    public ValidationResult? Check(Formulation formulation, LexiconSnapshot lexicon)
    {
        var phrase = lexicon.StopPhrases.FirstOrDefault(formulation.StartsWith);
        return phrase is null
            ? null
            : new(ValidationCode.StopPhrase, $"Замените начальную фразу «{phrase}» глаголом в инфинитиве.");
    }
}
