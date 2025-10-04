using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class RequisicaoFiltroViewModel : IValidatableObject

    {
        [DataType(DataType.Date)]
        public DateTime? DataInicio { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DataFim { get; set; }

        public List<Requisicao> Resultados { get; set; } = new();

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DataInicio.HasValue && DataFim.HasValue
                && DataFim.Value < DataInicio.Value)
            {
                yield return new ValidationResult(
                    "A data de fim não pode ser anterior à data de início.",
                    new[] { nameof(DataFim) }
                );
            }
        }
    }
}
