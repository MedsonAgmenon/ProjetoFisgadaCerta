-- Restaura um usuário desativado (Ativo = 1)
CREATE OR ALTER PROCEDURE spRestaurarUsuario
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET Ativo = 1
    WHERE Id = @UsuarioId;
END;
