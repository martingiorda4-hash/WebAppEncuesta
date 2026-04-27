using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppEncuesta.Data;
using WebAppEncuesta.Models;

namespace WebAppEncuesta.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Opciones = _context.opciones.ToList();
            return View(_context.votos.Include(v => v.Opcion).ToList());
        }
        public IActionResult Voto()
        {
            ViewBag.Opciones = _context.opciones.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Voto(Voto voto)
        {
            var yaVoto = _context.votos.Any(v => v.Legajo == voto.Legajo);
            if(yaVoto)
            {
                ViewBag.Error = "Ya has votado con ese legajo.";
                ViewBag.Opciones = _context.opciones.ToList();
                return View(voto);
            }
            _context.votos.Add(voto);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Detalles()
        {
            var votos = _context.votos.Include(v => v.Opcion).ToList();
            ViewBag.Opciones = _context.opciones.ToList();  
            return View(votos);
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
