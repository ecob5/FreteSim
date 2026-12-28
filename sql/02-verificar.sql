-- Execute após 01-modelo.sql em uma base de desenvolvimento.
-- O ROLLBACK desfaz os dados do teste. Os números IDENTITY podem avançar.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @EmpresaId int = (SELECT Id FROM dbo.Transportadoras WHERE Nome = N'Rota Serena');
IF @EmpresaId IS NULL OR (SELECT COUNT(*) FROM dbo.Transportadoras WHERE Ativa = 1) <> 4
    THROW 50001, 'Confira as quatro transportadoras iniciais.', 1;

INSERT INTO dbo.Cotacoes (CepOrigem, CepDestino, PesoKg, AlturaCm, LarguraCm, ComprimentoCm)
VALUES ('01001000', '20040002', 1.250, 10, 20, 30);
DECLARE @CotacaoId int = SCOPE_IDENTITY();

-- Valores de exemplo para testar o histórico. A fórmula será definida na etapa 5.
INSERT INTO dbo.ResultadosCotacoes (CotacaoId, TransportadoraId, NomeTransportadora, ValorFrete, PrazoDias)
SELECT @CotacaoId, Id, Nome, 19.90, 7
FROM dbo.Transportadoras WHERE Id = @EmpresaId;

UPDATE dbo.Transportadoras
SET Nome = N'Rota Nova', TarifaBase = 50, PrazoBaseDias = 10, Ativa = 0
WHERE Id = @EmpresaId;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.ResultadosCotacoes AS r
    JOIN dbo.Cotacoes AS c ON c.Id = r.CotacaoId
    JOIN dbo.Transportadoras AS t ON t.Id = r.TransportadoraId
    WHERE c.Id = @CotacaoId AND c.CepOrigem = '01001000'
      AND t.Nome = N'Rota Nova' AND t.Ativa = 0
      AND r.NomeTransportadora = N'Rota Serena' AND r.ValorFrete = 19.90 AND r.PrazoDias = 7
)
    THROW 50002, 'O historico da oferta mudou.', 1;

SELECT t.Nome AS NomeAtual, r.NomeTransportadora AS NomeOriginal, r.ValorFrete, r.PrazoDias
FROM dbo.ResultadosCotacoes AS r
JOIN dbo.Transportadoras AS t ON t.Id = r.TransportadoraId
WHERE r.CotacaoId = @CotacaoId;

ROLLBACK TRANSACTION;
