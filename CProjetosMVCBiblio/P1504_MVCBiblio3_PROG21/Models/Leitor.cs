using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class Leitor
    {
        [Key ]
        public int IDLeitor { get; set; }
        [Required(ErrorMessage = "O nome é Obrigatório!")]
        [StringLength(100, ErrorMessage = "O nome  deve ter até 100 caracteres!")]
        public string? Nome { get; set; }
        [Required(ErrorMessage = "O Telefone é Obrigatório!")]
        [StringLength(100, ErrorMessage = "O telefone deve ter até 20 caracteres!")]
        [Phone(ErrorMessage ="O telefone é inválido!")]
        public string? Tel { get; set; }
        [Required(ErrorMessage = "O e-mail é Obrigatório!")]
        [StringLength(100, ErrorMessage = "O e-mail deve ter até 20 caracteres!")]
        [EmailAddress(ErrorMessage ="O emailé invalido!")]
        public string? Email { get; set; }
        public virtual ICollection<Requisicao>? Requisicao { get; set; }


    }
}
