namespace Exercicio14
{
    public class Operacoes
    {
        public void Listar(CentroFormacao centro)
        {
            foreach (var sala in centro.Salas)
            {
                Console.WriteLine($"Sala {sala.Id}: {sala.Estado()}");
            }
        }

        public void Entrada(CentroFormacao centro, int id)
        {
            var sala = centro.Salas.FirstOrDefault(s => s.Id == id);
            if (sala != null && !sala.Ocupada)
            {
                sala.Ocupada = true;
                Console.WriteLine($"Entrada na sala {id} registada.");
            }
            else
            {
                Console.WriteLine("Sala inválida ou já ocupada.");
            }
        }

        public void Saida(CentroFormacao centro, int id)
        {
            var sala = centro.Salas.FirstOrDefault(s => s.Id == id);
            if (sala != null && sala.Ocupada)
            {
                sala.Ocupada = false;
                Console.WriteLine($"Saída da sala {id} registada.");
            }
            else
            {
                Console.WriteLine("Sala inválida ou já está livre.");
            }
        }
    }
}
