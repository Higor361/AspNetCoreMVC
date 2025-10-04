using System;
using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.ViewModels;

public class RequisicaoFiltroViewModel
{
    [Display(Name = "Data de Início")]
    [DataType(DataType.Date)]
    public DateTime? DataInicio { get; set; }

    [Display(Name = "Data de Fim")]
    [DataType(DataType.Date)]
    public DateTime? DataFim { get; set; }

    public string TipoConsulta { get; set; } = "requisicoes"; // valor padrão
}
