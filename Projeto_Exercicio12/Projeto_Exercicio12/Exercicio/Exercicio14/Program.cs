namespace Exercicio14
{
    class Program
    {
        static void Main(string[] args)
        {
            CentroFormacao centro = new CentroFormacao();
            Operacoes op = new Operacoes();
            int escolha;

            do
            {
                Console.WriteLine("\n--- Menu Centro de Formação ---");
                Console.WriteLine("1 - Listar salas");
                Console.WriteLine("2 - Entrada numa sala");
                Console.WriteLine("3 - Saída de sala");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha: ");
                escolha = int.Parse(Console.ReadLine());

                switch (escolha)
                {
                    case 1:
                        op.Listar(centro);
                        break;
                    case 2:
                        Console.Write("ID da sala para entrada: ");
                        int idEntrada = int.Parse(Console.ReadLine());
                        op.Entrada(centro, idEntrada);
                        break;
                    case 3:
                        Console.Write("ID da sala para saída: ");
                        int idSaida = int.Parse(Console.ReadLine());
                        op.Saida(centro, idSaida);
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
