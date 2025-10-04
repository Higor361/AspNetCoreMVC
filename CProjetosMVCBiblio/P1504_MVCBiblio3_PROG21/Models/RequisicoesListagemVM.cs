using System;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.ViewModels
{
    public class RequisicaoListagemVM
    {
        public int IDRequisicao { get; set; }
        public DateTime DataLevantamento { get; set; }
        public DateTime? DataEntrega { get; set; }

        public LivroListagemVM Livro { get; set; }
        public LeitorListagemVM Leitor { get; set; }
    }
}

