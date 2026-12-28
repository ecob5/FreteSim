# FreteSim

Simulador de fretes para comparar preços e prazos de transportadoras fictícias. A proposta é informar os CEPs, o peso e as dimensões de uma encomenda, comparar opções e consultar o histórico das simulações.

**Em desenvolvimento · Etapa 1 de 11** — Configuração do ambiente. A solução ainda não contém uma API executável.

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
