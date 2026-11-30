
using Microsoft.AspNetCore.Mvc;
using Projeto_do_semestre.Dao;
using Projeto_do_semestre.Models;

namespace Projeto_do_semestre.Controllers
{
    public class AreaCozinhaController : Controller
    {
        private readonly PedidoDao pedidoDao;
        private readonly UsuarioDao usuarioDao;
        private readonly InsumoDao insumoDao;

        public AreaCozinhaController(
            PedidoDao pedidoDao,
            UsuarioDao usuarioDao,
            InsumoDao insumoDao)
        {
            this.pedidoDao = pedidoDao;
            this.usuarioDao = usuarioDao;
            this.insumoDao = insumoDao;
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

        // Exibe os insumos cadastrados no banco
        public IActionResult CozInsumos()
        {
            var insumos = insumoDao.ListarTodos();

            return View(insumos);
        }

        public IActionResult CozFuncionarios()
        {
            var funcionarios = usuarioDao.ListarFuncionarios();

            return View(funcionarios);
        }

        // GET: Abrir formulário de novo funcionário
        [HttpGet]
        public IActionResult NovoFuncionario()
        {
            return View("CadFuncionario", new Usuario());
        }

        // POST: Cadastrar funcionário
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult NovoFuncionario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nome) ||
                string.IsNullOrWhiteSpace(usuario.Email) ||
                string.IsNullOrWhiteSpace(usuario.Cargo) ||
                string.IsNullOrWhiteSpace(usuario.Senha))
            {
                ViewBag.Erro = "Preencha todos os campos obrigatórios.";

                return View("CadFuncionario", usuario);
            }

            usuarioDao.CadastrarFuncionario(usuario);

            return RedirectToAction("CozFuncionarios");
        }

        // GET: Abrir formulário de edição
        [HttpGet]
        public IActionResult EditarFuncionario(int id)
        {
            var funcionario = usuarioDao.BuscarPorId(id);

            if (funcionario == null)
                return NotFound();

            return View("CadFuncionario", funcionario);
        }

        // POST: Salvar alterações
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarFuncionario(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nome) ||
                string.IsNullOrWhiteSpace(usuario.Email) ||
                string.IsNullOrWhiteSpace(usuario.Cargo))
            {
                ViewBag.Erro = "Preencha os campos obrigatórios.";

                return View("CadFuncionario", usuario);
            }

            usuarioDao.AtualizarFuncionario(usuario);

            return RedirectToAction("CozFuncionarios");
        }

        // POST: Desativar funcionário
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExcluirFuncionario(int id)
        {
            usuarioDao.DesativarFuncionario(id);

            return RedirectToAction("CozFuncionarios");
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
