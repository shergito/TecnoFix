using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Controllers;

public class ServiciosController : Controller
{
    private readonly IRepository<Servicio> _repository;

    public ServiciosController(
        IRepository<Servicio> repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index()
    {
        var servicios = await _repository.GetAllAsync();

        return View(servicios);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,Descripcion,Precio,Activo")]
        Servicio servicio)
    {
        if (ModelState.IsValid)
        {
            await _repository.AddAsync(servicio);

            if (await _repository.SaveChangesAsync())
            {
                TempData["Mensaje"] =
                    "Servicio registrado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(
                "", "No se pudo guardar el servicio.");
        }

        return View(servicio);
    }
}