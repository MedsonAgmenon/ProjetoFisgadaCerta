-- Realiza soft delete de uma dica (Ativo = 0)
CREATE OR ALTER PROCEDURE spDeletarDica
    @DicaId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Dicas
    SET Ativo = 0
    WHERE Id = @DicaId;
END;
