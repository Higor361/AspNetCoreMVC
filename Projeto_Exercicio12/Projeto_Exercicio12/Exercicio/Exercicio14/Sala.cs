namespace Exercicio14
{
    public class Sala
    {
        public int Id { get; set; }
        public bool Ocupada { get; set; }

        public Sala(int id)
        {
            Id = id;
            Ocupada = false;
        }

        public string Estado()
        {
            return Ocupada ? "Ocupada" : "Livre";
        }
    }
}
