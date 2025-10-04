namespace Exercicio15
{
    class Program
    {
        static void Main(string[] args)
        {
            Frota frota = new Frota();
            Operacoes op = new Operacoes();
            int escolha;

            do
            {
                Console.WriteLine("\n--- Menu Frota de Táxis ---");
                Console.WriteLine("1 - Listar táxis");
                Console.WriteLine("2 - Marcar serviço");
                Console.WriteLine("3 - Libertar táxi");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha: ");
                escolha = int.Parse(Console.ReadLine());

                switch (escolha)
                {
                    case 1:
                        op.Listar(frota);
                        break;
                    case 2:
                        Console.Write("ID do táxi a marcar: ");
                        int idMarcar = int.Parse(Console.ReadLine());
                        op.MarcarServico(frota, idMarcar);
                        break;
                    case 3:
                        Console.Write("ID do táxi a libertar: ");
                        int idLibertar = int.Parse(Console.ReadLine());
                        op.LibertarTaxi(frota, idLibertar);
                        break;
                    case 4:
                        Console.WriteLine("Saindo...");
                        break;
                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }
            } while (escolha != 4);
        }
    }
}

