namespace CotizadorProyectos.Models;

public class ProjectEstimate : ProjectEstimateForm
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal KiloLinesOfCode { get; set; }
    public decimal EffortPersonMonths { get; set; }
    public decimal DurationMonths { get; set; }
    public decimal SuggestedTeamSize { get; set; }
    public decimal BaseCost { get; set; }
    public decimal RiskReserveAmount { get; set; }
    public decimal TotalCost { get; set; }
}
