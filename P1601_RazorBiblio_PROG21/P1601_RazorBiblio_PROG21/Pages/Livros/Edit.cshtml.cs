using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using P1601_RazorP_Livros.Model;

namespace P1601_RazorBiblio_PROG21.Pages.Livros
{
    public class EditModel : PageModel
    {
        // 1. Dados
        // 1.1 Acesso à ligação à base de dados
        //     Conector à Base de Dados
        private P1601_RazorBiblio_PROG21DbContext _db;

        // 1.2 Livro 
        // Elemento a atualizar
        [BindProperty]
        public Livro Book { get; set; }
        // Livro -> Classe do Modelo


        // 2. Funções
        // 2.1 Construtor c/ Dependency Injection
        // 2.2 "OnGet()" - Carregamento da View
        // 2.3 "OnPost()" - Processamento do Dados
        //                  na "View".


        // 2.1 Função Construtora "ctor" - para rapIDLivroez
        //     Com o argumento - Dependency Injection
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
#pragma warning disable IDE0290 // Use primary constructor
        public EditModel(P1601_RazorBiblio_PROG21DbContext db)
#pragma warning restore IDE0290 // Use primary constructor
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
        {
            _db = db;
        } // Fim da função.


        // 2.2 Função "OnGet()"
        // Apresentação do formulário com os dados do livro a atualizar.
        // Form Handler 
        // O que fazer quando a página é carregada?
        public async Task OnGet(int id)
        {
            // Obtém os dados do livro 
            // de acordo com o seu IDLivro
#pragma warning disable CS8601 // Possible null reference assignment.
            Book = await _db.Livros.FindAsync(id);
#pragma warning restore CS8601 // Possible null reference assignment.
        } // Fim da função.


        // 2.3 Função "OnPost()"
        //     Atualização do livro na base de dados.
        // Form  Handler
        // Saída: vai ser redirecionado para uma página
        //        -> Task<IActionResult>
        public async Task<IActionResult> OnPost()
        {
            // Se o modelo está
            // Valido ou seja, se está de acordo com a tabela.
            if (ModelState.IsValid)
            {
                // Localiza o objeto com o "IDLivro"
                // passado com o evento do clique no botão
                // da base de dados
                var BookFromDb = await _db.Livros.FindAsync(
                    Book.IDLivro);
                // _db.Livro -> DBSet -> Tabela Livro 
                // Obtém os dados dos controlos
                // para a o objeto da base de dados
                BookFromDb.Titulo = Book.Titulo;
                BookFromDb.ISBN = Book.ISBN;
                BookFromDb.Autor = Book.Autor;
                BookFromDb.Cota = Book.Cota;

                // Grava o objeto na base de dados.
                // Atualização do livro na base de dados
                await _db.SaveChangesAsync();

                // Redireciona para a página "Index"
                return RedirectToPage("Index");
            }

            // Se não for Valido, mantém-se na página atual.
            return RedirectToPage();


        } // Fim da função

    } // Fim da classe
} // Fim do namespace
