namespace Bloom.Validation.Domain;

public sealed class ObjectLevelRule : IValidationRule
{
    public ValidationResult? Check(Formulation formulation, LexiconSnapshot lexicon)
    {
        var forbidden = lexicon.Objects.FirstOrDefault(item =>
            formulation.ContainsObject(item.Text) && !item.Levels.Contains(formulation.SelectedLevel));

        return forbidden is null
            ? null
            : new(ValidationCode.ObjectNotAllowed,
                $"Для объекта «{forbidden.Text}» допустимы уровни: {string.Join(", ", forbidden.Levels)}.");
    }
}
