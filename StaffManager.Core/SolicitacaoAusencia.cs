namespace StaffManager.Core.Models
{
    public class SolicitacaoAusencia
    {
        public int Id { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataFim { get; set; }
        public decimal DiasSolicitados { get; set; }
        public string? MotivoSolicitante { get; set; }
        public string? AnexoPath { get; set; }
        public string Status { get; set; } = "Pendente";
        public string? JustificativaGestor { get; set; }
        public DateTime DataSolicitacao { get; set; } = DateTime.UtcNow; // Define o valor padrão
        public DateTime? DataDecisao { get; set; }

        // Relacionamento com Funcionario (Quem solicitou)
        public int FuncionarioId { get; set; }
        public virtual Funcionario Funcionario { get; set; }

        // Relacionamento com TipoAusencia
        public int TipoAusenciaId { get; set; }
        public virtual TipoAusencia TipoAusencia { get; set; }

        // Relacionamento com Usuario (Quem aprovou/recusou)
        public int? GestorId { get; set; }
        public virtual Usuario? Gestor { get; set; }
    }
}