using SistemaGestaoEquipamentos.Models;
using SistemaGestaoEquipamentos.Data;
namespace SistemaGestaoEquipamentos.Repository
{
    public class EquipamentoRepository
    {
        private readonly AppDbContext _context;

        public EquipamentoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CadastrarEquipamento(Equipamento equipamento)
        {
            await _context.Equipamento.AddAsync(equipamento);
            await _context.SaveChangesAsync();
        }

        public async Task<string> RemoverEquipamento(int equipamentoId)
        {
            var equipamento = await _context.Equipamento.FindAsync(equipamentoId);
            if (equipamento == null)
                return "erro ao remover equipamento";

            _context.Equipamento.Remove(equipamento);
            _context.SaveChanges();

            return "equipamento removido";
        }
    }
}
