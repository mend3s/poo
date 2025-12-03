namespace StaffManager.Core.Models
{
    public class TipoAusencia
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool DescontaSaldo { get; set; } // bool (true/false) substitui o 0/1
    }
}