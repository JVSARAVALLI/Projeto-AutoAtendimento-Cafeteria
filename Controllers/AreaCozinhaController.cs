
using Microsoft.AspNetCore.Mvc;
using Projeto_do_semestre.Dao;

namespace Projeto_do_semestre.Controllers
{
    public class AreaCozinhaController : Controller
    {
        private readonly PedidoDao pedidoDao;

        public AreaCozinhaController(PedidoDao pedidoDao)
        {
            this.pedidoDao = pedidoDao;
        }

        // GET: /AreaCozinha/CozIndex
        [HttpGet]
        public IActionResult CozIndex()
        {
            var pedidos = pedidoDao.ListarPedidosCozinha();

            return View(pedidos);
        }

        public IActionResult CozCatalogo()
        {
            return View();
        }

        public IActionResult CozInsumos()
        {
            return View();
        }

        public IActionResult CozFuncionarios()
        {
            return View();
        }

        public IActionResult CozCompras()
        {
            return View();
        }

        public IActionResult CozDashboard()
        {
            return View();
        }
    }
}
