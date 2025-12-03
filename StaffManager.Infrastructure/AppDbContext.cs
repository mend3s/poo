using Microsoft.EntityFrameworkCore;
using StaffManager.Core.Models; // Importa todos os seus modelos do Core

namespace StaffManager.Infrastructure.Data
{
    /// <summary>
    /// Gerencia a conexão e o mapeamento entre os modelos C# (Core)
    /// e as tabelas do banco de dados.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Mapeia cada modelo para sua respectiva tabela no banco de dados.
        // O Entity Framework (com o NamingConvention) irá traduzir:
        // DbSet<Usuario> -> tabela 'usuarios'
        // DbSet<TipoAusencia> -> tabela 'tipos_ausencia'
        // ... e assim por diante.
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Funcionario> Funcionarios { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }
        public DbSet<Cargo> Cargos { get; set; }
        public DbSet<Banco> Bancos { get; set; }
        public DbSet<Senioridade> Senioridades { get; set; }
        public DbSet<Beneficio> Beneficios { get; set; }
        public DbSet<TipoAusencia> TiposAusencia { get; set; }
        public DbSet<SolicitacaoAusencia> SolicitacoesAusencia { get; set; }
        public DbSet<FuncionarioBeneficio> FuncionarioBeneficios { get; set; }

        /// <summary>
        /// Configura os relacionamentos complexos que o EF não
        /// consegue adivinhar sozinho.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- Configuração da Chave Primária Composta ---
            // Diz ao EF que a tabela 'funcionario_beneficios' tem uma chave
            // composta por (funcionario_id, beneficio_id)
            modelBuilder.Entity<FuncionarioBeneficio>()
                .HasKey(fb => new { fb.FuncionarioId, fb.BeneficioId });

            // --- Configuração dos Relacionamentos Muitos-para-Muitos ---
            // (Funcionario <-> FuncionarioBeneficio <-> Beneficio)
            modelBuilder.Entity<FuncionarioBeneficio>()
                .HasOne(fb => fb.Funcionario)
                .WithMany(f => f.FuncionarioBeneficios) // A coleção em Funcionario.cs
                .HasForeignKey(fb => fb.FuncionarioId);

            modelBuilder.Entity<FuncionarioBeneficio>()
                .HasOne(fb => fb.Beneficio)
                .WithMany(b => b.FuncionarioBeneficios) // A coleção em Beneficio.cs
                .HasForeignKey(fb => fb.BeneficioId);

            // --- Configuração do Relacionamento do Gestor ---
            // Configura o relacionamento 'GestorId' em SolicitacaoAusencia
            modelBuilder.Entity<SolicitacaoAusencia>()
                .HasOne(s => s.Gestor) // A propriedade 'Gestor'
                .WithMany() // Um Usuário (Gestor) pode aprovar muitas
                .HasForeignKey(s => s.GestorId) // A chave estrangeira
                .OnDelete(DeleteBehavior.SetNull); // Se o usuário gestor for deletado, não apague a solicitação, apenas deixe o GestorId nulo.

            // Não usamos mais o .HasData() aqui, pois seu banco de dados
            // 'staff.db' já contém os dados das Roles.
        }
    }
}