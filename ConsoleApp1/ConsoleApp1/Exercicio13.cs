//using System;

//namespace UFCD10792_NST_PROG21_CSHARP.A06_Vetores
//{
//    internal class ExR601_13
//    {
//        public struct Camiao
//        {
//            internal char estado; // 'C' para Chegado, 'E' para Enviado
//            internal string empresa;
//            internal string dataChegada;
//            internal string horaChegada;
//        }

//        public static void Main(string[] args)
//        {
//            const int NUM_CAMIOES = 18;
//            const char CHEGADO = 'C', ENVIADO = 'E';
//            Camiao[] camioes = new Camiao[NUM_CAMIOES];

//            camioes = inicializaCamioes(camioes, CHEGADO);
//            cicloPrincipal(camioes, CHEGADO, ENVIADO);
//            despedida();
//        }

//        public static Camiao[] inicializaCamioes(Camiao[] lista, char CHEGADO)
//        {
//            for (int i = 0; i < lista.Length; i++)
//            {
//                lista[i].estado = CHEGADO;
//                lista[i].empresa = "";
//                lista[i].dataChegada = "";
//                lista[i].horaChegada = "";
//            }
//            return lista;
//        }

//        public static void cicloPrincipal(Camiao[] lista, char CHEGADO, char ENVIADO)
//        {
//            char escolha;
//            bool sair = false;

//            do
//            {
//                mostraMenu();
//                escolha = obtemEscolha();
//                sair = processaEscolha(escolha, lista, CHEGADO, ENVIADO, sair);
//            } while (!sair);
//        }

//        public static void mostraMenu()
//        {
//            Console.Clear();
//            Console.WriteLine("=== Armazém de Camiões ===");
//            Console.WriteLine("A. Listar camiões");
//            Console.WriteLine("B. Enviar camião");
//            Console.WriteLine("C. Chegada de camião");
//            Console.WriteLine("D. Sair");
//            Console.WriteLine("==========================");
//        }

//        public static char obtemEscolha()
//        {
//            Console.Write("Escolha uma opção (A-D): ");
//            string input = Console.ReadLine();
//            return string.IsNullOrEmpty(input) ? 'A' : input.ToUpper()[0];
//        }

//        public static bool processaEscolha(char escolha, Camiao[] lista, char CHEGADO, char ENVIADO, bool sair)
//        {
//            switch (escolha)
//            {
//                case 'A': listarCamioes(lista, CHEGADO); break;
//                case 'B': lista = enviarCamiao(lista, ENVIADO); break;
//                case 'C': lista = chegadaCamiao(lista, CHEGADO); break;
//                case 'D': sair = confirmarSaida(); break;
//                default: Console.WriteLine("Opção inválida!"); pausa(); break;
//            }
//            return sair;
//        }

//        public static void listarCamioes(Camiao[] lista, char CHEGADO)
//        {
//            Console.WriteLine("\nEstado dos camiões:");
//            for (int i = 0; i < lista.Length; i++)
//            {
//                Console.Write($"Camião {i + 1}: ");
//                if (lista[i].estado == CHEGADO)
//                    Console.WriteLine("Chegado");
//                else
//                    Console.WriteLine($"Enviado - {lista[i].empresa} - {lista[i].dataChegada} - {lista[i].horaChegada}");
//            }
//            pausa();
//        }

//        public static Camiao[] enviarCamiao(Camiao[] lista, char ENVIADO)
//        {
//            Console.Write("Número do camião para enviar (1-18): ");
//            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= lista.Length)
//            {
//                if (lista[num - 1].estado == ENVIADO)
//                    Console.WriteLine("Camião já está enviado.");
//                else
//                {
//                    lista[num - 1].estado = ENVIADO;
//                    Console.Write("Nome da empresa: ");
//                    lista[num - 1].empresa = Console.ReadLine();
//                    lista[num - 1].dataChegada = DateTime.Now.ToString("dd/MM/yyyy");
//                    lista[num - 1].horaChegada = DateTime.Now.ToString("HH:mm:ss");
//                    Console.WriteLine("Camião enviado com sucesso!");
//                }
//            }
//            else Console.WriteLine("Número inválido!");
//            pausa();
//            return lista;
//        }

//        public static Camiao[] chegadaCamiao(Camiao[] lista, char CHEGADO)
//        {
//            Console.Write("Número do camião que chegou (1-18): ");
//            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= lista.Length)
//            {
//                if (lista[num - 1].estado == CHEGADO)
//                    Console.WriteLine("Camião já está marcado como chegado.");
//                else
//                {
//                    lista[num - 1].estado = CHEGADO;
//                    lista[num - 1].empresa = "";
//                    lista[num - 1].dataChegada = "";
//                    lista[num - 1].horaChegada = "";
//                    Console.WriteLine("Camião marcado como chegado!");
//                }
//            }
//            else Console.WriteLine("Número inválido!");
//            pausa();
//            return lista;
//        }

//        public static bool confirmarSaida()
//        {
//            Console.Write("Deseja sair? (S/N): ");
//            string resposta = Console.ReadLine();
//            return resposta.ToUpper() == "S";
//        }

//        public static void despedida()
//        {
//            Console.WriteLine("Obrigado por usar o sistema do armazém!");
//        }

//        public static void pausa()
//        {
//            Console.WriteLine("Pressione Enter para continuar...");
//            Console.ReadLine();
//        }
//    }
//}
