using Microsoft.EntityFrameworkCore;
using PROG21_C_.Models;

namespace PROG21_C_.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context =
                new PROG21_C_Context(
                serviceProvider.GetRequiredService<
                    DbContextOptions<PROG21_C_Context>>()))
            {
                // Se já existirem livros
                // não insere nenhum livro à priori.
                if (context.Livro.Any())
                {
                    return;
                }
                context.Livro.AddRange(
                    new Livro { Titulo = "Tiny C# Projects", Cota = "AXD 2029" },
                    new Livro { Titulo = "Tiny Android Projects", Cota = "AKQ 2229" }
                    );
                context.SaveChanges();
            }

        } // Fim da função.
    }
}// Fim da classe.
