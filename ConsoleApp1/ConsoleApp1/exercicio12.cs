using System;

namespace UFCD10792_NST_PROG21_CSHARP.A06_Vetores
{
    internal class ExR601_12
    {
        public struct Computador
        {
            internal char estado; // 'L' para livre, 'A' para alugado
            internal string cliente;
            internal string dataInicio;
            internal string horaInicio;
        }

        public static void Main(string[] args)
        {
            const int NUM_COMPUTADORES = 10;
            const char LIVRE = 'L', ALUGADO = 'A';
            Computador[] computadores = new Computador[NUM_COMPUTADORES];

            computadores = inicializaComputadores(computadores, LIVRE);
            cicloPrincipal(computadores, LIVRE, ALUGADO);
            despedida();
        }

        public static Computador[] inicializaComputadores(Computador[] comps, char LIVRE)
        {
            for (int i = 0; i < comps.Length; i++)
            {
                comps[i].estado = LIVRE;
                comps[i].cliente = "";
                comps[i].dataInicio = "";
                comps[i].horaInicio = "";
            }
            return comps;
        }

        public static void cicloPrincipal(Computador[] comps, char LIVRE, char ALUGADO)
        {
            char escolha;
            bool sair = false;

            do
            {
                mostraMenu();
                escolha = obtemEscolha();
                sair = processaEscolha(escolha, comps, LIVRE, ALUGADO, sair);
            } while (!sair);
        }

        public static void mostraMenu()
        {
            Console.Clear();
            Console.WriteLine("=== CiberCafé ===");
            Console.WriteLine("A. Listar computadores");
            Console.WriteLine("B. Alugar computador");
            Console.WriteLine("C. Libertar computador");
            Console.WriteLine("D. Sair");
            Console.WriteLine("=================");
        }

        public static char obtemEscolha()
        {
            Console.Write("Escolha uma opção (A-D): ");
            string input = Console.ReadLine();
            return string.IsNullOrEmpty(input) ? 'A' : input.ToUpper()[0];
        }

        public static bool processaEscolha(char escolha, Computador[] comps, char LIVRE, char ALUGADO, bool sair)
        {
            switch (escolha)
            {
                case 'A': listaComputadores(comps, LIVRE); break;
                case 'B': comps = alugarComputador(comps, ALUGADO); break;
                case 'C': comps = libertarComputador(comps, LIVRE); break;
                case 'D': sair = confirmarSaida(); break;
                default: Console.WriteLine("Opção inválida!"); pausa(); break;
            }
            return sair;
        }

        public static void listaComputadores(Computador[] comps, char LIVRE)
        {
            Console.WriteLine("\nEstado dos computadores:");
            for (int i = 0; i < comps.Length; i++)
            {
                Console.Write($"Computador {i + 1}: ");
                if (comps[i].estado == LIVRE)
                    Console.WriteLine("Livre");
                else
                    Console.WriteLine($"{comps[i].cliente} - {comps[i].dataInicio} - {comps[i].horaInicio}");
            }
            pausa();
        }

        public static Computador[] alugarComputador(Computador[] comps, char ALUGADO)
        {
            Console.Write("Número do computador para alugar (1-10): ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= comps.Length)
            {
                if (comps[num - 1].estado == ALUGADO)
                    Console.WriteLine("Computador já está alugado.");
                else
                {
                    comps[num - 1].estado = ALUGADO;
                    Console.Write("Nome do cliente: ");
                    comps[num - 1].cliente = Console.ReadLine();
                    comps[num - 1].dataInicio = DateTime.Now.ToString("dd/MM/yyyy");
                    comps[num - 1].horaInicio = DateTime.Now.ToString("HH:mm:ss");
                    Console.WriteLine("Computador alugado com sucesso!");
                }
            }
            else Console.WriteLine("Número inválido!");
            pausa();
            return comps;
        }

        public static Computador[] libertarComputador(Computador[] comps, char LIVRE)
        {
            Console.Write("Número do computador para libertar (1-10): ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= comps.Length)
            {
                if (comps[num - 1].estado == LIVRE)
                    Console.WriteLine("Computador já está livre.");
                else
                {
                    comps[num - 1].estado = LIVRE;
                    comps[num - 1].cliente = "";
                    comps[num - 1].dataInicio = "";
                    comps[num - 1].horaInicio = "";
                    Console.WriteLine("Computador libertado com sucesso!");
                }
            }
            else Console.WriteLine("Número inválido!");
            pausa();
            return comps;
        }

        public static bool confirmarSaida()
        {
            Console.Write("Deseja sair? (S/N): ");
            string resposta = Console.ReadLine();
            return resposta.ToUpper() == "S";
        }

        public static void despedida()
        {
            Console.WriteLine("Obrigado por usar o sistema do CiberCafé!");
        }

        public static void pausa()
        {
            Console.WriteLine("Pressione Enter para continuar...");
            Console.ReadLine();
        }
    }
}
