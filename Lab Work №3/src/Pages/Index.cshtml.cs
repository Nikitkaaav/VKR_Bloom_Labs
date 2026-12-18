using Bloom.Validation.Application;
using Bloom.Validation.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;

namespace Bloom.Validation.Pages;

public sealed class IndexModel(IFormulationService service, IConfiguration configuration, ILogger<IndexModel> logger) : PageModel
{
    [BindProperty] public string? FormulationText { get; set; }
    [BindProperty] public int SelectedLevel { get; set; } = 4;
    public ValidationResult? Result { get; private set; }
    public string? Error { get; private set; }

    public async Task<IActionResult> OnPostCheckAsync(CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            Error = "Проверьте данные формы.";
            return Page();
        }

        try
        {
            Result = await service.CheckAsync(FormulationText, SelectedLevel, cancellationToken);
        }
        catch (SqlException exception)
        {
            logger.LogWarning(exception, "SQL Server недоступен для проверки формулировки.");
            Error = "Справочник временно недоступен. Попробуйте ещё раз позже.";
        }
        catch (InvalidOperationException exception) when
            (string.IsNullOrWhiteSpace(configuration.GetConnectionString("KnowledgeBase")))
        {
            logger.LogWarning(exception, "Не задано подключение к справочнику.");
            Error = "Не настроено подключение к справочнику.";
        }

        return Page();
    }
}
