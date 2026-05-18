using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FisgadaCerta.Repositorio.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CondicoesClimaticas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TemperaturaMin = table.Column<double>(type: "float", nullable: false),
                    TemperaturaMax = table.Column<double>(type: "float", nullable: false),
                    Clima = table.Column<int>(type: "int", nullable: false),
                    UmidadePercent = table.Column<double>(type: "float", nullable: false),
                    VelocidadeVentoKmh = table.Column<double>(type: "float", nullable: false),
                    FaseLua = table.Column<int>(type: "int", nullable: false),
                    MelhorHorarioPesca = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    OrientacaoPesca = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CondicoesClimaticas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    UrlVideo = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Autor = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Nivel = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataPublicacao = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dicas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PeixesNativos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    NomeCientifico = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    HabitatDescricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Isca = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    MelhorHorario = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MelhorEstacao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PesoMedioKg = table.Column<double>(type: "float", nullable: false),
                    ComprimentoMedioCm = table.Column<double>(type: "float", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PeixesNativos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Senha = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TipoUsuario = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    DataCadastro = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Dicas",
                columns: new[] { "Id", "Ativo", "Autor", "DataPublicacao", "Descricao", "Nivel", "Titulo", "UrlVideo" },
                values: new object[,]
                {
                    { 1, true, "Mestre João da Pesca", new DateTime(2024, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Aprenda a diferença entre varas de spinning e casting e qual comprar para começar.", 1, "Como escolher a vara ideal para iniciantes", "https://www.youtube.com/watch?v=exemplo1" },
                    { 2, true, "Pedro Pescador Pro", new DateTime(2024, 2, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Domine o lançamento preciso para atingir os melhores pontos do lago.", 2, "Técnica de lançamento para pesca esportiva", "https://www.youtube.com/watch?v=exemplo2" },
                    { 3, true, "Carlos Expert Furnas", new DateTime(2024, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Técnicas avançadas de pesca esportiva para capturar tucunarés grandes.", 3, "Segredos do tucunaré no Lago de Furnas", "https://www.youtube.com/watch?v=exemplo3" }
                });

            migrationBuilder.InsertData(
                table: "PeixesNativos",
                columns: new[] { "Id", "Ativo", "ComprimentoMedioCm", "Descricao", "HabitatDescricao", "Isca", "MelhorEstacao", "MelhorHorario", "Nome", "NomeCientifico", "PesoMedioKg" },
                values: new object[,]
                {
                    { 1, true, 55.0, "Peixe carnívoro de grande porte, muito apreciado pelos pescadores esportivos.", "Prefere áreas com vegetação submersa e remansos do lago.", "Iscas artificiais, peixinhos vivos, jigs coloridos", "Verão e Primavera", "05h00 - 08h00 e 17h00 - 19h00", "Tucunaré", "Cichla ocellaris", 3.5 },
                    { 2, true, 45.0, "Peixe resistente e feroz, comum em todo o Lago de Furnas.", "Margem do lago, áreas rasas com vegetação.", "Minhoca, peixinhos, iscas de fundo", "Todas as estações", "06h00 - 09h00 e 16h00 - 18h00", "Traíra", "Hoplias malabaricus", 1.8 },
                    { 3, true, 70.0, "Conhecido como o rei dos rios, peixe migrador de alto valor esportivo.", "Corredeiras e áreas de fluxo do lago.", "Lambari vivo, isca artificial grande, cucharas", "Primavera e Verão", "05h30 - 08h00 e 17h00 - 19h30", "Dourado", "Salminus brasiliensis", 5.0 },
                    { 4, true, 35.0, "Peixe herbívoro muito abundante no Lago de Furnas.", "Fundos pedregosos e áreas com algas.", "Massa de milho, algas, frutas, minhoca", "Outono e Inverno", "06h00 - 10h00 e 15h00 - 18h00", "Piau", "Leporinus obtusidens", 1.2 },
                    { 5, true, 40.0, "Peixe detritívoro, muito comum e popular entre pescadores artesanais.", "Fundo lamacento, áreas tranquilas do lago.", "Massa de fubá, minhoca, bolonas", "Todas as estações", "06h00 - 09h00 e 16h00 - 18h30", "Curimba", "Prochilodus lineatus", 1.5 },
                    { 6, true, 45.0, "Peixe carnívoro muito apreciado pela carne saborosa.", "Áreas profundas e meia água do lago.", "Lambari, camarão, iscas artificiais", "Outono e Inverno", "04h00 - 07h00 e 18h00 - 21h00", "Corvina", "Plagioscion squamosissimus", 2.0 },
                    { 7, true, 90.0, "Grande bagre malhado, um dos maiores peixes do lago.", "Fundos profundos e canais do lago.", "Peixe vivo, lambari, iscas de fundo grandes", "Verão", "20h00 - 23h00 e 04h00 - 07h00", "Pintado (Surubim)", "Pseudoplatystoma corruscans", 8.0 },
                    { 8, true, 10.0, "Pequeno peixe abundantíssimo, essencial como isca viva.", "Margem do lago, águas rasas.", "Miolo de pão, macarrão, milho", "Todas as estações", "Qualquer horário", "Lambari", "Astyanax lacustris", 0.10000000000000001 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CondicoesClimaticas");

            migrationBuilder.DropTable(
                name: "Dicas");

            migrationBuilder.DropTable(
                name: "PeixesNativos");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
