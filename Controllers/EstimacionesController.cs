using CotizadorProyectos.Data;
using CotizadorProyectos.Models;
using CotizadorProyectos.Services;
using Microsoft.AspNetCore.Mvc;

namespace CotizadorProyectos.Controllers;

public class EstimacionesController(
    IProjectEstimateRepository repository,
    ICocomoCalculator calculator) : Controller
{
    public async Task<IActionResult> Index()
    {
        var estimates = await repository.GetAllAsync();
        return View(estimates);
    }

    public IActionResult Create()
    {
        return View(new ProjectEstimateForm());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProjectEstimateForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var estimate = calculator.Calculate(form);
        var id = await repository.AddAsync(estimate);
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Details(int id)
    {
        var estimate = await repository.GetByIdAsync(id);
        return estimate is null ? NotFound() : View(estimate);
    }
}
