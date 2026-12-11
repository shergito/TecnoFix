using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Controllers;

public class HomeController : Controller
{
    private readonly IRepository<Cliente> _clientes;
    private readonly IRepository<Servicio> _servicios;
    private readonly IRepository<Equipo> _equipos;
    private readonly IRepository<OrdenServicio> _ordenes;

    public HomeController(
        IRepository<Cliente> clientes,
        IRepository<Servicio> servicios,
        IRepository<Equipo> equipos,
        IRepository<OrdenServicio> ordenes)
    {
        _clientes = clientes;
        _servicios = servicios;
        _equipos = equipos;
        _ordenes = ordenes;
    }

    public async Task<IActionResult> Index()
    {
        var clientes = await _clientes.GetAllAsync();
        var servicios = await _servicios.GetAllAsync();
        var equipos = await _equipos.GetAllAsync();
        var ordenes = await _ordenes.GetAllAsync();

        var modelo = new DashboardViewModel
        {
            TotalClientes = clientes.Count(),
            TotalServicios = servicios.Count(),
            TotalEquipos = equipos.Count(),
            TotalOrdenes = ordenes.Count()
        };

        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id
                ?? HttpContext.TraceIdentifier
        });
    }
}