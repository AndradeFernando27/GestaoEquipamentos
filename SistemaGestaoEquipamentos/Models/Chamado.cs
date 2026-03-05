
namespace SistemaGestaoEquipamentos.Models
{
    public class Chamado
    {
        public int ChamadoId { get; set; }
        public int TecnicoId { get; set; }
        public string Descricao { get; set; }
        public bool StatusChamado { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public string Prioridade { get; set; }

    }
}
