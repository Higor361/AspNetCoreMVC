using Microsoft.AspNetCore.Mvc;
using P01_PROG21_MVC.Models;

namespace P01_PROG21_MVC.Controllers
{
    public class OlaMundoController : Controller
    {

        // 1. Dados
        // 1. Dados
        // 1.1 Declaração de objeto de "caes" da classe ClasseCao
        private static List<ClasseCao> caes = new List<ClasseCao>();


        // 2. Funções

        ////////////////////////
        // ALTERAR
        ////////////////////////
        // 2.1 Função predefinida: "Action" Index
        // Vai chamar a VIEW com o mesmo nome
        public IActionResult Index()
        {
            // ALTERAR
            return View(caes);
        } // Fim da função.



        // 2.2 Função "Action" Ola
        // Vai chamar a VIEW com o mesmo nome
        public IActionResult Ola()
        {
            return View();
            // return View("Ola.cshtml"); -> para chamar uma View especifica
        } // Fim da função.


        // 2.3 Função "Action" Create
        // Vai chamar a VIEW com o mesmo nome
        public IActionResult Creat()
        {
            // Declaração de um objeto
            var dogVm = new ClasseCao();
            // Envia o objeto à View
            return View(dogVm);  // Data binding
        } // Fim da função.


        // 2.4 Função de Processamento dos 
        //     dados do formulário
        public IActionResult CriarCao(ClasseCao cao)
        {
            // Acrescenta o objeto ao vetor
            caes.Add(cao);
            // Chama a função "Index()" que redirecciona para a View.
            return RedirectToAction(nameof(Index));
        } // Fim da função.



    }
}

