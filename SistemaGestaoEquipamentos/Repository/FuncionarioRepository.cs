using SistemaGestaoEquipamentos.Data;
using System.Threading.Tasks;
using SistemaGestaoEquipamentos.Models;
using Microsoft.AspNetCore.Mvc;


namespace SistemaGestaoEquipamentos.Repository
{

    public class FuncionarioRepository
    {

        private readonly AppDbContext _context;

        public FuncionarioRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task CadastrarFuncionario(Funcionario func)
        {
            await _context.Funcionario.AddAsync(func);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverFuncionario(int FuncionarioId)
        {
            var funcionario = await _context.Funcionario.FindAsync(FuncionarioId);
            if (funcionario == null)
                return;

             _context.Funcionario.Remove(funcionario);
            _context.SaveChanges();
        }

    }
}
