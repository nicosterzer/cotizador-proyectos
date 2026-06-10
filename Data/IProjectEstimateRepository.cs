using CotizadorProyectos.Models;

namespace CotizadorProyectos.Data;

public interface IProjectEstimateRepository
{
    Task EnsureCreatedAsync();
    Task<IReadOnlyList<ProjectEstimate>> GetAllAsync();
    Task<ProjectEstimate?> GetByIdAsync(int id);
    Task<int> AddAsync(ProjectEstimate estimate);
}
