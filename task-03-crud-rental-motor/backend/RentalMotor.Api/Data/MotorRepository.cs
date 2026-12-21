using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using RentalMotor.Api.Models;

namespace RentalMotor.Api.Data;

public sealed class MotorRepository(IConfiguration configuration)
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection belum dikonfigurasi.");

    private SqlConnection CreateConnection() => new(_connectionString);

    public async Task<IReadOnlyList<Motor>> GetAllAsync(string? search)
    {
        const string sql = """
            SELECT Id, NoPolisi, Merek, Tipe, Tahun, Warna, TarifSewa, Status, CreatedAt
            FROM dbo.Motor
            WHERE @Search IS NULL OR NoPolisi LIKE @Pattern OR Merek LIKE @Pattern OR Tipe LIKE @Pattern
            ORDER BY Id;
            """;
        await using var connection = CreateConnection();
        var rows = await connection.QueryAsync<Motor>(sql, new { Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(), Pattern = $"%{search?.Trim()}%" });
        return rows.AsList();
    }

    public async Task<Motor?> GetByIdAsync(int id)
    {
        const string sql = "SELECT Id, NoPolisi, Merek, Tipe, Tahun, Warna, TarifSewa, Status, CreatedAt FROM dbo.Motor WHERE Id = @Id;";
        await using var connection = CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Motor>(sql, new { Id = id });
    }

    public async Task<bool> NoPolisiExistsAsync(string noPolisi, int? excludeId = null)
    {
        const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.Motor WHERE NoPolisi = @NoPolisi AND (@ExcludeId IS NULL OR Id <> @ExcludeId)) THEN 1 ELSE 0 END;";
        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<bool>(sql, new { NoPolisi = noPolisi, ExcludeId = excludeId });
    }

    public async Task<int> CreateAsync(MotorRequest request)
    {
        const string sql = """
            INSERT INTO dbo.Motor (NoPolisi, Merek, Tipe, Tahun, Warna, TarifSewa, Status)
            OUTPUT INSERTED.Id
            VALUES (@NoPolisi, @Merek, @Tipe, @Tahun, @Warna, @TarifSewa, @Status);
            """;
        await using var connection = CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, Parameters(request));
    }

    public async Task<bool> UpdateAsync(int id, MotorRequest request)
    {
        const string sql = """
            UPDATE dbo.Motor
            SET NoPolisi = @NoPolisi, Merek = @Merek, Tipe = @Tipe, Tahun = @Tahun,
                Warna = @Warna, TarifSewa = @TarifSewa, Status = @Status
            WHERE Id = @Id;
            """;
        await using var connection = CreateConnection();
        return await connection.ExecuteAsync(sql, new { request.NoPolisi, request.Merek, request.Tipe, request.Tahun, request.Warna, request.TarifSewa, Status = NormalizeStatus(request.Status), Id = id }) > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM dbo.Motor WHERE Id = @Id;";
        await using var connection = CreateConnection();
        return await connection.ExecuteAsync(sql, new { Id = id }) > 0;
    }

    public static string NormalizeStatus(string? status) => string.IsNullOrWhiteSpace(status) ? "Tersedia" : status.Trim();

    private static object Parameters(MotorRequest request) => new
    {
        request.NoPolisi,
        request.Merek,
        request.Tipe,
        request.Tahun,
        request.Warna,
        request.TarifSewa,
        Status = NormalizeStatus(request.Status)
    };
}
