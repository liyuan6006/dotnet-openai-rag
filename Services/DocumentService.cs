using Npgsql;
using System.Text;

namespace EnterpriseAIDemo.Services;

public class DocumentService
{
    private readonly IConfiguration _configuration;
    private readonly OpenAIEmbeddingService _embeddingService;

    public DocumentService(
        IConfiguration configuration,
        OpenAIEmbeddingService embeddingService)
    {
        _configuration = configuration;
        _embeddingService = embeddingService;
    }

    public async Task InsertDocument(string content)
    {
        var embedding = await _embeddingService.GenerateEmbedding(content);

        var vectorString = "[" + string.Join(",", embedding) + "]";

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        await using var conn = new NpgsqlConnection(connectionString);

        await conn.OpenAsync();

        string sql = @"
    INSERT INTO documents(content, embedding)
    VALUES (@content, @embedding::vector)";

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("content", content);
        cmd.Parameters.AddWithValue("embedding", vectorString);

        await cmd.ExecuteNonQueryAsync();
    }


    public async Task<string> SearchDocuments(string question)
    {
        var embedding = await _embeddingService.GenerateEmbedding(question);

        var vectorString = "[" + string.Join(",", embedding) + "]";

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        await using var conn = new NpgsqlConnection(connectionString);

        await conn.OpenAsync();

        string sql = @"
        SELECT content
        FROM documents
        ORDER BY embedding <-> @embedding::vector
        LIMIT 3";

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("embedding", vectorString);

        var sb = new StringBuilder();

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            sb.AppendLine(reader.GetString(0));
        }

        return sb.ToString();
    }

    public async Task InsertChunk(
string documentName,
int chunkIndex,
string chunkText)
    {
        var embedding =
            await _embeddingService.GenerateEmbedding(chunkText);

        var vectorString =
            "[" + string.Join(",", embedding) + "]";

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        await using var conn =
            new NpgsqlConnection(connectionString);

        await conn.OpenAsync();

        string sql = @"
        INSERT INTO document_chunks
        (
            document_name,
            chunk_index,
            chunk_text,
            embedding
        )
        VALUES
        (
            @document_name,
            @chunk_index,
            @chunk_text,
            @embedding::vector
        )";

        await using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue(
            "document_name",
            documentName);

        cmd.Parameters.AddWithValue(
            "chunk_index",
            chunkIndex);

        cmd.Parameters.AddWithValue(
            "chunk_text",
            chunkText);

        cmd.Parameters.AddWithValue(
            "embedding",
            vectorString);

        await cmd.ExecuteNonQueryAsync();
    }


    public async Task<string> SearchChunks(string question)
    {
        var embedding =
            await _embeddingService.GenerateEmbedding(question);

        var vectorString =
            "[" + string.Join(",", embedding) + "]";

        var connectionString =
            _configuration.GetConnectionString("DefaultConnection");

        await using var conn =
            new NpgsqlConnection(connectionString);

        await conn.OpenAsync();

        string sql = @"
        SELECT chunk_text
        FROM document_chunks
        ORDER BY embedding <-> @embedding::vector
        LIMIT 5";

        await using var cmd =
            new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue(
            "embedding",
            vectorString);

        var sb = new StringBuilder();

        await using var reader =
            await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            sb.AppendLine(reader.GetString(0));
        }

        return sb.ToString();
    }
}