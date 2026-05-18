-- Retorna todas as dicas ativas
CREATE OR ALTER VIEW vwDicasAtivas
AS
SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
FROM Dicas
WHERE Ativo = 1;
