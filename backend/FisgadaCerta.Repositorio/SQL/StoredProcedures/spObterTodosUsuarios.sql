-- Lista usuários filtrando por status ativo/inativo
CREATE OR ALTER PROCEDURE spObterTodosUsuarios
    @Ativo BIT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
    FROM Usuarios
    WHERE Ativo = @Ativo
    ORDER BY Nome;
END;
