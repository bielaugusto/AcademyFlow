using AcademyFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace AcademyFlow.Infrastructure.Persistence
{
    public class AcademyFlowDbContext : DbContext
    {
        public AcademyFlowDbContext(DbContextOptions<AcademyFlowDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organizacao> Organizacoes { get; set; } = null!;
        public DbSet<Cargo> Cargos { get; set; } = null!;
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Curso> Cursos { get; set; } = null!;
        public DbSet<Modulo> Modulos { get; set; } = null!;
        public DbSet<Licao> Licoes { get; set; } = null!;
        public DbSet<Matricula> Matriculas { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ORGANIZACAO
            modelBuilder.Entity<Organizacao>(entity =>
            {
                entity.ToTable("Organizacoes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Plano)
                    .HasMaxLength(100);

                entity.Property(e => e.Status)
                    .IsRequired();

                entity.Property(e => e.DataCriacao)
                    .IsRequired();
            });

            // CARGO
            modelBuilder.Entity<Cargo>(entity =>
            {
                entity.ToTable("Cargos");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(e => e.Permissoes);

                entity.Property(e => e.Ativo)
                    .IsRequired();

                entity.Property(e => e.DataCriacao)
                    .IsRequired();

                entity.HasIndex(e => new { e.OrganizacaoId, e.Nome })
                    .IsUnique();
            });

            // USUARIO
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.SenhaHash)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.Ativo)
                    .IsRequired();

                entity.Property(e => e.DataCriacao)
                    .IsRequired();

                entity.HasIndex(e => new { e.OrganizacaoId, e.Email })
                    .IsUnique();

                entity.HasOne<Organizacao>()
                    .WithMany() // podemos criar coleções depois, se quiser
                    .HasForeignKey(e => e.OrganizacaoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Cargo>()
                    .WithMany()
                    .HasForeignKey(e => e.CargoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // CURSO
            modelBuilder.Entity<Curso>(entity =>
            {
                entity.ToTable("Cursos");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Descricao);

                entity.Property(e => e.Categoria)
                    .HasMaxLength(100);

                entity.Property(e => e.Status)
                    .IsRequired();

                entity.Property(e => e.DataCriacao)
                    .IsRequired();

                entity.HasIndex(e => new { e.OrganizacaoId, e.Nome })
                    .IsUnique();

                entity.HasOne<Organizacao>()
                    .WithMany()
                    .HasForeignKey(e => e.OrganizacaoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // MODULO
            modelBuilder.Entity<Modulo>(entity =>
            {
                entity.ToTable("Modulos");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Ordem)
                    .IsRequired();

                entity.HasIndex(e => new { e.CursoId, e.Ordem })
                    .IsUnique();

                entity.HasOne<Curso>()
                    .WithMany(c => c.Modulos)
                    .HasForeignKey(e => e.CursoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // LIcao
            modelBuilder.Entity<Licao>(entity =>
            {
                entity.ToTable("Aulas");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(e => e.Ordem)
                    .IsRequired();

                entity.Property(e => e.TipoConteudo)
                    .IsRequired();

                entity.Property(e => e.TextoConteudo);

                entity.Property(e => e.UrlConteudo)
                    .HasMaxLength(1000);

                entity.HasIndex(e => new { e.ModuloId, e.Ordem })
                    .IsUnique();

                entity.HasOne<Modulo>()
                    .WithMany(m => m.Licoes)
                    .HasForeignKey(e => e.ModuloId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // MATRICULA
            modelBuilder.Entity<Matricula>(entity =>
            {
                entity.ToTable("Matriculas");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.DataMatricula)
                    .IsRequired();

                entity.Property(e => e.Status)
                    .IsRequired();

                entity.HasOne<Organizacao>()
                    .WithMany()
                    .HasForeignKey(e => e.OrganizacaoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<Curso>()
                    .WithMany()
                    .HasForeignKey(e => e.CursoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.UsuarioId, e.CursoId, e.Status })
                    .HasDatabaseName("IX_Matriculas_Usuario_Curso_Status");
            });
        }
    }
}