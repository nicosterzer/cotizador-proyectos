using System.ComponentModel.DataAnnotations;

namespace CotizadorProyectos.Models;

public class ProjectEstimateForm
{
    [Required(ErrorMessage = "Ingresá el nombre del proyecto.")]
    [StringLength(160, ErrorMessage = "El nombre no puede superar los 160 caracteres.")]
    [Display(Name = "Proyecto")]
    public string ProjectName { get; set; } = string.Empty;

    [StringLength(1200, ErrorMessage = "La descripción no puede superar los 1200 caracteres.")]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Range(100, 5_000_000, ErrorMessage = "Ingresá entre 100 y 5.000.000 líneas.")]
    [Display(Name = "Líneas de código estimadas")]
    public int EstimatedLinesOfCode { get; set; } = 10_000;

    [Range(1, 500, ErrorMessage = "Ingresá un valor entre 1 y 500.")]
    [Display(Name = "Tarifa por hora")]
    public decimal HourlyRate { get; set; } = 30;

    [Range(80, 220, ErrorMessage = "Ingresá un valor entre 80 y 220.")]
    [Display(Name = "Horas mensuales por persona")]
    public int MonthlyHoursPerPerson { get; set; } = 160;

    [Range(0.5, 3.0, ErrorMessage = "El multiplicador debe estar entre 0,5 y 3,0.")]
    [Display(Name = "Multiplicador de complejidad")]
    public decimal ComplexityMultiplier { get; set; } = 1.00m;

    [Range(0, 100, ErrorMessage = "La reserva debe estar entre 0% y 100%.")]
    [Display(Name = "Reserva de riesgo (%)")]
    public decimal RiskReservePercent { get; set; } = 15;

    [Display(Name = "Modo COCOMO")]
    public CocomoMode Mode { get; set; } = CocomoMode.Organico;
}
