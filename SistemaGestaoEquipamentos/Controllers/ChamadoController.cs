using Microsoft.AspNetCore.Mvc;

namespace SistemaGestaoEquipamentos.Controllers
{
    public class ChamadoController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
