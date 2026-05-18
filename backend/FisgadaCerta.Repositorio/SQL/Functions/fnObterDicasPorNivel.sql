-- Função de tabela: retorna dicas ativas filtradas por nível
-- Níveis: 1 = Iniciante, 2 = Amador, 3 = Profissional
CREATE OR ALTER FUNCTION dbo.fnObterDicasPorNivel (@Nivel INT)
RETURNS TABLE
AS
RETURN
(
    SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
    FROM Dicas
    WHERE Ativo = 1
      AND Nivel = @Nivel
);
