using System.Collections.Generic;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.ViewModels
{
    public class RequisicoesPorDataViewModel
    {
        public RequisicaoFiltroViewModel Filtro { get; set; } = new();
        public List<LivroListagemVM> LivrosL { get; set; } = new();
        public List<LeitorListagemVM> LeitoresL { get; set; } = new();
        public List<RequisicaoListagemVM> RequisicoesL { get; set; } = new();
    }
}

