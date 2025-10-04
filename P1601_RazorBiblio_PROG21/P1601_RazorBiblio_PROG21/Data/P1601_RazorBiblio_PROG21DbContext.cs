// Adicionar porcausa da classe "DbContext"
using Microsoft.EntityFrameworkCore;
using P1601_RazorBiblio_PROG21;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace P1601_RazorP_Livros.Model
{
    public class P1601_RazorBiblio_PROG21DbContext : DbContext
    {
        // Construtor ("ctor")
        public P1601_RazorBiblio_PROG21DbContext(DbContextOptions<P1601_RazorBiblio_PROG21DbContext>
                           options) : base(options)
        // Passa as "options" ao construtor da classe-mãe.
        // "base()" - chamada ao construtor da classe-mãe
        //            ou classe de base.
        {

        } // Fim do construtor.


        // Adicionar a tabela à base de dados.
        // <Livro> -> Classe Livro
        // Declaração de um conjunto de 
        // elementos/registos da classe "Livro"
        // "DbSet" - Data Base Set
        public DbSet<Livro> Livros { get; set; }

        // Inserir aqui as instruções para cada tabela.

    } // Fim da classe.
} // Fim do "namespace".