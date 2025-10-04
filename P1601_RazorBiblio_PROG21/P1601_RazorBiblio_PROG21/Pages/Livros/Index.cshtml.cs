using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using P1601_RazorP_Livros.Model;

namespace P1601_RazorBiblio_PROG21.Pages.Livros
{
    public class IndexModel : PageModel
    {
        // 1. Dados
        // 1.1 Acesso à ligação da base de dados
        //     Conector à base de dados.
        private readonly P1601_RazorBiblio_PROG21DbContext _db;

        // 1.2 Dado
        // Para obter a lista de livros 
        // <Livro> - Classe do Modelo
        public IEnumerable<Livro>? Books { get; set; }


        // 2. Funções
        // 2.1 Construtor c/ Dependency Injection
        // 2.2 "OnGet()" - Carregamento da View
        // 2.3 "OnPost()" - Processamento do Dados
        //                  na "View".




        // 2.1 Função Construtora
        //     Com o argumento - Dependency Injection
        public IndexModel(P1601_RazorBiblio_PROG21DbContext db)
        {
            _db = db;   // Dependency Injection
        }  // Fim da função.


        // 2.2 "OnGet()"
        // É EXECUTADO QUANDO A PÀGINA É CARREGADA
        // "async Task await" - Permitir a criação de
        // uma tarefa assincrona que vai executar o códiga
        // da função, sem interromper a sequência do programa.
        // Equivalente ao "Threading" do java
        public async Task OnGet()
        {
            Books = await _db.Livros.ToListAsync();
            // "Livro" -> Dbset -> Tabela.
            // Carrega os registos da tabela para o vetor "Books".
            // "await" - Permite a execução de outras ativIDLivroades
            // enquanto espera.
            // Não é preciso enviar a lista "Books" para a VIEW.
            // Está é automaticamente atualizada ("data binding").
        } // Fim da função.


        // Capitulo 07 -
        // Função que processa a operação de DELETE
        // 
        public async Task<IActionResult> OnPostDelete(int id)
        {

            // 1. Obter o livro a apagar através do seu "IDLivro"
            var book = await _db.Livros.FindAsync(id);

            // 2. Se não existir
            if (book == null)
            {
                return NotFound();
            }
            // 3. Se exitir: apaga e guarda alterações
            _db.Livros.Remove(book);
            await _db.SaveChangesAsync();
            // DbSet Livro -> Tabela Livro da Base de Dados

            // 4. Recarrgar a página "Index".
            return RedirectToPage("Index");

        } // Fim da função.
    } // Fim da classe.
} // Fim do namespace.

