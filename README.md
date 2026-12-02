# AdUberaba API

O backend usa ASP.NET Core, EF Core e SQL Server, com alvo .NET 10.

## Segredos de desenvolvimento

Não mantenha chaves JWT, credenciais SMTP ou connection strings com credenciais em arquivos versionados. Para configurar uma chave JWT local com User Secrets:

```powershell
dotnet user-secrets set "Jwt:Key" "<chave aleatória com pelo menos 32 caracteres>" --project AdUberaba.Api
```

Em produção, configure `Jwt__Key`, `ConnectionStrings__DefaultConnection` e as opções de SMTP no ambiente seguro da hospedagem. Não reutilize a chave local em produção.

## Área do Ministro

Um administrador cadastra ministros em `POST /api/ministers` (JWT com perfil `admin`). Informe usuário, e-mail, nome e sobrenome; a senha provisória é gerada e enviada ao e-mail cadastrado. Se o SMTP falhar, a criação é desfeita e a API informa erro. O ministro precisa alterar a senha no primeiro login.

`POST /api/auth/first-access` reenvia uma senha provisória para ministros já cadastrados; por segurança, a resposta não informa se a conta existe. As solicitações para o mesmo e-mail têm intervalo mínimo de um minuto. A senha expira em 24 horas e, após o login, a API bloqueia as demais operações até que o ministro defina uma senha pessoal com pelo menos 12 caracteres.

### Primeiro administrador local

O banco começa sem contas. Com a API em `Development` e acessada pelo próprio computador, abra `/setup-admin` no Angular e crie o primeiro administrador com uma senha escolhida por você (mínimo 12 caracteres). O endpoint `POST /api/setup/admin` só funciona enquanto não houver administrador e não fica disponível fora de `Development` ou em conexões remotas. Depois, entre em `/login` e use **Cadastro de ministros** para incluir ministros.

### SMTP

Configure o SMTP com variáveis de ambiente ou User Secrets. Não armazene credenciais de e-mail no repositório:

```text
Email__SmtpHost
Email__SmtpPort
Email__Username
Email__Password
Email__FromAddress
Email__FromName
Email__EnableSsl
```

`Email__Username` e `Email__Password` podem ficar vazios quando o servidor SMTP não exigir autenticação. Configure também a connection string e as opções JWT pelos mecanismos seguros do ambiente.

## Banco de dados local

A migration inicial cria `Congregations`, `Members` e `Users`, incluindo os campos de primeiro acesso:

```powershell
dotnet ef database update --project AdUberaba.Api --startup-project AdUberaba.Api
```

## Perfil

O ministro pode atualizar nome, sobrenome, telefone e cargo no próprio perfil. O e-mail e o nome de usuário são somente leitura nesta tela.
