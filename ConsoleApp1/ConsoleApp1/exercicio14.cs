using System;

namespace UFCD10792_NST_PROG21_CSHARP.A06_Vetores
{
    internal class ExR601_14
    {
        public struct Sala
        {
            internal bool ocupada;
            internal string formador;
            internal string curso;
        }

        public static void Main(string[] args)
        {


            Console.Write("Digite o seu nome: ");
            string nomeUtilizador = Console.ReadLine();

            Console.WriteLine($"\nBem-vindo, {nomeUtilizador}! Vamos começar.");



            const int NUM_SALAS = 10;
            Sala[] salas = new Sala[NUM_SALAS];

            salas = inicializaSalas(salas);
            cicloPrincipal(salas);
            despedida(nomeUtilizador);
        }

        public static Sala[] inicializaSalas(Sala[] lista)
        {
            for (int i = 0; i < lista.Length; i++)
            {
                lista[i].ocupada = false;
                lista[i].formador = "";
                lista[i].curso = "";
            }
            return lista;
        }

        public static void cicloPrincipal(Sala[] lista)
        {
            char escolha;
            bool sair = false;

            do
            {
                mostraMenu();
                escolha = obtemEscolha();
                sair = processaEscolha(escolha, lista, sair);
            } while (!sair);
        }

        public static void mostraMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Centro de Formação ===");
            Console.WriteLine("A. Listar salas");
            Console.WriteLine("B. Entrada numa sala");
            Console.WriteLine("C. Saída de sala");
            Console.WriteLine("D. Sair");
            Console.WriteLine("==========================");
        }

        public static char obtemEscolha()
        {
            Console.Write("Escolha uma opção (A-D): ");
            string input = Console.ReadLine();
            return string.IsNullOrEmpty(input) ? 'A' : input.ToUpper()[0];
        }

        public static bool processaEscolha(char escolha, Sala[] lista, bool sair)
        {
            switch (escolha)
            {
                case 'A': listarSalas(lista); break;
                case 'B': lista = entradaSala(lista); break;
                case 'C': lista = saidaSala(lista); break;
                case 'D': sair = confirmarSaida(); break;
                default: Console.WriteLine("Opção inválida!"); pausa(); break;
            }
            return sair;
        }

        public static void listarSalas(Sala[] lista)
        {
            Console.WriteLine("\nEstado das salas:");
            for (int i = 0; i < lista.Length; i++)
            {
                Console.Write($"Sala {i + 1}: ");
                if (lista[i].ocupada)
                    Console.WriteLine($"Ocupada - {lista[i].formador} - {lista[i].curso}");
                else
                    Console.WriteLine("Livre");
            }
            pausa();
        }

        public static Sala[] entradaSala(Sala[] lista)
        {
            Console.Write("Número da sala para entrada (1-10): ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= lista.Length)
            {
                if (lista[num - 1].ocupada)
                    Console.WriteLine("Sala já está ocupada.");
                else
                {
                    lista[num - 1].ocupada = true;
                    Console.Write("Nome do formador: ");
                    lista[num - 1].formador = Console.ReadLine();
                    Console.Write("Nome do curso: ");
                    lista[num - 1].curso = Console.ReadLine();
                    Console.WriteLine("Sala ocupada com sucesso!");
                }
            }
            else Console.WriteLine("Número inválido!");
            pausa();
            return lista;
        }

        public static Sala[] saidaSala(Sala[] lista)
        {
            Console.Write("Número da sala para saída (1-10): ");
            if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= lista.Length)
            {
                if (!lista[num - 1].ocupada)
                    Console.WriteLine("Sala já está livre.");
                else
                {
                    lista[num - 1].ocupada = false;
                    lista[num - 1].formador = "";
                    lista[num - 1].curso = "";
                    Console.WriteLine("Sala libertada com sucesso!");
                }
            }

            pausa();
            return lista;
        }

        public static bool confirmarSaida()
        {
            Console.Write("Deseja sair? (S/N): ");
            string resposta = Console.ReadLine();
            return resposta.ToUpper() == "S";
        }

        public static void despedida(string nome)
        {
            Console.WriteLine($"\nObrigado por usar o sistema do Centro de Formação!, {nome}!");
            Console.WriteLine("Até a próxima!");
        }

        public static void pausa()
        {
            Console.WriteLine("Pressione Enter para continuar...");
            Console.ReadLine();
        }
    }
}

