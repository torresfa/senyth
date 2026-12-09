# Migrações do Senyth

O projeto agora executa apenas as migrações PostgreSQL em `Migrations/Postgres/`.
Os arquivos `.cs` diretamente em `Migrations/` são o histórico Oracle e as
tentativas anteriores de conversão. Eles foram preservados, mas estão excluídos
da compilação em `senyth.csproj`; não os reative para atualizar o Supabase.

Criar uma migração com outro nome não reinicia o histórico do EF. O comando
`database update` aplica todas as migrações descobertas desde a primeira. Esse
era o motivo do erro `42704: type "number" does not exist`.

## Configuração e aplicação

`Program.cs` e `Data/AppDbContextFactory.cs` usam Npgsql e a chave
`ConnectionStrings:AppDbConnection`. Configure-a no User Secrets do projeto
(`senyth-development`) ou em `ConnectionStrings__AppDbConnection` no ambiente.
Use o formato Npgsql `Host=...;Port=5432;Database=postgres;Username=...;Password=...;SSL Mode=Require`.
Copie host, porta e usuário da conexão direta ou Session pooler do painel.
Se a rede local não tiver rota IPv6, a conexão direta
(`db.<id-do-projeto>.supabase.co:5432`) falha com `No route to host` antes
de validar a senha ou executar as migrações. Nesse caso, no painel do Supabase,
abra **Connect → Session pooler** e use o host exibido ali, porta `5432` e
usuário `postgres.<id-do-projeto>`, mantendo `Database=postgres`, a senha do
banco e `SSL Mode=Require`. O host do pooler não pode ser inferido pela região;
copie-o do painel. Não use Transaction pooler (`6543`) para este backend EF.
Atualize o mesmo segredo usado por `dotnet run` e `dotnet ef`, depois execute
o `--preflight` abaixo para testar a conexão antes de aplicar migrações.
Não publique a senha nem a saída de `dotnet user-secrets list`.

Execute na raiz do projeto, após configurar o destino:

```bash
dotnet build
dotnet run --project tests/Migrations.Checks/Migrations.Checks.csproj -- --preflight
dotnet ef database update --context AppDbContext
dotnet run --project tests/Migrations.Checks/Migrations.Checks.csproj -- --database
```

O preflight consulta apenas metadados e interrompe se houver tabelas da aplicação
sem o novo histórico, ou migrações desconhecidas. Nesses casos, revise o destino
antes de aplicar; não apague tabelas nem manipule o histórico para forçar o comando.

Não é necessário criar outra migração inicial. A `InitialSupabase` cria as cinco
tabelas, IDs gerados, relacionamento entre imagens e OS, índices únicos de
e-mail e usuário e datas de finalização UTC (`timestamp with time zone`).
A `EnvioEmailFinalizacaoOs` acrescenta à OS somente o instante do envio e uma
mensagem genérica de falha, permitindo exibir o resultado e repetir o envio.
A `VerificacaoEmailPersistida` cria `EmailVerificacaoDB` (hash dos códigos de
cadastro, com RLS), muda `ServicoDB.Valor` para `numeric(12,2)` e acrescenta
`OsImagemDB.NomeArquivo`, usado pelas fotos guardadas em `App_Data/uploads`.

## E-mail de conclusão

Ao mudar a OS para `Concluído`, a API gera um relatório HTML, envia-o no corpo
e como anexo ao e-mail cadastrado do cliente e registra o resultado. Se o SMTP
estiver indisponível, a OS permanece concluída e o painel oferece **Reenviar
e-mail**. Usuários autenticados também podem baixar o relatório; somente admins
podem concluir a OS ou solicitar novo envio.

Configure o servidor SMTP em User Secrets, nunca em `appsettings.json`:

```bash
dotnet user-secrets set "Email:Smtp:Host" "smtp.seu-provedor.com"
dotnet user-secrets set "Email:Smtp:Port" "587"
dotnet user-secrets set "Email:Smtp:EnableSsl" "true"
dotnet user-secrets set "Email:Smtp:FromAddress" "atendimento@seudominio.com"
dotnet user-secrets set "Email:Smtp:FromName" "Senyth"
dotnet user-secrets set "Email:Smtp:Username" "atendimento@seudominio.com"
dotnet user-secrets set "Email:Smtp:Password" "SENHA-OU-TOKEN-SMTP"
```

Use as informações fornecidas pelo seu provedor. Em serviços que exigem
autenticação em duas etapas, normalmente é necessário um token ou senha de
aplicativo em vez da senha normal da conta.

## Acesso e dados

RLS está habilitada em todas as tabelas da aplicação, sem políticas públicas. O acesso continua
pela API ASP.NET/JWT, usando a conexão de backend com o proprietário das tabelas.
`anon` e `authenticated` do Supabase não recebem políticas que liberem esses
dados. O schema da aplicação é `public`; Supabase Auth e Storage não são alterados.
Se adotar um usuário PostgreSQL restrito para a execução, configure também as
políticas e permissões específicas para esse usuário antes de trocar a conexão.

Esta inicialização cria o esquema; não transfere os dados nem as imagens do
Oracle. A importação precisa preservar IDs, hashes de senha e relacionamentos,
converter datas para UTC e ajustar as sequências de identidade ao maior ID
importado. Usuários/e-mails duplicados devem ser resolvidos antes da importação.

## Próximas alterações

```bash
dotnet ef migrations add NomeDaAlteracao --context AppDbContext --output-dir Migrations/Postgres
dotnet run --project tests/Migrations.Checks/Migrations.Checks.csproj
```

As verificações atuais cobrem as quatro migrações PostgreSQL. Quando adicionar uma
nova, atualize a expectativa da lista de migrações no teste, mantendo a proibição
do histórico Oracle. O snapshot ativo também fica em `Migrations/Postgres/`.

O rollback da inicial remove as tabelas e dados e só deve ser executado em um
banco descartável. Para recuperar um banco com dados, use backup e um plano
de restauração; não execute `database update 0` no Supabase em uso.

Referências: [migrações por provider no EF Core](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/providers),
[conexões Supabase](https://supabase.com/docs/guides/database/connecting-to-postgres),
[segurança dos dados](https://supabase.com/docs/guides/database/secure-data).
