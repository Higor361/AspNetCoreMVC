namespace Exercicio13
{
    class Program
    {
        static void Main(string[] args)
        {
            Armazem armazem = new Armazem();
            Operacoes op = new Operacoes();
            int escolha;

            do
            {
                Console.WriteLine("\n--- Menu Armazém ---");
                Console.WriteLine("1 - Listar camiões");
                Console.WriteLine("2 - Enviar camião");
                Console.WriteLine("3 - Chegada de camião");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha: ");
                escolha = int.Parse(Console.ReadLine());

                switch (escolha)
                {
                    case 1:
                        op.Listar(armazem);
                        break;
                    case 2:
                        Console.Write("ID do camião a enviar: ");
                        int idEnviar = int.Parse(Console.ReadLine());
                        op.Enviar(armazem, idEnviar);
                        break;
                    case 3:
                        Console.Write("ID do camião que chegou: ");
                        int idChegada = int.Parse(Console.ReadLine());
                        op.Chegada(armazem, idChegada);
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
