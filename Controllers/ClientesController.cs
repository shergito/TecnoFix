using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace TecnoFix.Controllers;

[Authorize(Roles = "Admin,Usuario")]

public class ClientesController : Controller
{
    private readonly IRepository<Cliente> _repository;

    public ClientesController(
        IRepository<Cliente> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var clientes = await _repository.GetAllAsync();

        var lista = clientes.Select(c => new ClienteListadoDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Telefono = c.Telefono,
            Correo = c.Correo,
            Direccion = c.Direccion
        }).ToList();

        return View(lista);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ClienteCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ClienteCreateViewModel vm)
    {
        // Validacion del servidor

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // Mapeo manual: ViewModel a entidad

        var cliente = new Cliente
        {
            Nombre = vm.Nombre.Trim(),
            Telefono = vm.Telefono.Trim(),
            Correo = vm.Correo?.Trim(),
            Direccion = vm.Direccion?.Trim()
        };

        await _repository.AddAsync(cliente);

        if (await _repository.SaveChangesAsync())
        {
            TempData["Mensaje"] =
                "Cliente registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(
            "", "No se pudo registrar el cliente.");

        return View(vm);
    }
}