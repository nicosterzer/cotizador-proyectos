using CotizadorProyectos.Models;

namespace CotizadorProyectos.Services;

public class CocomoCalculator : ICocomoCalculator
{
    public ProjectEstimate Calculate(ProjectEstimateForm form)
    {
        var coefficients = GetCoefficients(form.Mode);
        var kloc = Math.Max(form.EstimatedLinesOfCode / 1000m, 0.1m);
        var effort = coefficients.A * Math.Pow((double)kloc, coefficients.B) * (double)form.ComplexityMultiplier;
        var duration = coefficients.C * Math.Pow(effort, coefficients.D);
        var teamSize = duration <= 0 ? 1 : effort / duration;
        var monthlyCost = form.HourlyRate * form.MonthlyHoursPerPerson;
        var baseCost = (decimal)effort * monthlyCost;
        var riskReserve = baseCost * form.RiskReservePercent / 100m;

        return new ProjectEstimate
        {
            ProjectName = form.ProjectName.Trim(),
            Description = string.IsNullOrWhiteSpace(form.Description) ? null : form.Description.Trim(),
            EstimatedLinesOfCode = form.EstimatedLinesOfCode,
            HourlyRate = form.HourlyRate,
            MonthlyHoursPerPerson = form.MonthlyHoursPerPerson,
            ComplexityMultiplier = form.ComplexityMultiplier,
            RiskReservePercent = form.RiskReservePercent,
            Mode = form.Mode,
            CreatedAt = DateTime.UtcNow,
            KiloLinesOfCode = Round(kloc),
            EffortPersonMonths = Round((decimal)effort),
            DurationMonths = Round((decimal)duration),
            SuggestedTeamSize = Round((decimal)Math.Max(teamSize, 1)),
            BaseCost = RoundMoney(baseCost),
            RiskReserveAmount = RoundMoney(riskReserve),
            TotalCost = RoundMoney(baseCost + riskReserve)
        };
    }

    private static (double A, double B, double C, double D) GetCoefficients(CocomoMode mode)
    {
        return mode switch
        {
            CocomoMode.Organico => (2.4, 1.05, 2.5, 0.38),
            CocomoMode.SemiAcoplado => (3.0, 1.12, 2.5, 0.35),
            CocomoMode.Empotrado => (3.6, 1.20, 2.5, 0.32),
            _ => (2.4, 1.05, 2.5, 0.38)
        };
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
    private static decimal RoundMoney(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
