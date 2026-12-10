// Mostrar/ocultar senha
document.addEventListener("click", function (e) {
    var botao = e.target.closest("[data-alternar-senha]");
    if (!botao) return;

    var campo = botao.closest(".senha").querySelector("input");
    var mostrar = campo.type === "password";
    campo.type = mostrar ? "text" : "password";
    botao.setAttribute("aria-pressed", mostrar ? "true" : "false");
    botao.setAttribute("aria-label", mostrar ? "Ocultar senha" : "Mostrar senha");
});

// Envio de foto com pré-visualização
(function () {
    var entrada = document.getElementById("arquivoImagem");
    if (!entrada) return;

    var area = document.getElementById("area-upload");
    var previa = document.getElementById("previa");
    var acoes = document.getElementById("upload-acoes");
    var erro = document.getElementById("upload-erro");
    var remover = document.getElementById("remover-imagem");
    var flagRemover = document.getElementById("removerImagem");
    var limite = 5 * 1024 * 1024;
    var tipos = ["image/jpeg", "image/png", "image/webp"];

    function mostrar(src) {
        previa.src = src;
        area.classList.add("tem-imagem");
        acoes.classList.add("visivel");
    }

    function limpar() {
        entrada.value = "";
        previa.removeAttribute("src");
        area.classList.remove("tem-imagem");
        acoes.classList.remove("visivel");
    }

    entrada.addEventListener("change", function () {
        erro.textContent = "";
        var arquivo = entrada.files[0];
        if (!arquivo) return;

        if (tipos.indexOf(arquivo.type) === -1) {
            erro.textContent = "Envie uma imagem JPG, PNG ou WebP.";
            limpar();
            return;
        }
        if (arquivo.size > limite) {
            erro.textContent = "A imagem pode ter no máximo 5 MB.";
            limpar();
            return;
        }

        if (flagRemover) flagRemover.value = "false";
        mostrar(URL.createObjectURL(arquivo));
    });

    remover.addEventListener("click", function () {
        erro.textContent = "";
        limpar();
        if (flagRemover) flagRemover.value = "true";
    });
})();
