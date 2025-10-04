using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class Requisicao : IValidatableObject
    {
        [Key]
        public int IDRequisicao { get; set; }
        public int IDLivro { get; set; }

        public int IDLeitor { get; set; }

        [DataType(DataType.Date)]

        public DateTime DataLevantamento { get; set; }
        [DataType(DataType.Date)]
        public DateTime? DataEntrega { get; set; }


        [ForeignKey("IDLivro")]
        public  Livro? Livro { get; set; }
        [ForeignKey("IDLeitor")]
        public Leitor? Leitor { get; set; }
        // Validação personalizada
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // A data de entrega pode ser igual ou posterior à data de levantamento.
            if (DataEntrega.HasValue && DataEntrega.Value < DataLevantamento)
            {
                yield return new ValidationResult(
                    "A data de entrega não pode ser anterior à data de levantamento.",
                    new[] { nameof(DataEntrega) }
                );
            }
        }

    }
}
