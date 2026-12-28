# FreteSim

Simulador de fretes para comparar preços e prazos de transportadoras fictícias. A proposta é informar os CEPs, o peso e as dimensões de uma encomenda, comparar opções e consultar o histórico das simulações.

**Em desenvolvimento · Etapa 2 de 11** — Modelo relacional e dados iniciais. A solução ainda não contém uma API executável.

## Ambiente local

- [SDK do .NET 10](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0) e Git.
- Docker com suporte a contêineres Linux para o SQL Server 2022 Developer.
- Editor de preferência, como VS Code com C# Dev Kit.

Na raiz do repositório, confira o ambiente com o Docker em execução.

```sh
dotnet --version
dotnet sln FreteSim.slnx list
docker info --format '{{.OSType}}'
docker pull mcr.microsoft.com/mssql/server:2022-latest
```

O SDK deve ser da série 10.0 e o Docker deve indicar `linux`. A solução começa vazia. O último comando baixa a imagem sem iniciar o banco.

## Modelo relacional

```mermaid
erDiagram
    Cotacoes ||--o{ ResultadosCotacoes : recebe
    Transportadoras ||--o{ ResultadosCotacoes : oferece
```

| Tabela | O que cada linha representa |
| --- | --- |
| Transportadoras | Cadastro atual, tarifa base em reais, valor por kg, prazo base em dias e situação de atividade. |
| Cotacoes | Uma solicitação com data UTC, CEPs de oito dígitos, peso em kg e dimensões em cm. |
| ResultadosCotacoes | Uma oferta de uma transportadora para uma cotação, com nome, valor em reais e prazo no momento da simulação. |

Cada tabela possui uma chave primária `Id`. Duas chaves estrangeiras ligam cada oferta à solicitação e à transportadora. O par `(CotacaoId, TransportadoraId)` é único porque nesta versão cada empresa oferece um único serviço por simulação.

Para consultar o histórico, leia o nome, o valor e o prazo de `ResultadosCotacoes`. O cadastro pode mudar depois. Uma transportadora com ofertas registradas deve ser desativada para preservar os vínculos.

### Como verificar no SQL Server

1. Em uma instância de desenvolvimento do SQL Server 2022, crie um banco vazio com `CREATE DATABASE FreteSim;`. Selecione esse banco antes de executar os arquivos.
2. Execute [01-modelo.sql](sql/01-modelo.sql) uma única vez. O script cria as tabelas e insere quatro transportadoras fictícias na mesma transação.
3. Execute [02-verificar.sql](sql/02-verificar.sql) com os cadastros iniciais intactos. O teste simula uma oferta e altera a empresa. A consulta deve mostrar Rota Nova no cadastro atual e Rota Serena na oferta original, com R$ 19,90 e 7 dias. O preço é ilustrativo.
4. Rode `SELECT * FROM dbo.Transportadoras;` e confira que o teste desfez a alteração. O SQL Server pode reservar números de ID mesmo quando a transação é desfeita.

## Roteiro

1. Preparar o ambiente e a solução .NET.
2. Modelar transportadoras, cotações e resultados.
3. Conectar a API ASP.NET Core ao SQL Server com EF Core e configurar Swagger.
4. Cadastrar e editar transportadoras, tarifas, prazos e situação de atividade.
5. Calcular e comparar fretes por preço e prazo.
6. Salvar e consultar o histórico com os valores originais de cada simulação.
7. Revisar validações e respostas de erro HTTP.
8. Analisar volume de cotações e preços médios com SQL.
9. Consumir a API com HTML, CSS e JavaScript após validar o back-end.
10. Testar as regras com xUnit e revisar os fluxos completos.
11. Documentar a execução, os endpoints, os exemplos e as limitações.
