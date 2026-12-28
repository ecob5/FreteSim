-- Execute no banco FreteSim. As consultas usam apenas os dados já salvos.
SET NOCOUNT ON;

-- 1. Quantas simulações foram feitas? Cada linha é uma solicitação.
SELECT COUNT(*) AS TotalCotacoes
FROM dbo.Cotacoes;

-- 2. Quanto custam as ofertas? Cada opção tem o mesmo peso na média.
SELECT COUNT(*) AS TotalOfertas,
       CAST(AVG(ValorFrete) AS decimal(18, 2)) AS ValorMedio,
       MIN(ValorFrete) AS MenorValor,
       MAX(ValorFrete) AS MaiorValor
FROM dbo.ResultadosCotacoes;

-- 3. Quais empresas têm os menores preços médios e quantas vezes participaram?
-- O ID agrupa a mesma empresa mesmo após uma troca de nome.
-- Uma empresa sem ofertas aparece com contagem zero e médias nulas.
SELECT t.Id, t.Nome AS NomeAtual,
       COUNT(r.Id) AS QuantidadeCotacoes,
       CAST(AVG(r.ValorFrete) AS decimal(18, 2)) AS ValorMedio,
       CAST(AVG(CAST(r.PrazoDias AS decimal(12, 2))) AS decimal(12, 2)) AS PrazoMedioDias
FROM dbo.Transportadoras AS t
LEFT JOIN dbo.ResultadosCotacoes AS r ON r.TransportadoraId = t.Id
GROUP BY t.Id, t.Nome
ORDER BY CASE WHEN COUNT(r.Id) = 0 THEN 1 ELSE 0 END,
         AVG(r.ValorFrete), t.Id;

-- 4. Qual é a média dos menores preços, escolhendo uma oferta por cotação?
-- O agrupamento interno dá o mesmo peso a cada simulação com ofertas.
SELECT CAST(AVG(m.MenorPreco) AS decimal(18, 2)) AS MediaMenoresPrecos
FROM (
    SELECT CotacaoId, MIN(ValorFrete) AS MenorPreco
    FROM dbo.ResultadosCotacoes
    GROUP BY CotacaoId
) AS m;

-- 5. Quem ofereceu o menor preço em cada cotação? Mantenha todos os empates.
-- Aqui interessa o nome registrado na época da oferta.
SELECT c.Id AS CotacaoId, c.PesoKg, r.NomeTransportadora, r.ValorFrete, r.PrazoDias
FROM dbo.Cotacoes AS c
JOIN dbo.ResultadosCotacoes AS r ON r.CotacaoId = c.Id
WHERE r.ValorFrete = (
    SELECT MIN(o.ValorFrete)
    FROM dbo.ResultadosCotacoes AS o
    WHERE o.CotacaoId = c.Id
)
ORDER BY c.Id DESC, r.PrazoDias, r.TransportadoraId;
