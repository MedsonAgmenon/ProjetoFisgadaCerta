-- Atualiza a senha de um usuário
CREATE OR ALTER PROCEDURE spAtualizarSenhaUsuario
    @UsuarioId INT,
    @NovaSenha NVARCHAR(300)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET Senha = @NovaSenha
    WHERE Id = @UsuarioId;
END;
