using Microsoft.AspNetCore.Mvc;
using SistemaGestaoEquipamentos.Repository;
using SistemaGestaoEquipamentos.Services;
using SistemaGestaoEquipamentos.Models;

namespace SistemaGestaoEquipamentos.Controllers
{
    [ApiController]
    [Route("api/funcionario")]
    public class FuncionarioController : Controller
    {
        private readonly FuncionarioRepository _funcionarioRepository;

        public FuncionarioController(FuncionarioRepository funcionarioRepository)
        {
            _funcionarioRepository = funcionarioRepository;
        }

        [HttpPost("CadastrarFuncionario")]
        public async Task<IActionResult> CadastrarFuncionario(Funcionario func)
        {
            await _funcionarioRepository.CadastrarFuncionario(func);
            return Ok("Cadastro feito.");
        }

        [HttpDelete("{funcionarioId}")]
        public async Task<IActionResult> RemoverFuncionario(int FuncionarioId)
        {
            await _funcionarioRepository.RemoverFuncionario(FuncionarioId);
            return Ok("Funcionario removido com sucesso");
        }
    
}
}
