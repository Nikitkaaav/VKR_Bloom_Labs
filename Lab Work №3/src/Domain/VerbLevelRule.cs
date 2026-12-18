namespace Bloom.Validation.Domain;

public sealed class VerbLevelRule : IValidationRule
{
    public ValidationResult? Check(Formulation formulation, LexiconSnapshot lexicon)
    {
        if (lexicon.VerbLevels.Count == 0)
            return new(ValidationCode.UnknownInitialVerb,
                "Начальное слово не найдено в справочнике инфинитивов. Проверьте форму глагола или выберите глагол из справочника.");

        if (lexicon.VerbLevels.Contains(formulation.SelectedLevel))
            return null;

        if (lexicon.VerbLevels.Count == 1)
        {
            byte level = lexicon.VerbLevels[0];
            return new(ValidationCode.WrongVerbLevel, $"Предлагаемый уровень: {level}.", level);
        }

        return new(ValidationCode.WrongVerbLevel,
            $"Для этого глагола в справочнике указаны уровни: {string.Join(", ", lexicon.VerbLevels)}.");
    }
}
