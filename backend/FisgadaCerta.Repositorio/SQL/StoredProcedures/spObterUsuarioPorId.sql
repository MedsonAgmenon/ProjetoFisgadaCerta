-- Retorna um usuário pelo ID
CREATE OR ALTER PROCEDURE spObterUsuarioPorId
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
    FROM Usuarios
    WHERE Id = @UsuarioId;
END;
