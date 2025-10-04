using Microsoft.EntityFrameworkCore;
using P1601_RazorP_Livros.Model;

namespace P1601_RazorBiblio_PROG21.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context =
                new P1601_RazorBiblio_PROG21DbContext(
                serviceProvider.GetRequiredService<
                    DbContextOptions<P1601_RazorBiblio_PROG21DbContext>>()))
            {
                // Se já existirem livros
                // não insere nenhum livro à priori.
                if (context.Livros.Any())
                {
                    return;
                }
                context.Livros.AddRange(
                    new Livro { Titulo = "Tiny C# Projects", Autor = "John RedCliff", ISBN = "AXD 2029" },
                    new Livro { Titulo = "Tiny AndroIDLivro Projects", Autor = "Jaqueline VanDike", ISBN = "AKQ 2229" }
                    );
                context.SaveChanges();
            }

        } // Fim da função.
    } // Fim da classe.
}