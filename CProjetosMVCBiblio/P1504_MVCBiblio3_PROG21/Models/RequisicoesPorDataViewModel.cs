using Microsoft.CodeAnalysis.Elfie.Serialization;
using P1504_MVCBiblio3_PROG21.ViewModels;
using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class RequisicaoListagemViewModel : IValidatableObject
    {
        public RequisicaoFiltroViewModel Filtro { get; set; } = new();
        public List<LivroListagemVM> LivrosL { get; set; } = new();
        public List<LeitorListagemVM> LeitoresL { get; set; } = new();
        public List<RequisicaoListagemViewModel> RequisicoesL { get; set; } = new();

        public int TotalLivros => LivrosL?.Count ?? 0;
        public int TotalLeitores => LeitoresL?.Count ?? 0;
        public int TotalRequisicoes => RequisicoesL?.Count ?? 0;

        // Função "Validate()".
        // Como se passe este modelo à View, esta função deve estar aqui.
        public IEnumerable<ValidationResult> Validate(
            ValidationContext validationContext)
        {
            if (Filtro.DataInicio.HasValue
            && Filtro.DataFim.HasValue
                && Filtro.DataFim.Value < Filtro.DataInicio.Value)
            {
                yield return new ValidationResult(
                    "A data de fim não pode ser anterior "
                    + "à data de início.",
                    new[] { "Filtro.DataFim" }
                );
            }
        } // Fim da função "Validate()".

    }

}// Fim da classe.