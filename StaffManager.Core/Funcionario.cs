namespace StaffManager.Core.Models
{
    public class Funcionario
    {
        public Funcionario()
        {
            // Inicializa as coleções para evitar erros de referência nula
            FuncionarioBeneficios = new HashSet<FuncionarioBeneficio>();
            SolicitacoesAusencia = new HashSet<SolicitacaoAusencia>();
        }

        public int Id { get; set; }
        public string Nome { get; set; }
        public string? Status { get; set; } = "Ativo";
        public DateTime? DataAdmissao { get; set; }
        public decimal? Salario { get; set; } // 'decimal' é o tipo correto para dinheiro
        public string? Email { get; set; }
        public string? Telefone { get; set; }
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }
        public string? Pais { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string? Genero { get; set; }
        public string? Nacionalidade { get; set; }
        public string? NumeroIdentificacao { get; set; }
        public string? Agencia { get; set; }
        public string? Conta { get; set; }
        public string? TipoContrato { get; set; }
        public string? JornadaTrabalho { get; set; }
        public decimal SaldoFerias { get; set; } = 30;
        public string? Observacoes { get; set; }

        // --- Relacionamentos (Chaves Estrangeiras) ---
        public int? DepartamentoId { get; set; }
        public virtual Departamento? Departamento { get; set; }

        public int? CargoId { get; set; }
        public virtual Cargo? Cargo { get; set; }

        public int? SenioridadeId { get; set; }
        public virtual Senioridade? Senioridade { get; set; }

        public int? BancoId { get; set; }
        public virtual Banco? Banco { get; set; }

        // --- Relacionamentos de Coleção ---

        // Relacionamento Muitos-para-Muitos com Beneficios
        public virtual ICollection<FuncionarioBeneficio> FuncionarioBeneficios { get; set; }

        // Relacionamento Um-para-Muitos com Ausencias
        public virtual ICollection<SolicitacaoAusencia> SolicitacoesAusencia { get; set; }
    }
}