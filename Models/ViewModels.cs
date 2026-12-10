using System.ComponentModel.DataAnnotations;

namespace AchadosPerdidos.Models;

public class CadastroViewModel
{
    [Required(ErrorMessage = "Informe seu nome.")]
    [StringLength(120, ErrorMessage = "O nome pode ter no máximo 120 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Informe o nº de registro.")]
    [StringLength(30, ErrorMessage = "O nº de registro pode ter no máximo 30 caracteres.")]
    public string NumeroRegistro { get; set; } = "";

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(160)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Crie uma senha.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = "";
}

public class ObjetoDetalhesViewModel
{
    public Objeto Objeto { get; set; } = null!;
    public bool Dono { get; set; }

    // Dono do objeto: todas as solicitações. Outros usuários: só as próprias.
    public List<SolicitacaoRetirada> Solicitacoes { get; set; } = new();
}
