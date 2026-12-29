# FreteSim

Simulador de fretes para comparar preços e prazos de transportadoras fictícias. A proposta é informar os CEPs, o peso e as dimensões de uma encomenda, comparar opções e consultar o histórico das simulações.

**Em desenvolvimento · Etapa 10 de 11** — A interface responsiva consome a API em C# para comparar ofertas e consultar o histórico salvo no SQL Server. A suíte xUnit verifica o cálculo e as validações.

![Simulador FreteSim com empate no menor preço e destaque para a entrega mais rápida](docs/simulador.png)

[Visualizar a versão para celular](docs/celular.png)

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

## Testes automatizados

Na raiz do projeto, com o SDK do .NET 10, execute os testes em memória. A primeira execução restaura os pacotes NuGet. A suíte dispensa Docker, SQL Server, credenciais e servidor HTTP.

```sh
dotnet test -c Release
```

Os 30 casos estão organizados em três arquivos.

| Arquivo | Casos | Regras verificadas |
| --- | ---: | --- |
| [CalculadoraFreteTests.cs](FreteSim.Tests/CalculadoraFreteTests.cs) | 8 | Peso real e cubado, zonas, tarifas, arredondamento, valor mínimo e limite de prazo |
| [ComparacaoTests.cs](FreteSim.Tests/ComparacaoTests.cs) | 6 | Menor preço e prazo, ordenação, empates e lista vazia |
| [ValidacaoTests.cs](FreteSim.Tests/ValidacaoTests.cs) | 16 | Peso, dimensões, CEPs, tarifas e situação da transportadora |

Para executar somente os cenários que verificam como o peso altera a oferta mais barata, use `dotnet test -c Release --filter "FullyQualifiedName~PesoDefineMenorPreco"`. Para gerar o relatório de cobertura em `FreteSim.Tests/TestResults`, use `dotnet test -c Release --collect:"XPlat Code Coverage"`.

A suíte testa o serviço de cálculo e as validações dos DTOs. As verificações de HTTP, persistência e navegador são separadas. Se o Windows indicar que o executável está em uso, encerre a instância da API com Ctrl+C antes de recompilar na mesma configuração.

## Interface web

Depois de iniciar a aplicação, abra o [simulador](http://127.0.0.1:5080/) ou o [histórico](http://127.0.0.1:5080/#historico). O ASP.NET Core serve os arquivos de `FreteSim.Api/wwwroot` junto com a API. A interface usa HTML, CSS e JavaScript puro e dispensa instalação de pacotes no front-end.

1. A tela inicial abre a última cotação salva. Em uma base vazia, escolha **Preencher exemplo** para experimentar.
2. Edite os CEPs, peso e dimensões. O botão entre os CEPs inverte a rota. Aceitam-se vírgula e ponto como separador decimal, sem separador de milhares.
3. Selecione **Calcular frete** para gravar uma nova cotação. O servidor identifica as ofertas mais baratas e rápidas, inclusive empates.
4. Alterne entre **Menor preço** e **Menor prazo** para ordenar as ofertas já recebidas. Abra **Histórico** para consultar uma cotação anterior sem criar uma nova.

Os dados locais são compartilhados entre quem usa essa instância. Use dados fictícios para demonstração. A fonte [Manrope](FreteSim.Api/wwwroot/fonts/OFL.txt) está incluída sob a SIL Open Font License 1.1.

## Simular um frete

No [Swagger](http://127.0.0.1:5080/swagger/index.html), abra `POST /api/cotacoes`, selecione **Try it out** e envie o corpo abaixo. Use `?ordenarPor=preco` (padrão) ou `?ordenarPor=prazo`.

```json
{
  "cepOrigem": "01001-000",
  "cepDestino": "20040002",
  "pesoKg": 1.25,
  "alturaCm": 20,
  "larguraCm": 20,
  "comprimentoCm": 30
}
```

### Regras fictícias

1. Divida o volume em cm³ por 6.000 para obter o peso cubado em kg. Arredonde para cima ao grama inteiro. Use o maior entre esse peso e o peso real.
2. Calcule `tarifa base + peso considerado × valor por kg`.
3. O primeiro dígito de cada CEP define uma zona simulada. Se os dígitos diferirem, multiplique o subtotal por 1,20 e acrescente dois dias ao prazo base. Caso contrário, mantenha o subtotal e o prazo.
4. Arredonde o valor final ao centavo mais próximo, com meio centavo para cima e mínimo de R$ 0,01.

No exemplo, 12.000 cm³ correspondem a 2 kg. A Rota Serena cobra (8,50 + 2 × 2,10) × 1,20 = R$ 15,24, com prazo de 7 + 2 = 9 dias.

| Oferta inicial | Frete | Prazo |
| --- | ---: | ---: |
| Rota Serena | R$ 15,24 | 9 dias |
| Via Cedro | R$ 18,24 | 7 dias |
| Ponte Azul | R$ 24,72 | 5 dias |
| Vento Sul | R$ 34,08 | 4 dias |

A resposta HTTP 201 inclui `id`, `criadaEmUtc`, os pesos, os acréscimos e a lista `opcoes`. O cabeçalho `Location` aponta para a cotação salva. Os campos `maisBarata` e `maisRapida` indicam todas as vencedoras, inclusive em empates. A ordenação é crescente. O segundo critério desempata o primeiro e o ID desempata opções iguais.

Os CEPs aceitam oito dígitos com hífen opcional após o quinto. O simulador verifica apenas o formato. Informe peso entre 0,001 e 999999,999 kg (até três casas decimais) e cada dimensão entre 0,01 e 300 cm (até duas casas). Dados ou ordenação inválidos retornam 400. Sem empresas ativas ou com prazo final acima do limite de um inteiro, a API retorna 409.

## Histórico de cotações

Cada POST válido cria uma nova cotação. O EF Core salva os dados da encomenda e suas ofertas em uma única transação. Os CEPs ficam sem hífen e as datas usam UTC.

| Consulta | Resultado |
| --- | --- |
| `GET /api/cotacoes` | Lista as últimas 20 cotações, da mais recente para a mais antiga. |
| `GET /api/cotacoes?pagina=2&tamanho=10` | Consulta a segunda página de dez registros. A página começa em 1 e o tamanho varia de 1 a 100. |
| `GET /api/cotacoes/{id}` | Retorna os dados da encomenda e as ofertas originais, por preço. Aceita `?ordenarPor=prazo`. |

Use o ID devolvido pelo POST. Uma página vazia retorna `[]`, um ID inexistente retorna 404 e parâmetros inválidos retornam 400. Para comparar novamente as mesmas ofertas, consulte o detalhe por GET. Repetir o POST simula outra entrega com as tarifas atuais.

O resumo inclui a quantidade de ofertas, o menor preço e o menor prazo. Esses dois mínimos podem pertencer a empresas diferentes. O detalhe compara os preços e prazos gravados, mesmo que a transportadora tenha sido renomeada ou desativada. O histórico preserva a oferta final e as medidas originais. Os parâmetros intermediários do cálculo não são versionados.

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

## Validação e respostas de erro

A API usa `application/problem+json`. Leia `title` para obter a mensagem em português e `errors` para associar as correções aos campos. O identificador `traceId` distingue a requisição. Em particular, o conflito de nome duplicado agora usa `title` em vez de `mensagem`.

Para reproduzir no Swagger, envie o exemplo de cotação com `pesoKg` igual a zero. Abaixo estão os principais campos da resposta HTTP 400.

```json
{
  "title": "Confira os dados informados.",
  "status": 400,
  "errors": {
    "pesoKg": ["Informe de 0,001 a 999999,999 kg, com até três casas decimais."]
  }
}
```

| HTTP | Quando ocorre | Como investigar |
| --- | --- | --- |
| 400 | Dados ou parâmetros inválidos | Confira `errors`. A chave `corpo` indica problema com o JSON enviado. |
| 404 | Rota ou registro inexistente | Confira o endereço e o ID na listagem. |
| 405 | Método incompatível com a rota | Confira o verbo HTTP no Swagger. |
| 409 | Conflito com os dados atuais | Confira o nome da empresa, a disponibilidade e os prazos conforme a mensagem. |
| 415 | Formato de corpo incompatível | Envie JSON com `Content-Type: application/json`. |
| 500 | Falha interna inesperada | Consulte os logs locais da API. |
| 503 | Falha de acesso ao SQL Server | Confira `docker compose ps`, a configuração de conexão e `GET /api/status`. |

## Análise de fretes com SQL

O arquivo [03-analise.sql](sql/03-analise.sql) consulta o histórico sem alterar os registros. Com o banco local em execução, rode na raiz do projeto pelo PowerShell.

```powershell
docker compose exec -T banco sh -c 'export SQLCMDPASSWORD=$MSSQL_SA_PASSWORD; /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -C -b -d FreteSim -W -i /scripts/03-analise.sql'
```

Também é possível abrir o arquivo em um cliente SQL conectado ao banco `FreteSim`. Para obter uma amostra em uma instalação nova, faça duas simulações pelo Swagger. Use o exemplo de cotação acima e depois repita com peso de 7 kg e destino `01002000`.

| Consulta | O que observar |
| --- | --- |
| 1. Volume de cotações | Cada solicitação conta uma vez, independentemente do número de ofertas. |
| 2. Preços das ofertas | Total de opções, média, mínimo e máximo em reais. |
| 3. Comparação por empresa | Quantidade de cotações com participação, preço médio e prazo médio, em ordem crescente de preço médio. |
| 4. Média dos menores preços | Usa um único valor por cotação com ofertas, mesmo em caso de empate. |
| 5. Ofertas mais baratas | Exibe todas as empresas empatadas pelo menor preço em cada simulação, com o nome e o prazo da época. |

Com apenas as duas simulações sugeridas e as quatro transportadoras iniciais, a média das oito ofertas é R$ 27,21. Escolhendo o menor preço de cada cotação, a média é R$ 19,22. São valores simulados. O sistema não registra contratação ou pagamento. Compare as médias das empresas levando em conta o número e o perfil das encomendas atendidas.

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
