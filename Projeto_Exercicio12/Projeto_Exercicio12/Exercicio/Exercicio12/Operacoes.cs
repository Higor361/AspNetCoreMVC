namespace Projeto_Exercicio12.Exercicio12.Exercicio12
{
    public class Operacoes
    {
        public void Listar(CiberCafe cafe)
        {
            foreach (var pc in cafe.ListaComputadores)
            {
                Console.WriteLine($"Computador {pc.Id}: {pc.Estado()}");
            }
        }

        public void Alugar(CiberCafe cafe, int id)
        {
            var pc = cafe.ListaComputadores.FirstOrDefault(x => x.Id == id);
            if (pc != null && !pc.Ocupado)
            {
                pc.Ocupado = true;
                Console.WriteLine($"Computador {id} alugado.");
            }
            else
            {
                Console.WriteLine("Computador inválido ou já ocupado.");
            }
        }

        public void Libertar(CiberCafe cafe, int id)
        {
            var pc = cafe.ListaComputadores.FirstOrDefault(x => x.Id == id);
            if (pc != null && pc.Ocupado)
            {
                pc.Ocupado = false;
                Console.WriteLine($"Computador {id} libertado.");
            }
            else
            {
                Console.WriteLine("Computador inválido ou já livre.");
            }
        }
    }
}
