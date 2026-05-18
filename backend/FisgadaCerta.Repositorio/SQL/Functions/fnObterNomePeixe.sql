-- Função escalar: retorna o nome de um peixe nativo pelo ID
CREATE OR ALTER FUNCTION dbo.fnObterNomePeixe (@PeixeId INT)
RETURNS NVARCHAR(150)
AS
BEGIN
    DECLARE @Nome NVARCHAR(150);

    SELECT @Nome = Nome
    FROM PeixesNativos
    WHERE Id = @PeixeId;

    RETURN @Nome;
END;
