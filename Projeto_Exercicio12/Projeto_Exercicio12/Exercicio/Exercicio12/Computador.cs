namespace Projeto_Exercicio12.Exercicio12.Exercicio12
{
    public class Computador
    {
        public int Id { get; set; }
        public bool Ocupado { get; set; }

        public Computador(int id)
        {
            Id = id;
            Ocupado = false;
        }

        public string Estado()
        {
            return Ocupado ? "Ocupado" : "Livre";
        }
    }
}
