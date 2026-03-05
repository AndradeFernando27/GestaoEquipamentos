using Microsoft.AspNetCore.Mvc;
using SistemaGestaoEquipamentos.Data;
using SistemaGestaoEquipamentos.Models;
using SistemaGestaoEquipamentos.Repository;

namespace SistemaGestaoEquipamentos.Controllers
{
    [ApiController]
    [Route("api/equipamento")]
    public class EquipamentoController : Controller
    {
        private readonly EquipamentoRepository _equipamentoRepository;

        public EquipamentoController(EquipamentoRepository equipamentoRepository)
        {
            _equipamentoRepository = equipamentoRepository;
        }

        [HttpPost("CadastrarEquipamento")]
        public async Task<IActionResult> CadastrarEquipamento(Equipamento equipamento)
        {
            await _equipamentoRepository.CadastrarEquipamento(equipamento);
            return Ok("Cadastro ok");
        }

        [HttpDelete("{equipamentoId}")]
        public async Task<IActionResult>RemoverEquipamento(int equipamentoId)
        {
            await _equipamentoRepository.RemoverEquipamento(equipamentoId);
            return Ok("Removido o equipamento");
        }
    }
}
