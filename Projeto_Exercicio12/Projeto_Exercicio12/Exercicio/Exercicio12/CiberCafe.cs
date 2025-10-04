namespace Projeto_Exercicio12.Exercicio12.Exercicio12
{
    public class CiberCafe
    {
        public List<Computador> ListaComputadores { get; set; }

        public CiberCafe()
        {
            ListaComputadores = new List<Computador>();
            for (int i = 1; i <= 10; i++)
            {
                ListaComputadores.Add(new Computador(i));
            }
        }
    }
}

