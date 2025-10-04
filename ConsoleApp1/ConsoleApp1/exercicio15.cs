//using System;
//class Program
//{

//    static void ListarSalas(int[] salas)
//    {
//        Console.WriteLine("\nEstado das salas:");
//        for (int i = 0; i < salas.Length; i++)
//        {
//            string estado = salas[i] == 0 ? "Livre" : "Ocupado";
//            Console.WriteLine($"Sala {i + 1}: {estado}");
//        }
//    }
//    static void Main()
//    {
//        int[] salas = new int[10];
//        bool sair = false;
//        while (!sair)
//        {
//            Console.Clear();
//            Console.WriteLine("======Gestão de sala ==========");
//            Console.WriteLine("====== 1 -  Listar  sala ======");
//            Console.WriteLine("====== 2 - Entrada  sala ======");
//            Console.WriteLine("====== 3  Saída da sala     ===");
//            Console.WriteLine("======== 4 sair do programa====");
//            string opcao = Console.ReadLine();

            
//            switch (opcao)
//            {

//                case "1":
//                    ListarSalas(salas);
//                    Console.WriteLine("\nPrima ENTER para continuar...");
//                    Console.ReadLine();
//                    break;
//                case "2":
//                    EntradaSala(salas);
//                    Console.WriteLine("\nPrima ENTER para continuar...");
//                    Console.ReadLine();
//                    break;
//                case "3":
//                    SaidaSala(salas);
//                    Console.WriteLine("\nPrima ENTER para continuar...");
//                    Console.ReadLine();
//                    break;
//                case "4":
//                    sair = true;
//                    Console.WriteLine("\nPrima ENTER para continuar...");
//                    Console.ReadLine();
//                    break;
//                default:
//                    Console.WriteLine("Opção inválida.");
//                    break; 
//            }
//            if (sair)
//            {
//                Console.WriteLine("\nPrima ENTER para continuar...");
//                Console.ReadLine();

//            }
//        }
//    }
   
//    static void EntradaSala(int[] salas)
//    {
//        Console.Write("\nNúmero da sala para entrada (1-10): ");
//        if (int.TryParse(Console.ReadLine(), out int numero) && numero >= 1 && numero <= 10) 
//        {
//            if (salas[numero - 1] == 0)
//            {
//                salas[numero - 1] = 1;
//                Console.WriteLine("Entrada registrada.");
//            }
//            else
//            {
//                Console.WriteLine("Sala já está ocupada.");
//           }
//        }
//        else
//        {
//            Console.WriteLine("Número inválido.");
//        }
//    }
//        static void SaidaSala(int[] salas)
//        {
//            Console.Write("\n Número da sala saída (1-10): ");
//            if (int.TryParse(Console.ReadLine(), out int numero) &&  numero >= 1 && numero <= 10)
//            {
//                if (salas[numero - 1] == 1)
//                {
//                    salas[numero - 1] = 0;
//                    Console.WriteLine("Saída registra.");
//                }
//                else
//                {
//                    Console.WriteLine("Sala já está livre.");
//                }
//            }
//                else
//                {
//                    Console.WriteLine("Número inválido.");
//                }

            
//        }
//}
