namespace Bloom.Validation.Domain;

public interface IValidationRule
{
    // Null means that the rule detected no violation. Rules do not change their inputs.
    ValidationResult? Check(Formulation formulation, LexiconSnapshot lexicon);
}

public sealed class FormulationPolicy(IValidationLexicon lexicon, IEnumerable<IValidationRule> rules)
{
    public async Task<ValidationResult> CheckAsync(Formulation formulation, CancellationToken cancellationToken)
    {
        var snapshot = await lexicon.ReadAsync(formulation.InitialWord, cancellationToken);

        foreach (var rule in rules)
        {
            if (rule.Check(formulation, snapshot) is { } violation)
                return violation;
        }

        return new(ValidationCode.Correct, "Формулировка соответствует выбранному уровню.");
    }
}
