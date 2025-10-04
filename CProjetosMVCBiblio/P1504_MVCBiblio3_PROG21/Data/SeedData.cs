using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Data
{
    public class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new P1504_MVCBiblio3_PROG21Context(
                serviceProvider
                .GetRequiredService<DbContextOptions<P1504_MVCBiblio3_PROG21Context>>());

            // Leitores (8 registos)
            if (!context.Leitores.Any())
            {
                context.Leitores.AddRange(
                 new Leitor { Nome = "Alice Silva", Tel = "912345678", Email = "alice@example.com" },
                 new Leitor { Nome = "Bruno Costa", Tel = "922345679", Email = "bruno@example.com" },
                 new Leitor { Nome = "Carla Martins", Tel = "932345680", Email = "carla@example.com" },
                 new Leitor { Nome = "Daniel Sousa", Tel = "942345681", Email = "daniel@example.com" },
                 new Leitor { Nome = "Eva Rocha", Tel = "952345682", Email = "eva@example.com" },
                 new Leitor { Nome = "Fábio Lopes", Tel = "962345683", Email = "fabio@example.com" },
                 new Leitor { Nome = "Graça Pires", Tel = "972345684", Email = "graca@example.com" },
                 new Leitor { Nome = "Henrique Dias", Tel = "982345685", Email = "henrique@example.com" }
                );
                context.SaveChanges();
            }

            // Livros (8 registos)
            if (!context.Livros.Any())
            {
                context.Livros.AddRange(
                 new Livro { Titulo = "C# in Depth", Autor = "Jon Skeet", Cota = "L001" },
                 new Livro { Titulo = "Effective EF Core", Autor = "Julie Lerman", Cota = "L002" },
                 new Livro { Titulo = "Clean Architecture", Autor = "Robert C. Martin", Cota = "L003" },
                 new Livro { Titulo = "Domain‑Driven Design", Autor = "Eric Evans", Cota = "L004" },
                 new Livro { Titulo = "Patterns of Enterprise", Autor = "Martin Fowler", Cota = "L005" },
                 new Livro { Titulo = "Refactoring", Autor = "Martin Fowler", Cota = "L006" },
                 new Livro { Titulo = "Pro ASP.NET Core", Autor = "Adam Freeman", Cota = "L007" },
                 new Livro { Titulo = "The Pragmatic Programmer", Autor = "Andrew Hunt", Cota = "L008" }
                );
                context.SaveChanges();
            }

            // Requisições (8 registos, com datas válidas e relacionamento)
            if (!context.Requisicoes.Any())
            {
                var today = DateTime.UtcNow.Date;
                context.Requisicoes.AddRange(
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(0).First().IDLeitor,
                        IDLivro = context.Livros.Skip(0).First().IDLivro,
                        DataLevantamento = today.AddDays(-8),
                        DataEntrega = today.AddDays(-6)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(1).First().IDLeitor,
                        IDLivro = context.Livros.Skip(1).First().IDLivro,
                        DataLevantamento = today.AddDays(-7),
                        DataEntrega = today.AddDays(-3)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(2).First().IDLeitor,
                        IDLivro = context.Livros.Skip(2).First().IDLivro,
                        DataLevantamento = today.AddDays(-6),
                        DataEntrega = today.AddDays(-1)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(3).First().IDLeitor,
                        IDLivro = context.Livros.Skip(3).First().IDLivro,
                        DataLevantamento = today.AddDays(-5),
                        DataEntrega = today.AddDays(-2)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(4).First().IDLeitor,
                        IDLivro = context.Livros.Skip(4).First().IDLivro,
                        DataLevantamento = today.AddDays(-4),
                        DataEntrega = today.AddDays(-4)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(5).First().IDLeitor,
                        IDLivro = context.Livros.Skip(5).First().IDLivro,
                        DataLevantamento = today.AddDays(-3),
                        DataEntrega = null
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(6).First().IDLeitor,
                        IDLivro = context.Livros.Skip(6).First().IDLivro,
                        DataLevantamento = today.AddDays(-2),
                        DataEntrega = today.AddDays(-1)
                    },
                    new Requisicao
                    {
                        IDLeitor = context.Leitores.Skip(7).First().IDLeitor,

                        IDLivro = context.Livros.Skip(7).First().IDLivro,
                        DataLevantamento = today.AddDays(-1),
                        DataEntrega = today
                    }
                );
                context.SaveChanges();
            }
        } // Fim da função "Initialize()".


    } // Fim da classe. 

} // Fim da classe "SeedData".
