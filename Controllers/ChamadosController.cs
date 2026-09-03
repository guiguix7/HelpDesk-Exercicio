using HelpDeskMvc.Data;
using HelpDeskMvc.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelpDeskMvc.Controllers
{
    public class ChamadosController : Controller
    {
        private readonly AppDbContext _context;

        public ChamadosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var chamados = _context.Chamados
                .OrderByDescending(c => c.DataAbertura)
                .ToList();

            return View(chamados);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Chamado chamado)
        {
            if (!ModelState.IsValid)
            {
                return View(chamado);
            }

            chamado.DataAbertura = DateTime.Now;
            _context.Chamados.Add(chamado);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Detalhes(int id)
        {
            var chamado = _context.Chamados.FirstOrDefault(c => c.Id == id);
            if (chamado == null)
            {
                return NotFound();
            }

            return View(chamado);
        }
    }
}