using Microsoft.AspNetCore.Mvc;
using TecnoFix.Interfaces;
using TecnoFix.Models;
using TecnoFix.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace TecnoFix.Controllers;

[Authorize(Roles = "Admin,Usuario")]

public class ServiciosController : Controller
{
    private readonly IServicioRepository _repository;

    public ServiciosController(
        IServicioRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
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

    // Mostrar formulario

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ServicioCreateViewModel());
    }

    // Procesar formulario protegido

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        ServicioCreateViewModel vm)
    {
        // Validacion de precision financiera

        if (vm.Precio.HasValue &&
            decimal.Round(vm.Precio.Value, 2)
            != vm.Precio.Value)
        {
            ModelState.AddModelError(
                nameof(vm.Precio),
                "El precio solo puede tener dos decimales.");
        }

        // Si hay errores, volver al formulario

        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        // Mapeo manual a la entidad real

        var servicio = new Servicio
        {
            Nombre = vm.Nombre.Trim(),
            Descripcion = vm.Descripcion?.Trim(),
            Precio = vm.Precio!.Value,
            Activo = vm.Activo
        };

        await _repository.AddAsync(servicio);

        if (await _repository.SaveChangesAsync())
        {
            TempData["Mensaje"] =
                "Servicio registrado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        ModelState.AddModelError(
            "", "No se pudo registrar el servicio.");

        return View(vm);
    }
}