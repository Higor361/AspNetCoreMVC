namespace Exercicio15
{
    public class Operacoes
    {
        public void Listar(Frota frota)
        {
            foreach (var taxi in frota.Taxis)
            {
                Console.WriteLine($"Táxi {taxi.Id}: {taxi.Estado()}");
            }
        }

        public void MarcarServico(Frota frota, int id)
        {
            var taxi = frota.Taxis.FirstOrDefault(t => t.Id == id);
            if (taxi != null && !taxi.EmServico)
            {
                taxi.EmServico = true;
                Console.WriteLine($"Táxi {id} marcado para serviço.");
            }
            else
            {
                Console.WriteLine("Táxi inválido ou já em serviço.");
            }
        }

        public void LibertarTaxi(Frota frota, int id)
        {
            var taxi = frota.Taxis.FirstOrDefault(t => t.Id == id);
            if (taxi != null && taxi.EmServico)
            {
                taxi.EmServico = false;
                Console.WriteLine($"Táxi {id} libertado.");
            }
            else
            {
                Console.WriteLine("Táxi inválido ou já está livre.");
            }
        }
    }
}
