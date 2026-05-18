-- Retorna as condições climáticas dos próximos 7 dias
CREATE OR ALTER PROCEDURE spObterPrevisaoSemana
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
    FROM CondicoesClimaticas
    WHERE Data >= CAST(GETDATE() AS DATE)
      AND Data <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE)
    ORDER BY Data;
END;
