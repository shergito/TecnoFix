using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace TecnoFix.Controllers;

[Authorize(Roles = "Admin,Usuario")]

public class EquiposController : Controller
{
    private readonly IEquipoRepository _equipos;

    private readonly IRepository<Cliente> _clientes;

    // Inyeccion de dependencias

    public EquiposController(
        IEquipoRepository equipos,
        IRepository<Cliente> clientes)
    {
        _equipos = equipos;
        _clientes = clientes;
    }

    // GET: Equipos

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var lista = await _equipos
            .ObtenerListadoAsync();

        return View(lista);
    }

    // GET: Equipos/Create

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await CargarClientesAsync();

        return View(new EquipoRegistroViewModel());
    }

    // POST: Equipos/Create

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        EquipoRegistroViewModel formulario)
    {
        // Verificar que el cliente exista

        if (formulario.ClienteId.HasValue)
        {
            var cliente = await _clientes
                .GetByIdAsync(formulario.ClienteId.Value);

            if (cliente == null)
            {
                ModelState.AddModelError(
                    nameof(formulario.ClienteId),
                    "El cliente seleccionado no existe.");
            }
        }

        // Validacion del servidor

        if (ModelState.IsValid)
        {
            var equipo = new Equipo
            {
                ClienteId = formulario.ClienteId!.Value,

                Tipo = formulario.Tipo.Trim(),

                Marca = formulario.Marca.Trim(),

                Modelo = formulario.Modelo.Trim(),

                NumeroSerie =
                    formulario.NumeroSerie?.Trim()
                    ?? string.Empty
            };

            await _equipos.AddAsync(equipo);

            if (await _equipos.SaveChangesAsync())
            {
                TempData["Mensaje"] =
                    "Equipo registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "",
                "No se pudo registrar el equipo.");
        }

        // Recargar clientes si existen errores

        await CargarClientesAsync(
            formulario.ClienteId);

        return View(formulario);
    }

    // Cargar clientes desde PostgreSQL

    private async Task CargarClientesAsync(
        int? seleccionado = null)
    {
        var clientes = await _clientes.GetAllAsync();

        ViewBag.Clientes = new SelectList(
            clientes.OrderBy(c => c.Nombre),
            "Id",
            "Nombre",
            seleccionado);
    }
} 