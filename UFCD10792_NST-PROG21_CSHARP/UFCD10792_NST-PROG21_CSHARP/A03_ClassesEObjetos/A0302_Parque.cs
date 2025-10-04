using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UFCD10792_NST_PROG21_CSHARP.A02_Structs.A0202_ParqueV5_func;

namespace UFCD10792_NST_PROG21_CSHARP.A03_ClassesEObjetos
{
    internal class A0302_Parque
    {
        // 1. Dados
        // Array estático
        // A0301_Lugar[] lugares = new A0301_Lugar[] { };
        // Declaração de um "array" ou vetor dinâmico de objetos.
        public List<A0301_Lugar> Lugares = new List<A0301_Lugar>();

        // 2. Funções
        // 2.1 Função Construtora
        public A0302_Parque(int NumLugares)
        {
            if (NumLugares > 0)
            {
                for (int cLugar = 0; cLugar < NumLugares; cLugar++)
                {
                    A0301_Lugar lugar = new A0301_Lugar();
                    Lugares.Add(lugar);
                } // Fim do ciclo.
            }
            else
            {
                Console.WriteLine("Número de lugares inválido!");
            }
        } // Fim da função construtora.

        // 2.2 Outras funções
        // Função "ListarLugares()"
        public void ListarLugares()
        {
            Console.WriteLine("Listagem dos lugares:");
            for (int cLugar = 0; cLugar < Lugares.Count;
                cLugar++)
            {
                Console.Write("-> Lugar " +
                    (cLugar + 1) + ": ");
                Lugares[cLugar].MostraLugar();
            } // Fim do ciclo for.

        } // Fim da função.

        // Função "ValidarResposta()"
        public bool ValidarResposta(string resposta)
        {
            if (resposta == "") // Resposta vazia
            {
                Console.WriteLine("Erro! " +
                    "Não inseriu valor!");
                return false;
            }
            else // Resposta não vazia
            {
                if (!Char.IsDigit(resposta[0]))
                {
                    Console.WriteLine("Erro! " +
                        "Não inseriu valor numérico!");
                    return false;
                }
                else  // Valor numérico
                {
                    int numLugar = Convert.ToInt32(
                        resposta[0]) - 48;
                    if (numLugar < 1
                        || numLugar > Lugares.Count)
                    {
                        Console.WriteLine(
                            "Valor de lugar fora do"
                            + " intervalo permitido!");
                        Console.WriteLine(
                            "Os valores devem estar " +
                            "entre 1 e " +
                            Lugares.Count + ".");
                        return false;
                    } // Fim do if (numLugar < 1
                      //  || numLugar > Lugares.Count)
                } // Fim do else
              } // Fim do else 

            return true;
            } // Fim da função


        // Função "OcuparLugar()"
        public void OcuparLugar()
        {
            Console.Write("Qual é o lugar a ocupar" +
                  " (1-" + Lugares.Count + ")? ");
            string resposta = Console.ReadLine();
            if (ValidarResposta(resposta))
            {
                int numLugar = Convert.ToInt32(resposta);
                if (Lugares[numLugar-1].ValidaLugar('O'))
                {
                    Lugares[numLugar - 1].PreencheLugar();
                    Console.WriteLine();
                    Console.WriteLine(
                        "Lugar ocupado " +
                        "com sucesso!");
                }
            } // Fim do if (ValidaResposta())
        } // Fim da função.

        // Função "LibertarLugar()"
        public void LibertarLugar()
        {
            Console.Write("Qual é o lugar a libertar" +
                  " (1-" + Lugares.Count + ")? ");
            string resposta = Console.ReadLine();
            if (ValidarResposta(resposta))
            {
                int numLugar = Convert.ToInt32(resposta);
                if (Lugares[numLugar - 1].ValidaLugar('L'))
                {
                    Lugares[numLugar - 1].LimpaLugar();
                    Console.WriteLine();
                    Console.WriteLine(
                        "Lugar libertado " +
                        "com sucesso!");
                }
            } // Fim do if (ValidaResposta())
        } // Fim da função.


    } // Fim da Classe.
} // Fim do namespace - espaço de nomes.
