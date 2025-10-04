using System.ComponentModel.DataAnnotations;

namespace P1601_RazorBiblio_PROG21
{
    public class Livro
    {
        [Key]
        public int IDLivro { get; set; }
        [Required]
        public string? Titulo { get; set; }
        [Required]
        public string? Autor {  get; set; }
        public string? ISBN { get; set; }
        public string? Cota {  get; set; }



    }// fim da classe 
}
