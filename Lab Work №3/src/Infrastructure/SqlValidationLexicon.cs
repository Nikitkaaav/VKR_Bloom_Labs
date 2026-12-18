using System.Data;
using Bloom.Validation.Domain;
using Microsoft.Data.SqlClient;

namespace Bloom.Validation.Infrastructure;

public sealed class SqlValidationLexicon(IConfiguration configuration) : IValidationLexicon
{
    public async Task<LexiconSnapshot> ReadAsync(string initialWord, CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("KnowledgeBase");
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:KnowledgeBase is missing.");

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT LevelId FROM dbo.ClassifiedVerbs WHERE Word = @word ORDER BY LevelId;
            SELECT Text FROM dbo.StopPhrases ORDER BY LEN(Text) DESC, Text;
            SELECT o.Text, allowed.LevelId
            FROM dbo.ObjectTerms AS o
            INNER JOIN dbo.ObjectAllowedLevels AS allowed ON allowed.ObjectId = o.Id
            ORDER BY LEN(o.Text) DESC, o.Text, allowed.LevelId;
            """;
        command.Parameters.Add("@word", SqlDbType.NVarChar, Formulation.MaxLength).Value = initialWord;

        await using var rows = await command.ExecuteReaderAsync(cancellationToken);
        var levels = new List<byte>();
        while (await rows.ReadAsync(cancellationToken))
            levels.Add(rows.GetByte(0));

        await rows.NextResultAsync(cancellationToken);
        var stopPhrases = new List<string>();
        while (await rows.ReadAsync(cancellationToken))
            stopPhrases.Add(rows.GetString(0));

        await rows.NextResultAsync(cancellationToken);
        var terms = new List<(string Text, byte Level)>();
        while (await rows.ReadAsync(cancellationToken))
            terms.Add((rows.GetString(0), rows.GetByte(1)));

        var objects = terms.GroupBy(term => term.Text)
            .Select(group => new AllowedObject(group.Key, group.Select(term => term.Level).ToArray()))
            .ToArray();

        return new LexiconSnapshot(levels, stopPhrases, objects);
    }
}
