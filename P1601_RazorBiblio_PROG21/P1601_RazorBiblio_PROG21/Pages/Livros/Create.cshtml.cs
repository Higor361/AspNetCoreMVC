using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using P1601_RazorP_Livros.Model;

namespace P1601_RazorBiblio_PROG21.Pages.Livros
{
    public class CreatModel : PageModel
    {
        // 1. Dados
        // 1.1 Acesso à ligação à base de dados
        //     Ligação à tabela dinâmica - DbSet
        private readonly P1601_RazorBiblio_PROG21DbContext _db;

        // 1.2 Livro 
        // Elemento a inserir
        [BindProperty]
        public Livro livro { get; set; }
        // Livro -> Classe do Modelo


        // 2. Funções 
        // 2.1 Construtor c/ Dependency Injection
        // 2.2 "OnGet()" - Carregamento da View
        // 2.3 "OnPost()" - Processamento do Dados
        //                  na "View".


        // 2.1 Função Construtora
        //     Com o argumento - Dependency Injection
#pragma warning disable CS8618 // Non-nullable field must contain 
        // a non-null value when exiting
        // constructor. Consider adding the
        // 'required' modifier or declaring
        // as nullable.
#pragma warning disable IDE0290 // Use primary constructor
        public CreatModel(P1601_RazorBiblio_PROG21DbContext db)
#pragma warning restore IDE0290 // Use primary constructor
#pragma warning restore CS8618  // Non-nullable field must 
        // contain a non-null value when
        // exiting constructor.
        // Consider adding the 'required'
        // modifier or declaring as
        // nullable.
        {
            _db = db;
        }  // Fim da função.


        // 2.2 Função "OnGet()"
        // Form Handler 
        // O que é preciso fazer quando a página é carregada?
        public void OnGet()
        {

        }  // Fim da função.


        // 2.3 Função "OnPost()"
        // Form  Handler
        // Validação de Dados
        // Função executada quando o formulário é submetido.
        public async Task<IActionResult> OnPost()
        {
            if (ModelState.IsValid)  // Válido se está de acordo
            {                        // com a tabela.
                                     // Cria o registo com os dados recebidos.
                                     // Na tabela "Livro" insere o objeto "livro"
                                     // Adiciona o registo à Base de Dados
                await _db.Livros.AddAsync(livro);
                // _db.Livro -> DbSet Livro -> 
                // Guardar as alterações na tabela
                // Deve ser sempre feito com o CREATE e o UPDATE e o DELETE
                await _db.SaveChangesAsync();
                // DbSet Livro -> Tabela Livro
                // Redireciona para a página "Index".
                return RedirectToPage("Index");
            }
            else
            {
                // Se o modelo não é Valido, 
                // mantém-se na própria página.
                return Page();
            }
        } // Fim da função.
    } // Fim da classe.
} // Fim do "namespace".

