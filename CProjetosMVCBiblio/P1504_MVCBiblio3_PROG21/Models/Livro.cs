using System.ComponentModel.DataAnnotations;

namespace P1504_MVCBiblio3_PROG21.Models
{
    public class Livro
    {
        [Key]

        public int IDLivro { get; set; }
        [Required(ErrorMessage = "O Título é Obrigatório!")]
        [StringLength(100, ErrorMessage = "O título deve ter até 100 caracteres!")]
        public string?  Titulo { get; set; }
        [Required(ErrorMessage = "O Autor é Obrigatório!")]
        [StringLength(60, ErrorMessage = "O Autor deve ter até 60 caracteres!")]
        public string? Autor { get; set; }
        [Required(ErrorMessage = "A cota é Obrigatória!")]
        [StringLength(100, ErrorMessage = "O título deve ter até 20 caracteres!")]
        public string?  Cota { get; set; }
        public virtual ICollection<Requisicao>? Requisicao { get; set; }

    }
}
