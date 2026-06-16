using System.Text.Json;
using Npgsql;
using NpgsqlTypes;

namespace MyPortfolio.Backend.Portfolio;

public sealed class PortfolioRepository(NpgsqlDataSource dataSource)
{
    private const string DocumentKey = "main";

    public async Task InitializeAsync()
    {
        await using var command = dataSource.CreateCommand("""
            create table if not exists portfolio_documents (
                key text primary key,
                content jsonb not null,
                updated_at timestamptz not null default now()
            );
            """);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<JsonDocument> GetContentAsync()
    {
        await using var command = dataSource.CreateCommand("""
            select content::text
            from portfolio_documents
            where key = @key;
            """);

        command.Parameters.AddWithValue("key", DocumentKey);

        var result = await command.ExecuteScalarAsync();
        return JsonDocument.Parse(result as string ?? "{}");
    }

    public async Task SaveContentAsync(JsonElement content)
    {
        await using var command = dataSource.CreateCommand("""
            insert into portfolio_documents (key, content, updated_at)
            values (@key, @content, now())
            on conflict (key)
            do update set content = excluded.content, updated_at = now();
            """);

        command.Parameters.AddWithValue("key", DocumentKey);
        command.Parameters.AddWithValue("content", NpgsqlDbType.Jsonb, content.GetRawText());

        await command.ExecuteNonQueryAsync();
    }

    public async Task SaveSectionAsync(string sectionPath, JsonElement value)
    {
        await using var command = dataSource.CreateCommand("""
            insert into portfolio_documents (key, content, updated_at)
            values (@key, jsonb_build_object(@sectionPath, @value::jsonb), now())
            on conflict (key)
            do update set content = jsonb_set(portfolio_documents.content, array[@sectionPath], @value::jsonb, true), updated_at = now();
            """);

        command.Parameters.AddWithValue("key", DocumentKey);
        command.Parameters.AddWithValue("sectionPath", sectionPath);
        command.Parameters.AddWithValue("value", NpgsqlDbType.Jsonb, value.GetRawText());

        await command.ExecuteNonQueryAsync();
    }
}
