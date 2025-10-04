using System.ComponentModel.DataAnnotations;

namespace PROG21_C_.Models
{
    public class Livro
    {
        [Key]
        public int IDlivro { get; set; }  
        
        public string? Titulo { get; set; } 
        public string? Cota { get; set; }
        public string? Autor { get; set; }
    }//FIM DA CLASSE
}// FIM DO ESPAÇO DE NOMES 
