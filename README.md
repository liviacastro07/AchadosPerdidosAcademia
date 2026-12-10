# Achados e Perdidos da Academia

Aplicação web para registrar, procurar e devolver objetos perdidos e encontrados na academia.

## Tecnologias

- C# e ASP.NET Core MVC (.NET 10)
- Entity Framework Core + MySQL (XAMPP)
- Repository (`IRepository<T>` e `Repository<T>`)
- Login por cookie
- Hash de senha com Argon2id
- Upload de foto do objeto (JPG, PNG ou WebP, até 5 MB), salvo em `wwwroot/uploads`

## Estrutura

```text
Controllers/   Conta (login/cadastro), Objetos, Solicitacoes
Data/          AppDbContext
Models/        Usuario, Objeto, SolicitacaoRetirada e ViewModels
Repository/    Interface e implementação do Repository
Services/      Hash de senha (Argon2id) e armazenamento de imagens
Views/         Telas Razor
wwwroot/css/   Estilo (um único arquivo)
wwwroot/js/    Mostrar/ocultar senha e pré-visualização da foto
wwwroot/uploads/ Fotos enviadas (não vai para o Git)
```

## Funcionalidades

- Cadastro e login (e-mail ou nº de registro + senha, com botão de mostrar/ocultar senha)
- Registrar objeto perdido ou encontrado, com foto opcional (trocar ou remover na edição)
- Pesquisar por nome, descrição ou local, com filtro de tipo, situação e "só os meus"
- Editar, excluir e marcar como devolvido (apenas quem registrou)
- Solicitar a retirada de um objeto
- Aprovar ou recusar solicitações (apenas quem registrou); ao aprovar, o e-mail de contato é liberado

## Como executar

1. No XAMPP, inicie o MySQL.
2. Em `http://localhost/phpmyadmin`, crie o banco `achados_perdidos` (collation `utf8mb4_unicode_ci`). Se ele já existia de uma versão anterior, apague e crie de novo.
3. Se necessário, ajuste a conexão em `appsettings.json` (padrão: usuário `root`, sem senha).
4. Na pasta que contém o `.csproj`:

```powershell
dotnet restore
dotnet run --launch-profile http
```

5. Abra `http://localhost:5080`, crie uma conta e use.

As tabelas são criadas automaticamente na primeira execução (`EnsureCreated`). Se alterar as entidades depois, recrie o banco.

### Atualizando um banco que já existe

A tabela `Objetos` ganhou a coluna `Imagem`. Você pode recriar o banco (como acima) ou apenas rodar no phpMyAdmin:

```sql
ALTER TABLE Objetos ADD COLUMN Imagem varchar(100) NULL;
```
