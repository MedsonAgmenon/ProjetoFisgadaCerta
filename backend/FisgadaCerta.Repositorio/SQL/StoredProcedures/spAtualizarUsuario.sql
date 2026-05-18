-- Atualiza os dados principais de um usuário
CREATE OR ALTER PROCEDURE spAtualizarUsuario
    @UsuarioId   INT,
    @Nome        NVARCHAR(150),
    @Email       NVARCHAR(200),
    @TipoUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET Nome        = @Nome,
        Email       = @Email,
        TipoUsuario = @TipoUsuario
    WHERE Id = @UsuarioId;
END;
