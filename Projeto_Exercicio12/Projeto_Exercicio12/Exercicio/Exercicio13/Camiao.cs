namespace Exercicio13
{
    public class Camiao
    {
        public int Id { get; set; }
        public bool Enviado { get; set; }

        public Camiao(int id)
        {
            Id = id;
            Enviado = false;
        }

        public string Estado()
        {
            return Enviado ? "Enviado" : "No armazém";
        }
    }
}
