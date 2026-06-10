using CotizadorProyectos.Models;
using Microsoft.Data.SqlClient;

namespace CotizadorProyectos.Data;

public class SqlProjectEstimateRepository(IConfiguration configuration) : IProjectEstimateRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Falta configurar ConnectionStrings:DefaultConnection.");

    public async Task EnsureCreatedAsync()
    {
        await EnsureDatabaseAsync();

        const string sql = """
        IF OBJECT_ID('dbo.ProjectEstimates', 'U') IS NULL
        BEGIN
            CREATE TABLE dbo.ProjectEstimates
            (
                Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProjectEstimates PRIMARY KEY,
                ProjectName NVARCHAR(160) NOT NULL,
                Description NVARCHAR(1200) NULL,
                EstimatedLinesOfCode INT NOT NULL,
                HourlyRate DECIMAL(18,2) NOT NULL,
                MonthlyHoursPerPerson INT NOT NULL,
                ComplexityMultiplier DECIMAL(9,2) NOT NULL,
                RiskReservePercent DECIMAL(9,2) NOT NULL,
                Mode INT NOT NULL,
                CreatedAt DATETIME2 NOT NULL,
                KiloLinesOfCode DECIMAL(18,2) NOT NULL,
                EffortPersonMonths DECIMAL(18,2) NOT NULL,
                DurationMonths DECIMAL(18,2) NOT NULL,
                SuggestedTeamSize DECIMAL(18,2) NOT NULL,
                BaseCost DECIMAL(18,2) NOT NULL,
                RiskReserveAmount DECIMAL(18,2) NOT NULL,
                TotalCost DECIMAL(18,2) NOT NULL
            );
        END
        """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    private async Task EnsureDatabaseAsync()
    {
        var builder = new SqlConnectionStringBuilder(_connectionString);
        var databaseName = builder.InitialCatalog;

        if (string.IsNullOrWhiteSpace(databaseName))
        {
            return;
        }

        builder.InitialCatalog = "master";
        var sql = $"IF DB_ID(@DatabaseName) IS NULL EXEC('CREATE DATABASE [{databaseName.Replace("]", "]]")}]')";

        await using var connection = new SqlConnection(builder.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@DatabaseName", databaseName);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<ProjectEstimate>> GetAllAsync()
    {
        const string sql = """
        SELECT Id, ProjectName, Description, EstimatedLinesOfCode, HourlyRate, MonthlyHoursPerPerson,
               ComplexityMultiplier, RiskReservePercent, Mode, CreatedAt, KiloLinesOfCode,
               EffortPersonMonths, DurationMonths, SuggestedTeamSize, BaseCost, RiskReserveAmount, TotalCost
        FROM dbo.ProjectEstimates
        ORDER BY CreatedAt DESC, Id DESC;
        """;

        var estimates = new List<ProjectEstimate>();
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            estimates.Add(Map(reader));
        }

        return estimates;
    }

    public async Task<ProjectEstimate?> GetByIdAsync(int id)
    {
        const string sql = """
        SELECT Id, ProjectName, Description, EstimatedLinesOfCode, HourlyRate, MonthlyHoursPerPerson,
               ComplexityMultiplier, RiskReservePercent, Mode, CreatedAt, KiloLinesOfCode,
               EffortPersonMonths, DurationMonths, SuggestedTeamSize, BaseCost, RiskReserveAmount, TotalCost
        FROM dbo.ProjectEstimates
        WHERE Id = @Id;
        """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Id", id);
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> AddAsync(ProjectEstimate estimate)
    {
        const string sql = """
        INSERT INTO dbo.ProjectEstimates
            (ProjectName, Description, EstimatedLinesOfCode, HourlyRate, MonthlyHoursPerPerson,
             ComplexityMultiplier, RiskReservePercent, Mode, CreatedAt, KiloLinesOfCode,
             EffortPersonMonths, DurationMonths, SuggestedTeamSize, BaseCost, RiskReserveAmount, TotalCost)
        OUTPUT INSERTED.Id
        VALUES
            (@ProjectName, @Description, @EstimatedLinesOfCode, @HourlyRate, @MonthlyHoursPerPerson,
             @ComplexityMultiplier, @RiskReservePercent, @Mode, @CreatedAt, @KiloLinesOfCode,
             @EffortPersonMonths, @DurationMonths, @SuggestedTeamSize, @BaseCost, @RiskReserveAmount, @TotalCost);
        """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(sql, connection);

        AddParameters(command, estimate);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static void AddParameters(SqlCommand command, ProjectEstimate estimate)
    {
        command.Parameters.AddWithValue("@ProjectName", estimate.ProjectName);
        command.Parameters.AddWithValue("@Description", (object?)estimate.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("@EstimatedLinesOfCode", estimate.EstimatedLinesOfCode);
        command.Parameters.AddWithValue("@HourlyRate", estimate.HourlyRate);
        command.Parameters.AddWithValue("@MonthlyHoursPerPerson", estimate.MonthlyHoursPerPerson);
        command.Parameters.AddWithValue("@ComplexityMultiplier", estimate.ComplexityMultiplier);
        command.Parameters.AddWithValue("@RiskReservePercent", estimate.RiskReservePercent);
        command.Parameters.AddWithValue("@Mode", (int)estimate.Mode);
        command.Parameters.AddWithValue("@CreatedAt", estimate.CreatedAt);
        command.Parameters.AddWithValue("@KiloLinesOfCode", estimate.KiloLinesOfCode);
        command.Parameters.AddWithValue("@EffortPersonMonths", estimate.EffortPersonMonths);
        command.Parameters.AddWithValue("@DurationMonths", estimate.DurationMonths);
        command.Parameters.AddWithValue("@SuggestedTeamSize", estimate.SuggestedTeamSize);
        command.Parameters.AddWithValue("@BaseCost", estimate.BaseCost);
        command.Parameters.AddWithValue("@RiskReserveAmount", estimate.RiskReserveAmount);
        command.Parameters.AddWithValue("@TotalCost", estimate.TotalCost);
    }

    private static ProjectEstimate Map(SqlDataReader reader)
    {
        return new ProjectEstimate
        {
            Id = reader.GetInt32(0),
            ProjectName = reader.GetString(1),
            Description = reader.IsDBNull(2) ? null : reader.GetString(2),
            EstimatedLinesOfCode = reader.GetInt32(3),
            HourlyRate = reader.GetDecimal(4),
            MonthlyHoursPerPerson = reader.GetInt32(5),
            ComplexityMultiplier = reader.GetDecimal(6),
            RiskReservePercent = reader.GetDecimal(7),
            Mode = (CocomoMode)reader.GetInt32(8),
            CreatedAt = reader.GetDateTime(9),
            KiloLinesOfCode = reader.GetDecimal(10),
            EffortPersonMonths = reader.GetDecimal(11),
            DurationMonths = reader.GetDecimal(12),
            SuggestedTeamSize = reader.GetDecimal(13),
            BaseCost = reader.GetDecimal(14),
            RiskReserveAmount = reader.GetDecimal(15),
            TotalCost = reader.GetDecimal(16)
        };
    }
}
