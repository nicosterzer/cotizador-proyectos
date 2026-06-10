using CotizadorProyectos.Models;

namespace CotizadorProyectos.Services;

public interface ICocomoCalculator
{
    ProjectEstimate Calculate(ProjectEstimateForm form);
}
