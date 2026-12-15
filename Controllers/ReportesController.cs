using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Controllers;

public class ReportesController : Controller
{
    private readonly IReporteRepository _repository;

    public ReportesController(
        IReporteRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var modelo = new ReporteViewModel
        {
            Resumen = await _repository
                .ObtenerResumenOrdenesAsync(),

            ClientesPendientes = await _repository
                .ObtenerClientesConOrdenesPendientesAsync()
        };

        return View(modelo);
    }
}