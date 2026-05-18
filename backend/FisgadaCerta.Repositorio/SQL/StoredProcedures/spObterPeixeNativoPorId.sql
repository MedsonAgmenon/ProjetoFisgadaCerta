-- Retorna um peixe nativo pelo ID
CREATE OR ALTER PROCEDURE spObterPeixeNativoPorId
    @PeixeId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Nome, NomeCientifico, Descricao, HabitatDescricao, Isca,
           MelhorHorario, MelhorEstacao, PesoMedioKg, ComprimentoMedioCm, Ativo
    FROM PeixesNativos
    WHERE Id = @PeixeId;
END;
