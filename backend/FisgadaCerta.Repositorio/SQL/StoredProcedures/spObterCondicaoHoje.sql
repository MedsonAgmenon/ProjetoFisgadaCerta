-- Retorna a condição climática do dia atual
CREATE OR ALTER PROCEDURE spObterCondicaoHoje
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
    FROM CondicoesClimaticas
    WHERE Data = CAST(GETDATE() AS DATE);
END;
