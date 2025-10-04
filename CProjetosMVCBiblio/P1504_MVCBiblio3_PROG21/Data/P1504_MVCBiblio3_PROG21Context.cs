using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Data
{
    public class P1504_MVCBiblio3_PROG21Context : DbContext
    {
        public P1504_MVCBiblio3_PROG21Context(DbContextOptions<P1504_MVCBiblio3_PROG21Context> options)
            : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Leitor> Leitores { get; set; }
        public DbSet<Requisicao> Requisicoes { get; set; }
    }
}
