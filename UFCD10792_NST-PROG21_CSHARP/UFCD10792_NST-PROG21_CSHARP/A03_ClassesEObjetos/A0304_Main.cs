using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UFCD10792_NST_PROG21_CSHARP.A02_Structs.A0202_ParqueV5_func;

namespace UFCD10792_NST_PROG21_CSHARP.A03_ClassesEObjetos
{
    internal class A0304_Main
    {
        public static void Main(string[] args)
        {
            // 1. Dados
            const int NUMLUGARES = 7;

            // 2. Algoritmo
            A0302_Parque parque = new A0302_Parque(NUMLUGARES);
            A0303_Menu menu = new A0303_Menu();
            menu.cicloPrincipal(parque);
            despedida();
        } // Fim da função "Main()"

        //*******************************************
        //*  Função "despedida()"
        //********************************************
        public static void despedida()
        {
            Console.WriteLine("Obrigado por ter usado o programa!");
        } // Fim da função.

    } // Fim da classe.
} // Fim do espaço de nomes.
