using Bloom.Validation.Application;
using Bloom.Validation.Domain;
using Bloom.Validation.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddScoped<IValidationLexicon, SqlValidationLexicon>();
builder.Services.AddSingleton<IValidationRule, StopPhraseRule>();
builder.Services.AddSingleton<IValidationRule, VerbLevelRule>();
builder.Services.AddSingleton<IValidationRule, ObjectLevelRule>();
builder.Services.AddScoped<FormulationPolicy>();
builder.Services.AddScoped<IFormulationService, FormulationService>();

var app = builder.Build();
app.MapRazorPages();
app.Run();
