namespace SistemaGestaoEquipamentos.Models
{
    public class Funcionario
    {
        public int FuncionarioId { get; set; }
        public string NomeFuncionario { get; set; }
        public string Especialidade { get; set; }

        public string StatusFuncionario { get; set; } //Ocupado, livre ou etc

    }
}
