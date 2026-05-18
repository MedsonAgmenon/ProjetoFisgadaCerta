-- Retorna a condição climática do dia atual
CREATE OR ALTER VIEW vwCondicaoHoje
AS
SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
       VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
FROM CondicoesClimaticas
WHERE Data = CAST(GETDATE() AS DATE);
