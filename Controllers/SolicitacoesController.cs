using System.Security.Claims;
using AchadosPerdidos.Models;
using AchadosPerdidos.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AchadosPerdidos.Controllers;

[Authorize]
public class SolicitacoesController : Controller
{
    private readonly IRepository<Objeto> _objetos;
    private readonly IRepository<SolicitacaoRetirada> _solicitacoes;

    public SolicitacoesController(IRepository<Objeto> objetos, IRepository<SolicitacaoRetirada> solicitacoes)
    {
        _objetos = objetos;
        _solicitacoes = solicitacoes;
    }

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    // Pedir a retirada de um objeto
    [HttpPost]
    public async Task<IActionResult> Criar(int objetoId, string? mensagem)
    {
        var userId = UserId;

        var objeto = await _objetos.BuscarTodos().FirstOrDefaultAsync(o => o.Id == objetoId);
        if (objeto == null) return NotFound();

        var jaPendente = await _solicitacoes.BuscarTodos().AnyAsync(s =>
            s.ObjetoId == objetoId && s.SolicitanteId == userId && s.Status == StatusSolicitacao.Pendente);

        if (string.IsNullOrWhiteSpace(mensagem) || mensagem.Length > 500)
        {
            TempData["Msg"] = "Escreva uma mensagem de até 500 caracteres.";
        }
        else if (objeto.UsuarioId == userId || objeto.Status == StatusObjeto.Devolvido || jaPendente)
        {
            TempData["Msg"] = "Não é possível solicitar este objeto.";
        }
        else
        {
            _solicitacoes.Adicionar(new SolicitacaoRetirada
            {
                ObjetoId = objetoId,
                SolicitanteId = userId,
                Mensagem = mensagem.Trim()
            });
            await _solicitacoes.SalvarAsync();
            TempData["Msg"] = "Solicitação enviada.";
        }

        return RedirectToAction("Detalhes", "Objetos", new { id = objetoId });
    }

    // Aprovar ou recusar (só o dono do objeto)
    [HttpPost]
    public async Task<IActionResult> Responder(int id, bool aprovar)
    {
        var userId = UserId;

        var solicitacao = await _solicitacoes.BuscarTodos()
            .FirstOrDefaultAsync(s => s.Id == id && s.Objeto!.UsuarioId == userId);
        if (solicitacao == null) return NotFound();

        if (solicitacao.Status == StatusSolicitacao.Pendente)
        {
            solicitacao.Status = aprovar ? StatusSolicitacao.Aprovada : StatusSolicitacao.Recusada;
            await _solicitacoes.SalvarAsync();
        }

        return RedirectToAction("Detalhes", "Objetos", new { id = solicitacao.ObjetoId });
    }
}
