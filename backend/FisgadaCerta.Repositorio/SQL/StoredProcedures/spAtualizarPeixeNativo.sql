-- Atualiza os dados de um peixe nativo
CREATE OR ALTER PROCEDURE spAtualizarPeixeNativo
    @PeixeId          INT,
    @Nome             NVARCHAR(150),
    @NomeCientifico   NVARCHAR(200),
    @Descricao        NVARCHAR(1000),
    @HabitatDescricao NVARCHAR(500),
    @Isca             NVARCHAR(300),
    @MelhorHorario    NVARCHAR(100),
    @MelhorEstacao    NVARCHAR(100),
    @PesoMedioKg      FLOAT,
    @ComprimentoMedioCm FLOAT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE PeixesNativos
    SET Nome              = @Nome,
        NomeCientifico    = @NomeCientifico,
        Descricao         = @Descricao,
        HabitatDescricao  = @HabitatDescricao,
        Isca              = @Isca,
        MelhorHorario     = @MelhorHorario,
        MelhorEstacao     = @MelhorEstacao,
        PesoMedioKg       = @PesoMedioKg,
        ComprimentoMedioCm = @ComprimentoMedioCm
    WHERE Id = @PeixeId;
END;
