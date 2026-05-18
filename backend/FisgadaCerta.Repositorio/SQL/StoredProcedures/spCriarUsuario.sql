-- Cria um novo usuário e retorna o ID gerado
CREATE OR ALTER PROCEDURE spCriarUsuario
    @Nome        NVARCHAR(150),
    @Email       NVARCHAR(200),
    @Senha       NVARCHAR(300),
    @TipoUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Usuarios (Nome, Email, Senha, TipoUsuario)
    OUTPUT INSERTED.Id
    VALUES (@Nome, @Email, @Senha, @TipoUsuario);
END;
