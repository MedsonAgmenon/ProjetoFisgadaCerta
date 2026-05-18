using System;
using FisgadaCerta.Dominio.Entidade;
using Microsoft.EntityFrameworkCore;

namespace FisgadaCerta.Repositorio.Contexto
{
    public class FisgadaCertaContexto : DbContext
    {
        public FisgadaCertaContexto(DbContextOptions<FisgadaCertaContexto> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<PeixeNativo> PeixesNativos { get; set; } = null!;
        public DbSet<Dica> Dicas { get; set; } = null!;
        public DbSet<CondicaoClimatica> CondicoesClimaticas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");
                e.HasKey(u => u.Id);
                e.Property(u => u.Nome).IsRequired().HasMaxLength(150);
                e.Property(u => u.Email).IsRequired().HasMaxLength(200);
                e.Property(u => u.Senha).IsRequired().HasMaxLength(300);
                e.Property(u => u.TipoUsuario).IsRequired();
                e.Property(u => u.NivelPescador).IsRequired().HasDefaultValue(FisgadaCerta.Dominio.Enumeradores.NivelPescador.Iniciante);
                e.Property(u => u.Ativo).HasDefaultValue(true);
                e.Property(u => u.DataCadastro).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<PeixeNativo>(e =>
            {
                e.ToTable("PeixesNativos");
                e.HasKey(p => p.Id);
                e.Property(p => p.Nome).IsRequired().HasMaxLength(150);
                e.Property(p => p.NomeCientifico).HasMaxLength(200);
                e.Property(p => p.Descricao).HasMaxLength(1000);
                e.Property(p => p.HabitatDescricao).HasMaxLength(500);
                e.Property(p => p.Isca).HasMaxLength(300);
                e.Property(p => p.MelhorHorario).HasMaxLength(100);
                e.Property(p => p.MelhorEstacao).HasMaxLength(100);
                e.Property(p => p.Ativo).HasDefaultValue(true);
            });

            modelBuilder.Entity<Dica>(e =>
            {
                e.ToTable("Dicas");
                e.HasKey(d => d.Id);
                e.Property(d => d.Titulo).IsRequired().HasMaxLength(200);
                e.Property(d => d.Descricao).HasMaxLength(2000);
                e.Property(d => d.UrlVideo).HasMaxLength(500);
                e.Property(d => d.Autor).HasMaxLength(150);
                e.Property(d => d.Nivel).IsRequired();
                e.Property(d => d.Ativo).HasDefaultValue(true);
                e.Property(d => d.DataPublicacao).HasDefaultValueSql("GETDATE()");
            });

            modelBuilder.Entity<CondicaoClimatica>(e =>
            {
                e.ToTable("CondicoesClimaticas");
                e.HasKey(c => c.Id);
                e.Property(c => c.Data).IsRequired();
                e.Property(c => c.MelhorHorarioPesca).HasMaxLength(100);
                e.Property(c => c.OrientacaoPesca).HasMaxLength(500);
            });

            modelBuilder.Entity<PeixeNativo>().HasData(
                new PeixeNativo { Id = 1, Nome = "Tucunaré", NomeCientifico = "Cichla ocellaris", Isca = "Iscas artificiais, peixinhos vivos", MelhorHorario = "05h - 08h e 17h - 19h", MelhorEstacao = "Verão", PesoMedioKg = 3.5, ComprimentoMedioCm = 55 },
                new PeixeNativo { Id = 2, Nome = "Traíra", NomeCientifico = "Hoplias malabaricus", Isca = "Minhoca, peixinhos", MelhorHorario = "06h - 09h e 16h - 18h", MelhorEstacao = "Todas", PesoMedioKg = 1.8, ComprimentoMedioCm = 45 },
                new PeixeNativo { Id = 3, Nome = "Dourado", NomeCientifico = "Salminus brasiliensis", Isca = "Lambari vivo, artificial grande", MelhorHorario = "05h30 - 08h e 17h - 19h30", MelhorEstacao = "Primavera", PesoMedioKg = 5.0, ComprimentoMedioCm = 70 },
                new PeixeNativo { Id = 4, Nome = "Piau", NomeCientifico = "Leporinus obtusidens", Isca = "Massa de milho, minhoca", MelhorHorario = "06h - 10h e 15h - 18h", MelhorEstacao = "Inverno", PesoMedioKg = 1.2, ComprimentoMedioCm = 35 },
                new PeixeNativo { Id = 5, Nome = "Curimba", NomeCientifico = "Prochilodus lineatus", Isca = "Massa de fubá, minhoca", MelhorHorario = "06h - 09h", MelhorEstacao = "Todas", PesoMedioKg = 1.5, ComprimentoMedioCm = 40 },
                new PeixeNativo { Id = 6, Nome = "Corvina", NomeCientifico = "Plagioscion squamosissimus", Isca = "Lambari, camarão", MelhorHorario = "04h - 07h e 18h - 21h", MelhorEstacao = "Inverno", PesoMedioKg = 2.0, ComprimentoMedioCm = 45 },
                new PeixeNativo { Id = 7, Nome = "Pintado", NomeCientifico = "Pseudoplatystoma corruscans", Isca = "Peixe vivo, lambari", MelhorHorario = "20h - 23h e 04h - 07h", MelhorEstacao = "Verão", PesoMedioKg = 8.0, ComprimentoMedioCm = 90 },
                new PeixeNativo { Id = 8, Nome = "Lambari", NomeCientifico = "Astyanax lacustris", Isca = "Miolo de pão, milho", MelhorHorario = "Qualquer", MelhorEstacao = "Todas", PesoMedioKg = 0.1, ComprimentoMedioCm = 10 }
            );

            modelBuilder.Entity<Dica>().HasData(
                new Dica { Id = 1, Titulo = "Como escolher a vara ideal", Descricao = "Diferença entre spinning e casting para quem está começando.", Nivel = Dominio.Enumeradores.NivelDica.Iniciante, Ativo = true, DataPublicacao = new DateTime(2024, 1, 10) },
                new Dica { Id = 2, Titulo = "Lançamento para pesca esportiva", Descricao = "Como acertar o lançamento nos melhores pontos do lago.", Nivel = Dominio.Enumeradores.NivelDica.Intermediario, Ativo = true, DataPublicacao = new DateTime(2024, 2, 5) },
                new Dica { Id = 3, Titulo = "Tucunaré no Lago de Furnas", Descricao = "Técnicas para capturar tucunarés maiores.", Nivel = Dominio.Enumeradores.NivelDica.Avancado, Ativo = true, DataPublicacao = new DateTime(2024, 3, 1) }
            );

            base.OnModelCreating(modelBuilder);
        }
    }
}
