-- Retorna todos os usuários ativos
CREATE OR ALTER VIEW vwUsuariosAtivos
AS
SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
FROM Usuarios
WHERE Ativo = 1;
