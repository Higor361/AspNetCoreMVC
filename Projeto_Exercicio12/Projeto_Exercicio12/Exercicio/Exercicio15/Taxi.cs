namespace Exercicio15
{
    public class Taxi
    {
        public int Id { get; set; }
        public bool EmServico { get; set; }

        public Taxi(int id)
        {
            Id = id;
            EmServico = false;
        }

        public string Estado()
        {
            return EmServico ? "Em serviço" : "Livre";
        }
    }
}
