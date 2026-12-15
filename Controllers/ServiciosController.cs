using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;

namespace TecnoFix.Controllers;

public class ServiciosController : Controller
{
    private readonly IServicioRepository _repository;

    public ServiciosController(
        IServicioRepository repository)
    {
        _repository = repository;
    }

    // Listado con filtros avanzados

    public async Task<IActionResult> Index(
        ServicioFiltroViewModel filtro)
    {
        if (filtro.PrecioMinimo < 0 ||
            filtro.PrecioMaximo < 0)
        {
            ModelState.AddModelError(
                "", "Los precios no pueden ser negativos.");
        }

        if (filtro.PrecioMinimo.HasValue &&
            filtro.PrecioMaximo.HasValue &&
            filtro.PrecioMinimo > filtro.PrecioMaximo)
        {
            ModelState.AddModelError(
                "", "El precio minimo no puede superar al maximo.");
        }

        if (!ModelState.IsValid)
        {
            return View(filtro);
        }

        var resultado =
            await _repository.FiltrarAsync(filtro);

        return View(resultado);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new Servicio());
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