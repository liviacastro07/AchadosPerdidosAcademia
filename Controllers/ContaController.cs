using System.Security.Claims;
using AchadosPerdidos.Models;
using AchadosPerdidos.Repository;
using AchadosPerdidos.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AchadosPerdidos.Controllers;

public class ContaController : Controller
{
    private readonly IRepository<Usuario> _usuarios;

    public ContaController(IRepository<Usuario> usuarios) => _usuarios = usuarios;

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string? identificador, string? senha)
    {
        identificador = (identificador ?? "").Trim();
        var email = identificador.ToLower();

        // Entra com e-mail ou com o nº de registro
        var usuario = await _usuarios.BuscarTodos()
            .FirstOrDefaultAsync(u => u.Email == email || u.NumeroRegistro == identificador);

        if (usuario == null || !SenhaHasher.Verificar(senha ?? "", usuario.SenhaHash))
        {
            ViewBag.Erro = "E-mail/nº de registro ou senha incorretos.";
            return View();
        }

        await EntrarAsync(usuario);
        return RedirectToAction("Index", "Objetos");
    }

    [HttpGet]
    public IActionResult Cadastro() => View(new CadastroViewModel());

    [HttpPost]
    public async Task<IActionResult> Cadastro(CadastroViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var email = model.Email.Trim().ToLower();
        var registro = model.NumeroRegistro.Trim();

        if (await _usuarios.BuscarTodos().AnyAsync(u => u.Email == email || u.NumeroRegistro == registro))
        {
            ModelState.AddModelError("", "E-mail ou nº de registro já cadastrado.");
            return View(model);
        }

        var usuario = new Usuario
        {
            Nome = model.Nome.Trim(),
            NumeroRegistro = registro,
            Email = email,
            SenhaHash = SenhaHasher.Hash(model.Senha)
        };

        _usuarios.Adicionar(usuario);
        await _usuarios.SalvarAsync();

        await EntrarAsync(usuario);
        return RedirectToAction("Index", "Objetos");
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction("Login");
    }

    private Task EntrarAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome)
        };
        var identidade = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        return HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identidade));
    }
}
