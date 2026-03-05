using Microsoft.EntityFrameworkCore;
using SistemaGestaoEquipamentos.Models;


namespace SistemaGestaoEquipamentos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        //map das tabelas

        public DbSet<Equipamento> Equipamento { get; set; }
        public DbSet<Funcionario> Funcionario { get; set; }
        public DbSet<Chamado> Chamado { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // =========================
            // FUNCIONARIO
            // =========================
            modelBuilder.Entity<Funcionario>(entity =>
            {
                entity.ToTable("Funcionario");

                entity.HasKey(f => f.FuncionarioId);

                entity.Property(f => f.FuncionarioId)
                      .HasColumnName("IdFuncionario");

                entity.Property(f => f.NomeFuncionario)
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(f => f.Especialidade)
                      .HasMaxLength(100);

                entity.Property(f => f.StatusFuncionario)
                      .HasMaxLength(50);
            });

            // =========================
            // EQUIPAMENTO
            // =========================
            modelBuilder.Entity<Equipamento>(entity =>
            {
                entity.ToTable("Equipamentos");

                entity.HasKey(e => e.EquipamentoId);

                entity.Property(e => e.EquipamentoId)
                      .HasColumnName("IdEquipamento");

                entity.Property(e => e.NumeroSerie)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.NomeEquipamento)
                      .HasMaxLength(150)
                      .IsRequired();

                entity.Property(e => e.DataCadastro)
                      .HasColumnType("datetime2");

                entity.Property(e => e.Status)
                      .HasDefaultValue(true);
            });

            // =========================
            // CHAMADO
            // =========================
            modelBuilder.Entity<Chamado>(entity =>
            {
                entity.ToTable("Chamado");

                entity.HasKey(c => c.ChamadoId);

                entity.Property(c => c.ChamadoId)
                      .HasColumnName("IdChamado");

                entity.Property(c => c.TecnicoId)
                      .HasColumnName("TecnicoId")
                      .IsRequired();

                entity.Property(c => c.Descricao)
                      .HasMaxLength(500);

                entity.Property(c => c.StatusChamado)
                      .HasDefaultValue(true);

                entity.Property(c => c.DataAbertura)
                      .HasColumnType("datetime2");

                entity.Property(c => c.DataFechamento)
                      .HasColumnType("datetime2");

                entity.Property(c => c.Prioridade)
                      .HasMaxLength(50)
                      .IsRequired();

                // RELACIONAMENTO COM FUNCIONARIO
                entity.HasOne<Funcionario>()
                      .WithMany()
                      .HasForeignKey(c => c.TecnicoId)
                      .HasPrincipalKey(f => f.FuncionarioId);
            });
        }
    }



}
