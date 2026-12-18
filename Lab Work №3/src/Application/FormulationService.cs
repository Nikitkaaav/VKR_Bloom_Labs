using Bloom.Validation.Domain;

namespace Bloom.Validation.Application;

public interface IFormulationService
{
    Task<ValidationResult> CheckAsync(string? text, int selectedLevel, CancellationToken cancellationToken);
}

public sealed class FormulationService(FormulationPolicy policy) : IFormulationService
{
    public Task<ValidationResult> CheckAsync(string? text, int selectedLevel, CancellationToken cancellationToken)
    {
        var formulation = Formulation.TryCreate(text, selectedLevel);
        return formulation is null
            ? Task.FromResult(new ValidationResult(ValidationCode.InvalidInput,
                "Введите формулировку до 500 символов, начиная с глагола, и выберите уровень от 1 до 6."))
            : policy.CheckAsync(formulation, cancellationToken);
    }
}
