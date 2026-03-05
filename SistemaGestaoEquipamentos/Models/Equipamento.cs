namespace SistemaGestaoEquipamentos.Models
{
    public class Equipamento
    {   

        public int EquipamentoId { get; set; }
        public string NumeroSerie { get; set; }
        public string NomeEquipamento { get; set; }
        public DateTime DataCadastro { get; set; }
        public bool Status { get; set; }
    }
}
