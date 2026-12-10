namespace AchadosPerdidos.Services;

public record ResultadoImagem(string? Nome, string? Erro);

// Guarda as fotos dos objetos em wwwroot/uploads.
// O tipo do arquivo é decidido pelo conteúdo (assinatura), nunca pelo nome enviado.
public class ArmazenamentoImagem
{
    public const long TamanhoMaximo = 5 * 1024 * 1024; // 5 MB

    private readonly string _pasta;

    public ArmazenamentoImagem(IWebHostEnvironment env)
    {
        _pasta = Path.Combine(env.WebRootPath ?? Path.Combine(env.ContentRootPath, "wwwroot"), "uploads");
    }

    public async Task<ResultadoImagem> SalvarAsync(IFormFile arquivo)
    {
        if (arquivo.Length == 0)
            return new(null, "A imagem enviada está vazia.");
        if (arquivo.Length > TamanhoMaximo)
            return new(null, "A imagem pode ter no máximo 5 MB.");

        var extensao = await DetectarExtensaoAsync(arquivo);
        if (extensao == null)
            return new(null, "Envie uma imagem JPG, PNG ou WebP.");

        Directory.CreateDirectory(_pasta);
        var nome = Guid.NewGuid().ToString("N") + extensao;

        await using var destino = File.Create(Path.Combine(_pasta, nome));
        await arquivo.CopyToAsync(destino);

        return new(nome, null);
    }

    public void Excluir(string? nome)
    {
        // GetFileName impede que um valor adulterado aponte para fora da pasta
        if (string.IsNullOrWhiteSpace(nome)) return;
        var caminho = Path.Combine(_pasta, Path.GetFileName(nome));
        if (File.Exists(caminho)) File.Delete(caminho);
    }

    private static async Task<string?> DetectarExtensaoAsync(IFormFile arquivo)
    {
        var cabecalho = new byte[12];
        await using var fluxo = arquivo.OpenReadStream();
        var lidos = await fluxo.ReadAsync(cabecalho.AsMemory(0, cabecalho.Length));
        if (lidos < 12) return null;

        if (cabecalho[0] == 0xFF && cabecalho[1] == 0xD8 && cabecalho[2] == 0xFF) return ".jpg";

        if (cabecalho[0] == 0x89 && cabecalho[1] == 0x50 && cabecalho[2] == 0x4E && cabecalho[3] == 0x47) return ".png";

        // WebP: "RIFF" .... "WEBP"
        if (cabecalho[0] == 0x52 && cabecalho[1] == 0x49 && cabecalho[2] == 0x46 && cabecalho[3] == 0x46 &&
            cabecalho[8] == 0x57 && cabecalho[9] == 0x45 && cabecalho[10] == 0x42 && cabecalho[11] == 0x50) return ".webp";

        return null;
    }
}
