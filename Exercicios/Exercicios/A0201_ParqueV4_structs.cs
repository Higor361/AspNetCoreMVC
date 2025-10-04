
﻿//******************************************************
//* Gestão de um parque de Estacionamento
//******************************************************
//* Enunciado:
//*
//*      Faça um programa que gere uma parque de
//*    estacionamento com sete lugares.
//*
//*    O programa deve apresentar o seguinte menu de 
//*    opções:
//*
//*      A. Listar lugares.
//*      B. Ocupar lugar.
//*      C. Libertar lugar.
//*      D. Sair do programa.
//*
//*    O programa deve dar a oportunidade de ser repetido.
//*
//*********************************************************
//* Solução:
//* 1. Dados:
//*    1.1 Quais são os dados do programa?
//*    1.2 Classificar os dados do programa.
//*
//*        Entradas: escolha (char), numLugar (int)
//*        Saídas:   mensagens
//*                  listagem dos lugares
//*
//***********************************************************
//* 2. Algoritmo
//*
//* Ciclo
//* -> Apresentar o menu.
//* -> Obter a escolha do utilizador
//* -> Processar a escolha do utilizador
//*
//************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UFCD10792_NST_PROG21_CSHARP.A02_Structs
{
    internal class A0201_ParqueV4_structs
    {
        //*****************************
        //* Definição da "struct"
        //*****************************
        struct Lugar
        {
            internal char estadoLugar;
            internal string matricula;
            internal string dataEntrada;
            internal string horaEntrada;
        };




        public static void Main(string[] args)
        {
            // 1. Dados
            const int NUMLUGARES = 7;
            const char LIVRE = 'L', OCUPADO = 'O';
            Lugar[] lugares = new Lugar[NUMLUGARES];
            char escolha = '\0';
            bool queroSair = false;

            // 2. Algoritmo
            // 2.0 Inicialização do vetor
            for (int contaLugar = 0; contaLugar < NUMLUGARES;
                contaLugar++)
            {
                lugares[contaLugar].estadoLugar = LIVRE;
                lugares[contaLugar].matricula = "";
                lugares[contaLugar].dataEntrada = "";
                lugares[contaLugar].horaEntrada = "";
            }


            // Ciclo principal
            do
            {
                // 2.1 Apresentar o menu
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

                // 2.2 Obter a escolha do utilizador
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
                // 2.3 Processar a escolha do utilizador
                switch (escolha)
                {
                    case 'a':
                    case 'A': // Listar lugares
                        {
                            Console.WriteLine("Listagem dos lugares:");
                            for (int cLugar = 0; cLugar < NUMLUGARES;
                                cLugar++)
                            {
                                Console.Write("-> Lugar " +
                                    (cLugar + 1) + ": ");
                                if (lugares[cLugar].estadoLugar == LIVRE)
                                    Console.WriteLine("livre.");
                                else
                                {
                                    Console.Write(lugares[cLugar].matricula);
                                    Console.Write(" - ");
                                    Console.Write(lugares[cLugar].dataEntrada);
                                    Console.Write(" - ");
                                    Console.Write(lugares[cLugar].horaEntrada);
                                    Console.WriteLine(".");
                                } // Fim do else.
                            } // Fim do ciclo "for".
                            Console.Write("Prima qq tecla para " +
                                "continuar... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'b':
                    case 'B':  // Ocupar lugar
                        {
                            Console.Write("Qual é o lugar a ocupar" +
                                " (1-" + NUMLUGARES + ")? ");
                            string resposta2 = Console.ReadLine();
                            if (resposta2 == "") // Resposta vazia
                            {
                                Console.WriteLine("Erro! " +
                                    "Não inseriu valor!");
                            }
                            else // Resposta não vazia
                            {
                                if (!Char.IsDigit(resposta2[0]))
                                {
                                    Console.WriteLine("Erro! " +
                                        "Não inseriu valor numérico!");
                                }
                                else  // Valor numérico
                                {
                                    int numLugar = Convert.ToInt32(
                                        resposta2[0]) - 48;
                                    if (numLugar < 1
                                        || numLugar > NUMLUGARES)
                                    {
                                        Console.WriteLine(
                                            "Valor de lugar fora do"
                                            + " intervalo permitido!");
                                        Console.WriteLine(
                                            "Os valores devem estar " +
                                            "entre 1 e " +
                                            NUMLUGARES + ".");
                                    }
                                    else  // valor válido
                                    {
                                        if (lugares[numLugar - 1].estadoLugar
                                            == OCUPADO)
                                        {
                                            Console.WriteLine(
                                             "O lugar já está ocupado!");
                                        }
                                        else
                                        {
                                            lugares[numLugar - 1].estadoLugar
                                                = OCUPADO;
                                            Console.Write("Qual é a matricula? ");
                                            lugares[numLugar - 1].matricula =
                                                Console.ReadLine();
                                            lugares[numLugar - 1].dataEntrada =
                                                    DateTime.Now.ToString("dd/MM/yyyy");
                                            lugares[numLugar - 1].horaEntrada =
                                                    DateTime.Now.ToString("HH:mm:ss");
                                            Console.WriteLine();
                                            Console.WriteLine(
                                                "Lugar ocupado " +
                                                "com sucesso!");
                                        }
                                    }
                                }
                            }
                            Console.Write("Prima qq tecla para " +
                                "continuar... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'c':
                    case 'C':  // Libertar lugar
                        {
                            Console.Write("Qual é o lugar a libertar" +
                                " (1-" + NUMLUGARES + ")? ");
                            string resposta2 = Console.ReadLine();
                            if (resposta2 == "") // Resposta vazia
                            {
                                Console.WriteLine("Erro! " +
                                    "Não inseriu valor!");
                            }
                            else // Resposta não vazia
                            {
                                if (!Char.IsDigit(resposta2[0]))
                                {
                                    Console.WriteLine("Erro! " +
                                        "Não inseriu valor numérico!");
                                }
                                else  // Valor numérico
                                {
                                    int numLugar = Convert.ToInt32(
                                        resposta2[0]) - 48;
                                    if (numLugar < 1
                                        || numLugar > NUMLUGARES)
                                    {
                                        Console.WriteLine(
                                            "Valor de lugar fora do"
                                            + " intervalo permitido!");
                                        Console.WriteLine(
                                            "Os valores devem estar " +
                                            "entre 1 e " +
                                            NUMLUGARES + ".");
                                    }
                                    else  // valor válido
                                    {
                                        if (lugares[numLugar - 1].estadoLugar
                                            == LIVRE)
                                        {
                                            Console.WriteLine(
                                             "O lugar já está livre!");
                                        }
                                        else
                                        {
                                            lugares[numLugar - 1].estadoLugar
                                                = LIVRE;
                                            lugares[numLugar - 1].matricula = "";
                                            lugares[numLugar - 1].dataEntrada = "";
                                            lugares[numLugar - 1].horaEntrada = "";
                                            Console.WriteLine();
                                            Console.WriteLine(
                                                "Lugar libertado " +
                                                "com sucesso!");
                                        }
                                    }
                                }
                            }
                            Console.Write("Prima qq tecla para " +
                                "continuar... ");
                            Console.ReadLine();
                            break;
                        }
                    case 'd':
                    case 'D':  // Sair do programa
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
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Escolha inválida!");
                            Console.WriteLine("As escolhas vão de "
                                + "(A-D)!");
                            Console.Write("Prima qq tecla para " +
                                "continuar... ");
                            Console.ReadLine();
                            break;
                        }
                } // Fim do switch

            } while (!queroSair);
            Console.WriteLine("Obrigado por ter usado o programa!");
        } // Fim da função principal.


    } // Fim da Classe
} // Fim do espaço de nomes "namespace"

