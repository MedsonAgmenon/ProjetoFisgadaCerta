-- Retorna a previsão climática dos próximos 7 dias
CREATE OR ALTER VIEW vwPrevisaoSemana
AS
SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
       VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
FROM CondicoesClimaticas
WHERE Data >= CAST(GETDATE() AS DATE)
  AND Data <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE);
