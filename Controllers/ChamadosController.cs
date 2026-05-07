using Microsoft.AspNetCore.Mvc;
using HelpDeskMvc.Models;

namespace HelpDeskMvc.Controllers
{
    public class ChamadosController : Controller
    {
        // Lista em memória (simula o banco de dados)
        private static List<Chamado> chamados = new List<Chamado>
        {
            new Chamado
            {
                Id = 1,
                Titulo = "Sistema normal",
                Descricao = "o sistema apresenta o código de status 200.",
                StatusCode = 200,
                Status = "Aberto",
                DataAbertura = DateTime.Now,
                DataFechamento = null,
                Detalhes = ""
            },

            new Chamado
            {
                Id = 2,
                Titulo = "Sistema lento",
                Descricao = "o sistema apresenta o código de status 500.",
                StatusCode = 500,
                Status = "Aberto",
                DataAbertura = DateTime.Now,
                DataFechamento = null,
                Detalhes = ""
            },

            new Chamado
            {
                Id = 67,
                Titulo = "Guilherme Pereira Andraz",
                Descricao = "2ºDS.",
                StatusCode = 200,
                Status = "Aberto",
                DataAbertura = DateTime.Now,
                DataFechamento = null,
                Detalhes = ""
            }
        };
        public IActionResult Index()
        {
            return View(chamados);
        }

        public IActionResult Detalhes(int id)
        {
            var chamado = chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }
            return View(chamado);
        }

        // Controle do ID automático
        //private static int contadorId = 2;

        // listagem de chamados
    }
}