using System.ComponentModel.DataAnnotations;

namespace AchadosPerdidos.Models;

public enum TipoObjeto { Perdido, Encontrado }

public enum StatusObjeto { Aberto, Devolvido }

public class Objeto
{
    public int Id { get; set; }

    public TipoObjeto Tipo { get; set; }

    [Required(ErrorMessage = "Informe o nome do objeto.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = "";

    [Required(ErrorMessage = "Descreva o objeto.")]
    [StringLength(500, ErrorMessage = "A descrição pode ter no máximo 500 caracteres.")]
    public string Descricao { get; set; } = "";

    [Required(ErrorMessage = "Informe o local.")]
    [StringLength(120, ErrorMessage = "O local pode ter no máximo 120 caracteres.")]
    public string Local { get; set; } = "";

    [DataType(DataType.Date)]
    public DateTime DataOcorrencia { get; set; }

    public StatusObjeto Status { get; set; } = StatusObjeto.Aberto;

    // Nome do arquivo da foto dentro de wwwroot/uploads (null = sem foto)
    [StringLength(100)]
    public string? Imagem { get; set; }

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
