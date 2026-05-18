-- Função de tabela: retorna condições climáticas a partir de uma data
CREATE OR ALTER FUNCTION dbo.fnObterCondicoesPorData (@DataInicio DATE)
RETURNS TABLE
AS
RETURN
(
    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
    FROM CondicoesClimaticas
    WHERE Data >= @DataInicio
);
