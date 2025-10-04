using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using P01_PROG21_MVC.Models;

namespace P01_PROG21_MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public IActionResult PROG21()
        {
            // Chamada à "View" "Views/Home/NST_PROG21.cshtml".
            return View("NSTPROG21");
            // Entre aspas - Nome da View
        } // Fim da função.
          // 2.4 Função "OlaMundo"
          //     Vai ser executada quando se tenta aceder ao link "Ola".
        public string OlaMundo()
        {
            return "Viva a turma NST_PROG21!";
        } // Fim da função.

        public IActionResult Index()
        {
            return View();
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
    } //FIM DA CLASSE 
}// FIM NAME SPACE 
