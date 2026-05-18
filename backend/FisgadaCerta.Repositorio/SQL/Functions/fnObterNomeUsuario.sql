-- Função escalar: retorna o nome de um usuário pelo ID
CREATE OR ALTER FUNCTION dbo.fnObterNomeUsuario (@UsuarioId INT)
RETURNS NVARCHAR(150)
AS
BEGIN
    DECLARE @Nome NVARCHAR(150);

    SELECT @Nome = Nome
    FROM Usuarios
    WHERE Id = @UsuarioId;

    RETURN @Nome;
END;
