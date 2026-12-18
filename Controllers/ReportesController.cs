using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;
using System.Linq;

namespace TecnoFix.Controllers;

public class ReportesController : Controller
{
    private readonly IReporteRepository _repository;

    public ReportesController(IReporteRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        // Obtener el resumen de las órdenes
        var resumen = await _repository
            .ObtenerResumenOrdenesAsync();

        // Obtener clientes con órdenes pendientes
        var clientes = await _repository
            .ObtenerClientesConOrdenesPendientesAsync();

        // Convertir las entidades a DTO mediante LINQ
        var ordenesPendientes = clientes
            .SelectMany(cliente => cliente.Equipos
                .SelectMany(equipo => equipo.Ordenes
                    .Select(orden => new OrdenPendienteDto
                    {
                        Cliente = cliente.Nombre,
                        Equipo = equipo.Tipo + " " + equipo.Modelo,
                        Marca = equipo.Marca,
                        Problema = orden.ProblemaReportado,
                        Total = orden.Total
                    })))
            .ToList();

        // Construir el ViewModel
        var modelo = new ReporteViewModel
        {
            Resumen = resumen,
            ClientesPendientes = ordenesPendientes
        };

        return View(modelo);
    }
}