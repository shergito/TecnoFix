using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;
using System.Linq;

namespace TecnoFix.Controllers;

public class ReportesController : Controller
{
    private readonly IReporteRepository _repository;
    private readonly IReportService _reportService;

    public ReportesController(
        IReporteRepository repository,
        IReportService reportService)
    {
        _repository = repository;
        _reportService = reportService;
    }

    [HttpGet]
    [Authorize(Policy = "SoloAdmin")]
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

    [HttpGet]
    [Authorize(Policy = "SoloAdmin")]
    public async Task<IActionResult> DescargarExcel()
    {
        var ordenes = await _repository.ObtenerOrdenesParaReporteAsync();
        var contenido = _reportService.GenerarExcelOrdenes(ordenes);
        return File(
            contenido,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Reporte_TecnoFix_{DateTime.Now:yyyyMMdd}.xlsx");
    }

    [HttpGet]
    [Authorize(Policy = "SoloAdmin")]
    public async Task<IActionResult> DescargarPdf()
    {
        var ordenes = await _repository.ObtenerOrdenesParaReporteAsync();
        var contenido = _reportService.GenerarPdfOrdenes(ordenes);
        return File(contenido, "application/pdf", $"Reporte_TecnoFix_{DateTime.Now:yyyyMMdd}.pdf");
    }

    [HttpGet("/api/reportes/datos-grafico")]
    [Authorize(Roles = "Admin,Usuario")]
    public async Task<IActionResult> DatosGrafico()
    {
        var datos = await _repository.ObtenerDatosGraficoAsync();
        return Ok(datos);
    }
}