# Portfolio

## Configuração por ambiente

Em `Development`, a aplicação funciona sem PostgreSQL ou Azure Blob quando
`ConnectionStrings:Portfolio` não está definida. Nesse modo, a página pública
usa `DemoPortfolioDataService` e os recursos locais de `wwwroot/images/demo`;
uploads persistentes ficam indisponíveis.

Em `Production`, configure os valores por variáveis de ambiente ou por um
provedor de segredos, nunca neste repositório:

| Variável | Finalidade |
| --- | --- |
| `ConnectionStrings__Portfolio` | Conexão PostgreSQL obrigatória |
| `Blob__ServiceUri` | URI HTTPS da conta Azure Blob |
| `Blob__Container` | Container de ativos |
| `Admin__Password` | Senha do painel administrativo |

A identidade gerenciada do host precisa da função **Storage Blob Data
Contributor** no escopo do container. O startup valida os nomes e o formato
das configurações, mas não consegue confirmar identidade, permissões nem
conectividade sem acessar a infraestrutura.

`Database:ApplyMigrationsOnStartup` é habilitada por padrão apenas em
Development. Mantenha-a desabilitada em Production e aplique as migrations
aprovadas separadamente. A ordem no repositório é:

1. `20260929015125_InitialPostgreSQL`
2. `20261213200218_AddContentArchitecture`
3. `20261215230736_AddProjectType`

`Migrations/AddContentArchitecture.sql` é uma alternativa manual para a
segunda migration e grava seu identificador no histórico do EF Core. Não
execute o script e a migration EF um após o outro. A migration de arquitetura
não transfere conteúdo das tabelas legadas para as novas tabelas de tradução;
confirme e migre manualmente qualquer conteúdo legado necessário antes da
publicação.