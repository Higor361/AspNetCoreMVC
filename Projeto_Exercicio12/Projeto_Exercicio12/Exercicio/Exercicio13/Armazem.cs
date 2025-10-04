namespace Exercicio13
{
    public class Armazem
    {
        public List<Camiao> ListaCamioes { get; set; }

        public Armazem()
        {
            ListaCamioes = new List<Camiao>();
            for (int i = 1; i <= 18; i++)
            {
                ListaCamioes.Add(new Camiao(i));
            }
        }
    }
}

