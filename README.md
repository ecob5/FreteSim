# FreteSim

Simulador de fretes para comparar preços e prazos de transportadoras fictícias. A proposta é informar os CEPs, o peso e as dimensões de uma encomenda, comparar opções e consultar o histórico das simulações.

**Em desenvolvimento · Etapa 4 de 11** — API ASP.NET Core com gerenciamento de transportadoras via Entity Framework Core e SQL Server. O cálculo de frete será implementado na etapa 5.

## Ambiente local

- [SDK do .NET 10](https://dotnet.microsoft.com/pt-br/download/dotnet/10.0) e Git.
- Docker com suporte a contêineres Linux para o SQL Server 2022 Developer.
- Editor de preferência, como VS Code com C# Dev Kit.

### Primeira execução no PowerShell

Na raiz do repositório, com o Docker em execução e o SDK 10 no PATH, confirme a versão e restaure as dependências.

```sh
dotnet --version
dotnet restore
```

Leia os [termos do SQL Server Developer](https://aka.ms/useterms). Se concordar, crie o arquivo local de configuração e prepare uma instância nova.

```powershell
if (!(Test-Path .env)) {
    "ACCEPT_EULA=Y`nMSSQL_SA_PASSWORD=Aa9!$([guid]::NewGuid().ToString('N'))" | Set-Content .env -Encoding ascii
}
docker compose up -d --wait
./preparar-banco.ps1
dotnet run --project FreteSim.Api
```

Execute o script de preparação **uma única vez** em uma instância nova. Ele cria o banco, roda os dois scripts SQL, cria o login de leitura e escrita da API e grava a conexão em User Secrets. As senhas ficam fora do Git. Guarde o arquivo `.env` enquanto usar o volume do banco. A conexão usa certificado local com `TrustServerCertificate=True` apenas para desenvolvimento.

### Próximas execuções

```powershell
docker compose up -d --wait
dotnet run --project FreteSim.Api
```

Abra o [Swagger](http://127.0.0.1:5080/swagger/index.html) em Development ou consulte [GET /api/status](http://127.0.0.1:5080/api/status). A API conta os registros em Transportadoras. Com os dados iniciais, a resposta é HTTP 200.

```json
{"banco":"conectado","transportadoras":4}
```

Se a consulta ao SQL Server falhar, a API retorna HTTP 503. Verifique `docker compose ps` e os logs da API. Para encerrar, pressione Ctrl+C no terminal da API e rode `docker compose stop`. Os dados permanecem no volume.

## Transportadoras

| Método | Rota | Resultado |
| --- | --- | --- |
| GET | `/api/transportadoras` | Lista por nome. Use `?ativa=true` ou `?ativa=false` para filtrar. |
| GET | `/api/transportadoras/{id}` | Consulta uma empresa, inclusive inativa. |
| POST | `/api/transportadoras` | Cria uma empresa ativa e retorna 201 com o endereço no cabeçalho Location. |
| PUT | `/api/transportadoras/{id}` | Substitui os quatro campos de cadastro e preserva a situação atual. |
| PATCH | `/api/transportadoras/{id}/situacao` | Recebe `{"ativa":false}` para desativar ou `{"ativa":true}` para reativar. |

Exemplo para POST e PUT no [Swagger](http://127.0.0.1:5080/swagger/index.html)

```json
{
  "nome": "Serra Express",
  "tarifaBase": 12.50,
  "valorPorKg": 2.30,
  "prazoBaseDias": 4
}
```

Use o ID retornado pelo POST nas próximas chamadas. O nome é obrigatório, único e limitado a 100 caracteres. Cada tarifa aceita de R$ 0 a R$ 99.999.999,99 com até duas casas decimais. Pelo menos uma deve ser positiva. O prazo é um número inteiro de dias a partir de 1.

O servidor responde com 400 para dados inválidos, 404 para um ID inexistente e 409 para nome duplicado. O cadastro permanece disponível para consulta após a desativação.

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

### Verificação manual em outra base vazia

O script de preparação já executa estes passos no Docker. O esquema é mantido em SQL e mapeado pelo EF Core.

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
