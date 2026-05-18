-- Retorna todos os usuários inativos (soft-deleted)
CREATE OR ALTER VIEW vwUsuariosInativos
AS
SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
FROM Usuarios
WHERE Ativo = 0;
