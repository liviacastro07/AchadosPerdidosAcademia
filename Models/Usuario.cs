using System.ComponentModel.DataAnnotations;

namespace AchadosPerdidos.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    public string NumeroRegistro { get; set; } = "";

    [Required, StringLength(120)]
    public string Nome { get; set; } = "";

    [Required, StringLength(160)]
    public string Email { get; set; } = "";

    [Required, StringLength(300)]
    public string SenhaHash { get; set; } = "";
}
