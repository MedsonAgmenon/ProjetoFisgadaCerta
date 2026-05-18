-- Retorna uma dica pelo ID
CREATE OR ALTER PROCEDURE spObterDicaPorId
    @DicaId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
    FROM Dicas
    WHERE Id = @DicaId;
END;
