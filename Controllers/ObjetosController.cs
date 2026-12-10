using System.Security.Claims;
using AchadosPerdidos.Models;
using AchadosPerdidos.Repository;
using AchadosPerdidos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AchadosPerdidos.Controllers;

[Authorize]
public class ObjetosController : Controller
{
    private readonly IRepository<Objeto> _objetos;
    private readonly IRepository<SolicitacaoRetirada> _solicitacoes;
    private readonly ArmazenamentoImagem _imagens;

    public ObjetosController(IRepository<Objeto> objetos, IRepository<SolicitacaoRetirada> solicitacoes, ArmazenamentoImagem imagens)
    {
        _objetos = objetos;
        _solicitacoes = solicitacoes;
        _imagens = imagens;
    }

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // Lista e pesquisa
    public async Task<IActionResult> Index(string? busca, TipoObjeto? tipo, StatusObjeto? status, bool meus)
    {
        var userId = UserId;
        IQueryable<Objeto> consulta = _objetos.BuscarTodos();

        if (!string.IsNullOrWhiteSpace(busca))
        {
            busca = busca.Trim();
            consulta = consulta.Where(o => o.Nome.Contains(busca) || o.Descricao.Contains(busca) || o.Local.Contains(busca));
        }
        if (tipo.HasValue) consulta = consulta.Where(o => o.Tipo == tipo);
        if (status.HasValue) consulta = consulta.Where(o => o.Status == status);
        if (meus) consulta = consulta.Where(o => o.UsuarioId == userId);

        ViewData["busca"] = busca;
        ViewData["tipo"] = tipo;
        ViewData["status"] = status;
        ViewData["meus"] = meus;

        return View(await consulta.OrderByDescending(o => o.Id).ToListAsync());
    }

    public async Task<IActionResult> Detalhes(int id)
    {
        var userId = UserId;

        var objeto = await _objetos.BuscarTodos().Include(o => o.Usuario).FirstOrDefaultAsync(o => o.Id == id);
        if (objeto == null) return NotFound();

        var dono = objeto.UsuarioId == userId;

        var solicitacoes = _solicitacoes.BuscarTodos()
            .Include(s => s.Solicitante)
            .Where(s => s.ObjetoId == id);
        if (!dono) solicitacoes = solicitacoes.Where(s => s.SolicitanteId == userId);

        return View(new ObjetoDetalhesViewModel
        {
            Objeto = objeto,
            Dono = dono,
            Solicitacoes = await solicitacoes.OrderByDescending(s => s.Id).ToListAsync()
        });
    }

    // Registrar
    [HttpGet]
    public IActionResult Criar(TipoObjeto tipo) =>
        View("Form", new Objeto { Tipo = tipo, DataOcorrencia = DateTime.Today });

    [HttpPost]
    public async Task<IActionResult> Criar([Bind("Tipo,Nome,Descricao,Local,DataOcorrencia")] Objeto objeto, IFormFile? arquivoImagem)
    {
        if (ModelState.IsValid && arquivoImagem is { Length: > 0 })
        {
            var resultado = await _imagens.SalvarAsync(arquivoImagem);
            if (resultado.Erro != null) ModelState.AddModelError("arquivoImagem", resultado.Erro);
            else objeto.Imagem = resultado.Nome;
        }

        if (!ModelState.IsValid) return View("Form", objeto);

        objeto.UsuarioId = UserId;
        _objetos.Adicionar(objeto);
        await _objetos.SalvarAsync();

        return RedirectToAction("Detalhes", new { id = objeto.Id });
    }

    // Editar (só o dono)
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var userId = UserId;
        var objeto = await _objetos.BuscarTodos().FirstOrDefaultAsync(o => o.Id == id && o.UsuarioId == userId);
        if (objeto == null) return NotFound();

        return View("Form", objeto);
    }

    [HttpPost]
    public async Task<IActionResult> Editar(int id, [Bind("Nome,Descricao,Local,DataOcorrencia")] Objeto dados, IFormFile? arquivoImagem, bool removerImagem)
    {
        var userId = UserId;
        var objeto = await _objetos.BuscarTodos().FirstOrDefaultAsync(o => o.Id == id && o.UsuarioId == userId);
        if (objeto == null) return NotFound();

        string? novaImagem = null;
        if (ModelState.IsValid && arquivoImagem is { Length: > 0 })
        {
            var resultado = await _imagens.SalvarAsync(arquivoImagem);
            if (resultado.Erro != null) ModelState.AddModelError("arquivoImagem", resultado.Erro);
            else novaImagem = resultado.Nome;
        }

        if (!ModelState.IsValid)
        {
            dados.Id = id;
            dados.Tipo = objeto.Tipo;
            dados.Imagem = objeto.Imagem;
            return View("Form", dados);
        }

        objeto.Nome = dados.Nome;
        objeto.Descricao = dados.Descricao;
        objeto.Local = dados.Local;
        objeto.DataOcorrencia = dados.DataOcorrencia;

        // Foto nova substitui a antiga; "remover" apaga sem trocar
        var imagemAntiga = objeto.Imagem;
        if (novaImagem != null)
        {
            objeto.Imagem = novaImagem;
        }
        else if (removerImagem)
        {
            objeto.Imagem = null;
        }

        await _objetos.SalvarAsync();

        if (imagemAntiga != objeto.Imagem) _imagens.Excluir(imagemAntiga);

        return RedirectToAction("Detalhes", new { id });
    }

    // Alterna entre Aberto e Devolvido (só o dono)
    [HttpPost]
    public async Task<IActionResult> AlterarStatus(int id)
    {
        var userId = UserId;
        var objeto = await _objetos.BuscarTodos().FirstOrDefaultAsync(o => o.Id == id && o.UsuarioId == userId);
        if (objeto == null) return NotFound();

        objeto.Status = objeto.Status == StatusObjeto.Aberto ? StatusObjeto.Devolvido : StatusObjeto.Aberto;
        await _objetos.SalvarAsync();

        return RedirectToAction("Detalhes", new { id });
    }

    // Excluir (só o dono; as solicitações do objeto saem junto)
    [HttpPost]
    public async Task<IActionResult> Excluir(int id)
    {
        var userId = UserId;
        var objeto = await _objetos.BuscarTodos().FirstOrDefaultAsync(o => o.Id == id && o.UsuarioId == userId);
        if (objeto == null) return NotFound();

        var imagem = objeto.Imagem;
        _objetos.Excluir(objeto);
        await _objetos.SalvarAsync();
        _imagens.Excluir(imagem);

        return RedirectToAction("Index");
    }
}
