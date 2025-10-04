namespace Projeto_Exercicio12.Exercicio12.Exercicio12
{
    class Program
    {
        static void Main(string[] args)
        {
            CiberCafe cafe = new CiberCafe();
            Operacoes op = new Operacoes();
            int escolha;

            do
            {
                Console.WriteLine("\n--- Menu CiberCafé ---");
                Console.WriteLine("1 - Listar computadores");
                Console.WriteLine("2 - Alugar computador");
                Console.WriteLine("3 - Libertar computador");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha: ");
                escolha = int.Parse(Console.ReadLine());

                switch (escolha)
                {
                    case 1:
                        op.Listar(cafe);
                        break;
                    case 2:
                        Console.Write("ID do computador a alugar: ");
                        int idAlugar = int.Parse(Console.ReadLine());
                        op.Alugar(cafe, idAlugar);
                        break;
                    case 3:
                        Console.Write("ID do computador a libertar: ");
                        int idLibertar = int.Parse(Console.ReadLine());
                        op.Libertar(cafe, idLibertar);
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
