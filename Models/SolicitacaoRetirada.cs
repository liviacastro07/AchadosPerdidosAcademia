namespace AchadosPerdidos.Models;

public enum StatusSolicitacao { Pendente, Aprovada, Recusada }

public class SolicitacaoRetirada
{
    public int Id { get; set; }

    public int ObjetoId { get; set; }
    public Objeto? Objeto { get; set; }

    public int SolicitanteId { get; set; }
    public Usuario? Solicitante { get; set; }

    public string Mensagem { get; set; } = "";

    public StatusSolicitacao Status { get; set; } = StatusSolicitacao.Pendente;
}
