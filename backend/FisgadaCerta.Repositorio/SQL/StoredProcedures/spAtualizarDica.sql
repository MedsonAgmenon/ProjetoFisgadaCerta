-- Atualiza os dados de uma dica
CREATE OR ALTER PROCEDURE spAtualizarDica
    @DicaId    INT,
    @Titulo    NVARCHAR(200),
    @Descricao NVARCHAR(2000),
    @UrlVideo  NVARCHAR(500),
    @Autor     NVARCHAR(150),
    @Nivel     INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Dicas
    SET Titulo    = @Titulo,
        Descricao = @Descricao,
        UrlVideo  = @UrlVideo,
        Autor     = @Autor,
        Nivel     = @Nivel
    WHERE Id = @DicaId;
END;
