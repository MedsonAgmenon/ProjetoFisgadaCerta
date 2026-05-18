-- Realiza soft delete de um usuário (Ativo = 0)
CREATE OR ALTER PROCEDURE spDesativarUsuario
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET Ativo = 0
    WHERE Id = @UsuarioId;
END;
