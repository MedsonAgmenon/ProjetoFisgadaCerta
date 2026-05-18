-- Realiza soft delete de um peixe nativo (Ativo = 0)
CREATE OR ALTER PROCEDURE spDeletarPeixeNativo
    @PeixeId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE PeixesNativos
    SET Ativo = 0
    WHERE Id = @PeixeId;
END;
