namespace Exercicio13
{
    public class Operacoes
    {
        public void Listar(Armazem armazem)
        {
            foreach (var c in armazem.ListaCamioes)
            {
                Console.WriteLine($"Camião {c.Id}: {c.Estado()}");
            }
        }

        public void Enviar(Armazem armazem, int id)
        {
            var c = armazem.ListaCamioes.FirstOrDefault(x => x.Id == id);
            if (c != null && !c.Enviado)
            {
                c.Enviado = true;
                Console.WriteLine($"Camião {id} enviado.");
            }
            else
            {
                Console.WriteLine("Camião inválido ou já enviado.");
            }
        }

        public void Chegada(Armazem armazem, int id)
        {
            var c = armazem.ListaCamioes.FirstOrDefault(x => x.Id == id);
            if (c != null && c.Enviado)
            {
                c.Enviado = false;
                Console.WriteLine($"Camião {id} chegou ao armazém.");
            }
            else
            {
                Console.WriteLine("Camião inválido ou já está no armazém.");
            }
        }
    }
}
