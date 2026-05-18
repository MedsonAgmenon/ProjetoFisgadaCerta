-- Retorna todos os peixes nativos ativos ordenados por nome
CREATE OR ALTER VIEW vwPeixesNativosAtivos
AS
SELECT Id, Nome, NomeCientifico, Descricao, HabitatDescricao, Isca,
       MelhorHorario, MelhorEstacao, PesoMedioKg, ComprimentoMedioCm, Ativo
FROM PeixesNativos
WHERE Ativo = 1;
