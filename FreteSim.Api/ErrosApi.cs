using System.Text.Json;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace FreteSim.Api;

public static class ErrosApi
{
    public static void Personalizar(ProblemDetailsContext contexto)
    {
        var problema = contexto.ProblemDetails;
        if (problema is ValidationProblemDetails validacao)
        {
            problema.Title = "Confira os dados informados.";
            validacao.Errors = TraduzirCampos(validacao.Errors);
            return;
        }

        problema.Title = problema.Status switch
        {
            404 when problema.Title is null or "Not Found" => "Rota não encontrada.",
            405 => "Método HTTP não permitido para esta rota.",
            415 => "Envie o corpo da requisição como application/json.",
            _ => problema.Title
        };
    }

    private static Dictionary<string, string[]> TraduzirCampos(IDictionary<string, string[]> erros)
    {
        var campos = new Dictionary<string, string[]>();
        foreach (var (chave, mensagens) in erros)
        {
            // O desserializador pode incluir nomes internos e trechos do JSON inválido.
            if (chave is "" or "$" or "dados")
            {
                if (chave != "dados" || erros.Count == 1)
                    campos["corpo"] = ["Envie um objeto JSON válido com os campos obrigatórios."];
                continue;
            }

            var campo = JsonNamingPolicy.CamelCase.ConvertName(chave.Replace("$.", ""));
            campos[campo] = chave.StartsWith('$') ? ["Tipo ou formato inválido para este campo."] : campo switch
            {
                "pagina" => ["A página deve ser um inteiro de 1 a 1000000."],
                "tamanho" => ["O tamanho da página deve ser um inteiro de 1 a 100."],
                "ativa" => ["Informe true ou false para a situação da transportadora."],
                "ordenarPor" => ["Use preco ou prazo."],
                _ => mensagens
            };
        }
        return campos;
    }

    public static async Task TratarExcecao(HttpContext contexto)
    {
        var erro = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;
        // O EF Core pode encapsular a falha do provedor em outra exceção.
        while (erro is not null && erro is not SqlException)
            erro = erro.InnerException;

        var indisponivel = erro is SqlException sql && (sql.IsTransient ||
            sql.Number is -2 or -1 or 2 or 53 or 258 or 4060 or 10061 or 18456);

        var resposta = indisponivel
            ? Results.Problem(statusCode: 503, title: "Banco de dados indisponível.")
            : Results.Problem(statusCode: 500, title: "Erro interno ao processar a solicitação.");

        await resposta.ExecuteAsync(contexto);
    }
}
