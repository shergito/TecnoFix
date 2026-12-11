using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Controllers;

public class ClientesController : Controller
{
    private readonly IRepository<Cliente> _repository;

    public ClientesController(
        IRepository<Cliente> repository)
    {
        _repository = repository;
    }

    // READ: Listar clientes
    public async Task<IActionResult> Index()
    {
        var clientes = await _repository.GetAllAsync();

        return View(clientes);
    }

    // CREATE: Mostrar formulario
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // CREATE: Guardar cliente
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Telefono,Correo,Direccion")]
        Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            await _repository.AddAsync(cliente);

            if (await _repository.SaveChangesAsync())
            {
                TempData["Mensaje"] =
                    "Cliente registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "", "No se pudo guardar el cliente.");
        }

        return View(cliente);
    }
}