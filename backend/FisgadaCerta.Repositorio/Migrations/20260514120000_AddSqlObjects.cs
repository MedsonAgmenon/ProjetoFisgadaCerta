using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisgadaCerta.Repositorio.Migrations
{
    public partial class AddSqlObjects : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ===================== VIEWS =====================

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwUsuariosAtivos AS
                SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
                FROM Usuarios
                WHERE Ativo = 1;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwUsuariosInativos AS
                SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
                FROM Usuarios
                WHERE Ativo = 0;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwPeixesNativosAtivos AS
                SELECT Id, Nome, NomeCientifico, Descricao, HabitatDescricao, Isca,
                       MelhorHorario, MelhorEstacao, PesoMedioKg, ComprimentoMedioCm, Ativo
                FROM PeixesNativos
                WHERE Ativo = 1;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwDicasAtivas AS
                SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
                FROM Dicas
                WHERE Ativo = 1;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwPrevisaoSemana AS
                SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
                       VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
                FROM CondicoesClimaticas
                WHERE Data >= CAST(GETDATE() AS DATE)
                  AND Data <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE);");

            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW vwCondicaoHoje AS
                SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
                       VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
                FROM CondicoesClimaticas
                WHERE Data = CAST(GETDATE() AS DATE);");

            // ===================== FUNCTIONS =====================

            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.fnObterNomeUsuario (@UsuarioId INT)
                RETURNS NVARCHAR(150)
                AS
                BEGIN
                    DECLARE @Nome NVARCHAR(150);
                    SELECT @Nome = Nome FROM Usuarios WHERE Id = @UsuarioId;
                    RETURN @Nome;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.fnObterNomePeixe (@PeixeId INT)
                RETURNS NVARCHAR(150)
                AS
                BEGIN
                    DECLARE @Nome NVARCHAR(150);
                    SELECT @Nome = Nome FROM PeixesNativos WHERE Id = @PeixeId;
                    RETURN @Nome;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.fnObterDicasPorNivel (@Nivel INT)
                RETURNS TABLE
                AS
                RETURN
                (
                    SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
                    FROM Dicas
                    WHERE Ativo = 1 AND Nivel = @Nivel
                );");

            migrationBuilder.Sql(@"
                CREATE OR ALTER FUNCTION dbo.fnObterCondicoesPorData (@DataInicio DATE)
                RETURNS TABLE
                AS
                RETURN
                (
                    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
                           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
                    FROM CondicoesClimaticas
                    WHERE Data >= @DataInicio
                );");

            // ===================== STORED PROCEDURES =====================

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spCriarUsuario
                    @Nome NVARCHAR(150), @Email NVARCHAR(200),
                    @Senha NVARCHAR(300), @TipoUsuario INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    INSERT INTO Usuarios (Nome, Email, Senha, TipoUsuario)
                    OUTPUT INSERTED.Id
                    VALUES (@Nome, @Email, @Senha, @TipoUsuario);
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterUsuarioPorId @UsuarioId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
                    FROM Usuarios WHERE Id = @UsuarioId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterTodosUsuarios @Ativo BIT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Nome, Email, Senha, TipoUsuario, Ativo, DataCadastro
                    FROM Usuarios WHERE Ativo = @Ativo ORDER BY Nome;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spAtualizarUsuario
                    @UsuarioId INT, @Nome NVARCHAR(150),
                    @Email NVARCHAR(200), @TipoUsuario INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Usuarios
                    SET Nome = @Nome, Email = @Email, TipoUsuario = @TipoUsuario
                    WHERE Id = @UsuarioId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spAtualizarSenhaUsuario
                    @UsuarioId INT, @NovaSenha NVARCHAR(300)
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Usuarios SET Senha = @NovaSenha WHERE Id = @UsuarioId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spDesativarUsuario @UsuarioId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Usuarios SET Ativo = 0 WHERE Id = @UsuarioId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spRestaurarUsuario @UsuarioId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Usuarios SET Ativo = 1 WHERE Id = @UsuarioId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterPeixeNativoPorId @PeixeId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Nome, NomeCientifico, Descricao, HabitatDescricao, Isca,
                           MelhorHorario, MelhorEstacao, PesoMedioKg, ComprimentoMedioCm, Ativo
                    FROM PeixesNativos WHERE Id = @PeixeId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spAtualizarPeixeNativo
                    @PeixeId INT, @Nome NVARCHAR(150), @NomeCientifico NVARCHAR(200),
                    @Descricao NVARCHAR(1000), @HabitatDescricao NVARCHAR(500),
                    @Isca NVARCHAR(300), @MelhorHorario NVARCHAR(100),
                    @MelhorEstacao NVARCHAR(100), @PesoMedioKg FLOAT, @ComprimentoMedioCm FLOAT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE PeixesNativos
                    SET Nome = @Nome, NomeCientifico = @NomeCientifico, Descricao = @Descricao,
                        HabitatDescricao = @HabitatDescricao, Isca = @Isca,
                        MelhorHorario = @MelhorHorario, MelhorEstacao = @MelhorEstacao,
                        PesoMedioKg = @PesoMedioKg, ComprimentoMedioCm = @ComprimentoMedioCm
                    WHERE Id = @PeixeId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spDeletarPeixeNativo @PeixeId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE PeixesNativos SET Ativo = 0 WHERE Id = @PeixeId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterDicaPorId @DicaId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Titulo, Descricao, UrlVideo, Autor, Nivel, Ativo, DataPublicacao
                    FROM Dicas WHERE Id = @DicaId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spAtualizarDica
                    @DicaId INT, @Titulo NVARCHAR(200), @Descricao NVARCHAR(2000),
                    @UrlVideo NVARCHAR(500), @Autor NVARCHAR(150), @Nivel INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Dicas
                    SET Titulo = @Titulo, Descricao = @Descricao, UrlVideo = @UrlVideo,
                        Autor = @Autor, Nivel = @Nivel
                    WHERE Id = @DicaId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spDeletarDica @DicaId INT
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Dicas SET Ativo = 0 WHERE Id = @DicaId;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterPrevisaoSemana
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
                           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
                    FROM CondicoesClimaticas
                    WHERE Data >= CAST(GETDATE() AS DATE)
                      AND Data <= CAST(DATEADD(DAY, 7, GETDATE()) AS DATE)
                    ORDER BY Data;
                END;");

            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE spObterCondicaoHoje
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Data, TemperaturaMin, TemperaturaMax, Clima, UmidadePercent,
                           VelocidadeVentoKmh, FaseLua, MelhorHorarioPesca, OrientacaoPesca
                    FROM CondicoesClimaticas
                    WHERE Data = CAST(GETDATE() AS DATE);
                END;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Stored Procedures
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spCriarUsuario;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterUsuarioPorId;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterTodosUsuarios;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spAtualizarUsuario;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spAtualizarSenhaUsuario;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spDesativarUsuario;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spRestaurarUsuario;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterPeixeNativoPorId;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spAtualizarPeixeNativo;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spDeletarPeixeNativo;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterDicaPorId;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spAtualizarDica;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spDeletarDica;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterPrevisaoSemana;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS spObterCondicaoHoje;");

            // Functions
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fnObterNomeUsuario;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fnObterNomePeixe;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fnObterDicasPorNivel;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fnObterCondicoesPorData;");

            // Views
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwUsuariosAtivos;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwUsuariosInativos;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwPeixesNativosAtivos;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwDicasAtivas;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwPrevisaoSemana;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS vwCondicaoHoje;");
        }
    }
}
