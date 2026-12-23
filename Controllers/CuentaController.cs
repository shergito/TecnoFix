using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TecnoFix.Models;
using TecnoFix.ViewModels;

namespace TecnoFix.Controllers;

public class CuentaController : Controller
{
    private readonly UserManager<ApplicationUser> _usuarios;
    private readonly SignInManager<ApplicationUser> _sesion;

    public CuentaController(UserManager<ApplicationUser> usuarios,
                            SignInManager<ApplicationUser> sesion)
    {
        _usuarios = usuarios;
        _sesion = sesion;
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Registro() => View(new RegistroViewModel());

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Registro(RegistroViewModel vm)
    {
        if (!ModelState.IsValid) return View(vm);

        var usuario = new ApplicationUser
        {
            UserName = vm.Correo.Trim(),
            Email = vm.Correo.Trim()
        };
        var resultado = await _usuarios.CreateAsync(usuario, vm.Contrasena);
        if (!resultado.Succeeded)
        {
            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(vm);
        }

        // El rol nunca se toma del formulario.
        var rol = await _usuarios.AddToRoleAsync(usuario, "Usuario");
        if (!rol.Succeeded)
        {
            await _usuarios.DeleteAsync(usuario);
            ModelState.AddModelError(string.Empty, "No se pudo completar el registro.");
            return View(vm);
        }

        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel vm, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(vm);

        var resultado = await _sesion.PasswordSignInAsync(
            vm.Correo.Trim(), vm.Contrasena, vm.Recordar, lockoutOnFailure: true);

        if (resultado.Succeeded)
        {
            if (Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl!);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "No se pudo iniciar sesión. Verifique sus datos o intente más tarde.");
        return View(vm);
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _sesion.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous, HttpGet]
    public IActionResult AccesoDenegado()
    {
        Response.StatusCode = 403;
        return View();
    }
}
