using CotizadorProyectos.Models;
using Npgsql;

namespace CotizadorProyectos.Data;

public class SqlProjectEstimateRepository(IConfiguration configuration) : IProjectEstimateRepository
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Falta configurar ConnectionStrings:DefaultConnection.");

    public async Task EnsureCreatedAsync()
    {
        const string sql = """
        CREATE TABLE IF NOT EXISTS project_estimates
        (
            id INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
            project_name VARCHAR(160) NOT NULL,
            description VARCHAR(1200) NULL,
            estimated_lines_of_code INTEGER NOT NULL,
            hourly_rate NUMERIC(18,2) NOT NULL,
            monthly_hours_per_person INTEGER NOT NULL,
            complexity_multiplier NUMERIC(9,2) NOT NULL,
            risk_reserve_percent NUMERIC(9,2) NOT NULL,
            mode INTEGER NOT NULL,
            created_at TIMESTAMP WITH TIME ZONE NOT NULL,
            kilo_lines_of_code NUMERIC(18,2) NOT NULL,
            effort_person_months NUMERIC(18,2) NOT NULL,
            duration_months NUMERIC(18,2) NOT NULL,
            suggested_team_size NUMERIC(18,2) NOT NULL,
            base_cost NUMERIC(18,2) NOT NULL,
            risk_reserve_amount NUMERIC(18,2) NOT NULL,
            total_cost NUMERIC(18,2) NOT NULL
        );
        """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }

    public async Task<IReadOnlyList<ProjectEstimate>> GetAllAsync()
    {
        const string sql = """
        SELECT id, project_name, description, estimated_lines_of_code, hourly_rate, monthly_hours_per_person,
               complexity_multiplier, risk_reserve_percent, mode, created_at, kilo_lines_of_code,
               effort_person_months, duration_months, suggested_team_size, base_cost, risk_reserve_amount, total_cost
        FROM project_estimates
        ORDER BY created_at DESC, id DESC;
        """;

        var estimates = new List<ProjectEstimate>();
        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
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
        SELECT id, project_name, description, estimated_lines_of_code, hourly_rate, monthly_hours_per_person,
               complexity_multiplier, risk_reserve_percent, mode, created_at, kilo_lines_of_code,
               effort_person_months, duration_months, suggested_team_size, base_cost, risk_reserve_amount, total_cost
        FROM project_estimates
        WHERE id = @id;
        """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<int> AddAsync(ProjectEstimate estimate)
    {
        const string sql = """
        INSERT INTO project_estimates
            (project_name, description, estimated_lines_of_code, hourly_rate, monthly_hours_per_person,
             complexity_multiplier, risk_reserve_percent, mode, created_at, kilo_lines_of_code,
             effort_person_months, duration_months, suggested_team_size, base_cost, risk_reserve_amount, total_cost)
        VALUES
            (@project_name, @description, @estimated_lines_of_code, @hourly_rate, @monthly_hours_per_person,
             @complexity_multiplier, @risk_reserve_percent, @mode, @created_at, @kilo_lines_of_code,
             @effort_person_months, @duration_months, @suggested_team_size, @base_cost, @risk_reserve_amount, @total_cost)
        RETURNING id;
        """;

        await using var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand(sql, connection);

        AddParameters(command, estimate);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private static void AddParameters(NpgsqlCommand command, ProjectEstimate estimate)
    {
        command.Parameters.AddWithValue("project_name", estimate.ProjectName);
        command.Parameters.AddWithValue("description", (object?)estimate.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("estimated_lines_of_code", estimate.EstimatedLinesOfCode);
        command.Parameters.AddWithValue("hourly_rate", estimate.HourlyRate);
        command.Parameters.AddWithValue("monthly_hours_per_person", estimate.MonthlyHoursPerPerson);
        command.Parameters.AddWithValue("complexity_multiplier", estimate.ComplexityMultiplier);
        command.Parameters.AddWithValue("risk_reserve_percent", estimate.RiskReservePercent);
        command.Parameters.AddWithValue("mode", (int)estimate.Mode);
        command.Parameters.AddWithValue("created_at", estimate.CreatedAt);
        command.Parameters.AddWithValue("kilo_lines_of_code", estimate.KiloLinesOfCode);
        command.Parameters.AddWithValue("effort_person_months", estimate.EffortPersonMonths);
        command.Parameters.AddWithValue("duration_months", estimate.DurationMonths);
        command.Parameters.AddWithValue("suggested_team_size", estimate.SuggestedTeamSize);
        command.Parameters.AddWithValue("base_cost", estimate.BaseCost);
        command.Parameters.AddWithValue("risk_reserve_amount", estimate.RiskReserveAmount);
        command.Parameters.AddWithValue("total_cost", estimate.TotalCost);
    }

    private static ProjectEstimate Map(NpgsqlDataReader reader)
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
