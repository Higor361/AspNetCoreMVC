using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UFCD10792_NST_PROG21_CSHARP.A02_Structs.A0202_ParqueV5_func;

namespace UFCD10792_NST_PROG21_CSHARP.A03_ClassesEObjetos
{
    internal class A0303_Menu
    {
        // 1. Dados


        // 2. Funções
        // 2.1 Função construtora
        public A0303_Menu() { 
        
        }

        // 2.2 Função "CicloPrincipal()"
        public void cicloPrincipal(A0302_Parque parque)
        {
            char escolha = '\0';
            bool queroSair = false;

            do
            {
                mostraMenu();
                escolha = obtemEscolha(escolha);
                queroSair = processaEscolha(escolha, 
                    parque, queroSair);
            } while (!queroSair);
        } // Fim da função.

        //*******************************************
        //*  Função "mostraMenu()"
        //********************************************
        public static void mostraMenu()
        {
            Console.Clear();  // Limpa o ecrã
            Console.ForegroundColor = ConsoleColor.Green;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.WriteLine("******************************");
            Console.WriteLine("*        GestParque          *");
            Console.WriteLine("*                            *");
            Console.WriteLine("*   A. Listar lugares.       *");
            Console.WriteLine("*   B. Ocupar lugar.         *");
            Console.WriteLine("*   C. Libertar lugar.       *");
            Console.WriteLine("*   D. Sair do programa.     *");
            Console.WriteLine("*                            *");
            Console.WriteLine("******************************");
            Console.WriteLine();
        } // Fim da função.

        //*******************************************
        //*  Função "obtemEscolha()"
        //********************************************
        public static char obtemEscolha(char escolha)
        {
            Console.Write("Qual é a sua escolha (A-D) [A]? ");
            string resposta = Console.ReadLine();
            if (resposta == "")
            {
                escolha = 'A';
            }
            else
            {
                escolha = resposta[0];
            }
            Console.WriteLine(); // Linha vazia.
            return escolha;

        } // Fim da função.


        //*******************************************
        //*  Função "processaEscolha()"
        //********************************************
        public bool processaEscolha(char escolha,
            A0302_Parque parque, bool queroSair)
        {
            switch (escolha)
            {
                case 'a':
                case 'A':
                    parque.ListarLugares();
                    pausa();
                    break;
                case 'b':
                case 'B':
                    parque.OcuparLugar(); pausa();
                    break;
                case 'c':
                case 'C':
                    parque.LibertarLugar(); pausa();
                    break;
                case 'd':
                case 'D':
                    queroSair = sairDoPrograma(queroSair);
                    break;
                default: escolhaInvalida(); pausa();
                    break;
            } // Fim do switch
            return queroSair;
        } // Fim da função.

        //*******************************************
        //*  Função "sairDoPrograma()"
        //********************************************
        public static bool sairDoPrograma(bool queroSair)
        {
            Console.Write("Tem a certeza que quer " +
            "sair (S/N) [N]? ");
            string resposta2 = Console.ReadLine();
            if (resposta2 != "")
            {
                if (resposta2[0] == 's'
                    || resposta2[0] == 'S')
                {
                    queroSair = true;
                }
            }
            return queroSair;

        } // Fim dsa função.

        //*******************************************
        //*  Função "escolhaInvalida()"
        //********************************************
        public static void escolhaInvalida()
        {
            Console.WriteLine("Escolha inválida!");
            Console.WriteLine("As escolhas vão de "
                + "(A-D)!");
        } // Fim da função.

        //*******************************************
        //*  Função "pausa()"
        //********************************************
        public static void pausa()
        {
            Console.Write("Prima qq tecla para " +
                           "continuar... ");
            Console.ReadLine();
        }

    } // Fim da classe.
} // Fim do namespace - espaço de nomes.
