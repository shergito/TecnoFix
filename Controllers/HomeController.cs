using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using Microsoft.AspNetCore.Authorization;

namespace TecnoFix.Controllers;

[Authorize(Roles = "Admin,Usuario")]

public class HomeController : Controller
{
    private readonly IRepository<Cliente> _clientes;
    private readonly IServicioRepository _servicios;
    private readonly IRepository<Equipo> _equipos;
    private readonly IRepository<OrdenServicio> _ordenes;

    public HomeController(
        IRepository<Cliente> clientes,
        IServicioRepository servicios,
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
        var modelo = new DashboardViewModel
        {
            TotalClientes = await _clientes.CountAsync(),
            TotalServicios = await _servicios.ContarActivosAsync(),
            TotalEquipos = await _equipos.CountAsync(),
            TotalOrdenes = await _ordenes.CountAsync()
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