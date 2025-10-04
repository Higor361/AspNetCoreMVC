
//﻿//******************************************************
////* Gestão de um parque de Estacionamento
////******************************************************
////* Enunciado:
////*
////*      Faça um programa que gere uma parque de
////*    estacionamento com sete lugares.
////*
////*    O programa deve apresentar o seguinte menu de 
////*    opções:
////*
////*      A. Listar lugares.
////*      B. Ocupar lugar.
////*      C. Libertar lugar.
////*      D. Sair do programa.
////*
////*    O programa deve dar a oportunidade de ser repetido.
////*
////*********************************************************
////* Solução:
////* 1. Dados:
////*    1.1 Quais são os dados do programa?
////*    1.2 Classificar os dados do programa.
////*
////*        Entradas: escolha (char), numLugar (int)
////*        Saídas:   mensagens
////*                  listagem dos lugares
////*
////***********************************************************
////* 2. Algoritmo
////*
////* Ciclo
////* -> Apresentar o menu.
////* -> Obter a escolha do utilizador
////* -> Processar a escolha do utilizador
////*
////************************************************************
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Cryptography.X509Certificates;
//using System.Text;
//using System.Threading.Tasks;

//namespace UFCD10792_NST_PROG21_CSHARP.A02_Structs
//{
//    internal class A0202_ParqueV5_func
//    {
//        //*****************************
//        //* Definição da "struct"
//        //*****************************
//        public struct Lugar
//        {
//            internal char estadoLugar;
//            internal string matricula;
//            internal string dataEntrada;
//            internal string horaEntrada;
//        };

//        //*******************************************
//        //*    Função Principal
//        //********************************************
//        public static void Main(string[] args)
//        {
//            // 1. Dados
//            const int NUMLUGARES = 7;
//            const char LIVRE = 'L', OCUPADO = 'O';
//            Lugar[] lugares = new Lugar[NUMLUGARES];

//            // 2. Algoritmo
//            lugares = inicializaParque(lugares, LIVRE);
//            cicloPrincipal(lugares, LIVRE, OCUPADO);
//            despedida();
//        } // Fim da função principal.

//        //******************************************
//        //* Funções
//        //*******************************************
//        //*******************************************
//        //*  Função "cicloPrincipal()"
//        //********************************************
//        public static void cicloPrincipal(
//            Lugar[] lugares, char LIVRE, char OCUPADO)
//        {
//            char escolha = '\0';
//            bool queroSair = false;

//            do
//            {
//                mostraMenu();
//                escolha = obtemEscolha(escolha);
//                queroSair = processaEscolha(escolha, lugares,
//                     LIVRE, OCUPADO, queroSair);
//            } while (!queroSair);
//        } // Fim da função.


//        //*******************************************
//        //*  Função "inicializaParque()"
//        //********************************************
//        public static Lugar[] inicializaParque(
//            Lugar[] lugares, char LIVRE)
//        {
//            for (int contaLugar = 0; contaLugar < lugares.Length;
//                contaLugar++)
//            {
//                lugares[contaLugar].estadoLugar = LIVRE;
//                lugares[contaLugar].matricula = "";
//                lugares[contaLugar].dataEntrada = "";
//                lugares[contaLugar].horaEntrada = "";
//            }
//            return lugares;
//        } // Fim da função.

//        //*******************************************
//        //*  Função "mostraMenu()"
//        //********************************************
//        public static void mostraMenu()
//        {
//            Console.Clear();  // Limpa o ecrã
//            Console.ForegroundColor = ConsoleColor.Green;
//            Console.BackgroundColor = ConsoleColor.Black;
//            Console.WriteLine("******************************");
//            Console.WriteLine("*        GestParque          *");
//            Console.WriteLine("*                            *");
//            Console.WriteLine("*   A. Listar lugares.       *");
//            Console.WriteLine("*   B. Ocupar lugar.         *");
//            Console.WriteLine("*   C. Libertar lugar.       *");
//            Console.WriteLine("*   D. Sair do programa.     *");
//            Console.WriteLine("*                            *");
//            Console.WriteLine("******************************");
//            Console.WriteLine();
//        } // Fim da função.

//        //*******************************************
//        //*  Função "obtemEscolha()"
//        //********************************************
//        public static char obtemEscolha(char escolha)
//        {
//            Console.Write("Qual é a sua escolha (A-D) [A]? ");
//            string resposta = Console.ReadLine();
//            if (resposta == "")
//            {
//                escolha = 'A';
//            }
//            else
//            {
//                escolha = resposta[0];
//            }
//            Console.WriteLine(); // Linha vazia.
//            return escolha;

//        } // Fim da função.


//        //*******************************************
//        //*  Função "processaEscolha()"
//        //********************************************
//        public static bool processaEscolha(char escolha,
//            Lugar[] lugares, char LIVRE, char OCUPADO,
//            bool queroSair)
//        {
//            switch (escolha)
//            {

//                case 'a':
//                case 'A':
//                    listaLugares(lugares, LIVRE);
//                    break;
//                case 'b':
//                case 'B':
//                    lugares = ocupaLugar(lugares, OCUPADO);
//                    break;
//                case 'c':
//                case 'C':
//                    lugares = libertaLugar(lugares, LIVRE);
//                    break;
//                case 'd':
//                case 'D':
//                    queroSair = sairDoPrograma(queroSair);
//                    break;
//                default: escolhaInvalida(); break;
//            } // Fim do switch
//            return queroSair;
//        } // Fim da função.

//        //*******************************************
//        //*  Função "listaLugares()"
//        //********************************************
//        public static void listaLugares(Lugar[] lugares, char LIVRE)
//        {
//            Console.WriteLine("Listagem dos lugares:");
//            for (int cLugar = 0; cLugar < lugares.Length;
//                cLugar++)
//            {
//                Console.Write("-> Lugar " +
//                    (cLugar + 1) + ": ");
//                if (lugares[cLugar].estadoLugar == LIVRE)
//                    Console.WriteLine("livre.");
//                else
//                {
//                    Console.Write(lugares[cLugar].matricula);
//                    Console.Write(" - ");
//                    Console.Write(lugares[cLugar].dataEntrada);
//                    Console.Write(" - ");
//                    Console.Write(lugares[cLugar].horaEntrada);
//                    Console.WriteLine(".");
//                } // Fim do else.
//            } // Fim do ciclo "for".
//            pausa();
//        } // Fim da função.


//        //*******************************************
//        //*  Função "ocupaLugar()"
//        //********************************************
//        public static Lugar[] ocupaLugar(Lugar[] lugares,
//            char OCUPADO)
//        {
//            Console.Write("Qual é o lugar a ocupar" +
//                  " (1-" + lugares.Length + ")? ");
//            string resposta2 = Console.ReadLine();
//            if (resposta2 == "") // Resposta vazia
//            {
//                Console.WriteLine("Erro! " +
//                    "Não inseriu valor!");
//            }
//            else // Resposta não vazia
//            {
//                if (!Char.IsDigit(resposta2[0]))
//                {
//                    Console.WriteLine("Erro! " +
//                        "Não inseriu valor numérico!");
//                }
//                else  // Valor numérico
//                {
//                    int numLugar = Convert.ToInt32(
//                        resposta2[0]) - 48;
//                    if (numLugar < 1
//                        || numLugar > lugares.Length)
//                    {
//                        Console.WriteLine(
//                            "Valor de lugar fora do"
//                            + " intervalo permitido!");
//                        Console.WriteLine(
//                            "Os valores devem estar " +
//                            "entre 1 e " +
//                            lugares.Length + ".");
//                    }
//                    else  // valor válido
//                    {
//                        if (lugares[numLugar - 1].estadoLugar
//                            == OCUPADO)
//                        {
//                            Console.WriteLine(
//                             "O lugar já está ocupado!");
//                        }
//                        else
//                        {
//                            lugares[numLugar - 1].estadoLugar
//                                = OCUPADO;
//                            Console.Write("Qual é a matricula? ");
//                            lugares[numLugar - 1].matricula =
//                                Console.ReadLine();
//                            lugares[numLugar - 1].dataEntrada =
//                                    DateTime.Now.ToString("dd/MM/yyyy");
//                            lugares[numLugar - 1].horaEntrada =
//                                    DateTime.Now.ToString("HH:mm:ss");
//                            Console.WriteLine();
//                            Console.WriteLine(
//                                "Lugar ocupado " +
//                                "com sucesso!");
//                        }
//                    }
//                }
//            }
//            pausa();
//            return lugares;
//        } // Fim da função.

//        //*******************************************
//        //*  Função "libertaLugar()"
//        //********************************************
//        public static Lugar[] libertaLugar(Lugar[] lugares,
//            char LIVRE)
//        {
//            Console.Write("Qual é o lugar a libertar" +
//                  " (1-" + lugares.Length + ")? ");
//            string resposta2 = Console.ReadLine();
//            if (resposta2 == "") // Resposta vazia
//            {
//                Console.WriteLine("Erro! " +
//                    "Não inseriu valor!");
//            }
//            else // Resposta não vazia
//            {
//                if (!Char.IsDigit(resposta2[0]))
//                {
//                    Console.WriteLine("Erro! " +
//                        "Não inseriu valor numérico!");
//                }
//                else  // Valor numérico
//                {
//                    int numLugar = Convert.ToInt32(
//                        resposta2[0]) - 48;
//                    if (numLugar < 1
//                        || numLugar > lugares.Length)
//                    {
//                        Console.WriteLine(
//                            "Valor de lugar fora do"
//                            + " intervalo permitido!");
//                        Console.WriteLine(
//                            "Os valores devem estar " +
//                            "entre 1 e " +
//                            lugares.Length + ".");
//                    }
//                    else  // valor válido
//                    {
//                        if (lugares[numLugar - 1].estadoLugar
//                            == LIVRE)
//                        {
//                            Console.WriteLine(
//                             "O lugar já está livre!");
//                        }
//                        else
//                        {
//                            lugares[numLugar - 1].estadoLugar
//                                = LIVRE;
//                            lugares[numLugar - 1].matricula = "";
//                            lugares[numLugar - 1].dataEntrada = "";
//                            lugares[numLugar - 1].horaEntrada = "";
//                            Console.WriteLine();
//                            Console.WriteLine(
//                                "Lugar libertado " +
//                                "com sucesso!");
//                        }
//                    }
//                }
//            }
//            pausa();
//            return lugares;
//        } // Fim da função.

//        //*******************************************
//        //*  Função "sairDoPrograma()"
//        //********************************************
//        public static bool sairDoPrograma(bool queroSair)
//        {
//            Console.Write("Tem a certeza que quer " +
//            "sair (S/N) [N]? ");
//            string resposta2 = Console.ReadLine();
//            if (resposta2 != "")
//            {
//                if (resposta2[0] == 's'
//                    || resposta2[0] == 'S')
//                {
//                    queroSair = true;
//                }
//            }
//            return queroSair;

//        } // Fim dsa função.

//        //*******************************************
//        //*  Função "escolhaInvalida()"
//        //********************************************
//        public static void escolhaInvalida()
//        {
//            Console.WriteLine("Escolha inválida!");
//            Console.WriteLine("As escolhas vão de "
//                + "(A-D)!");
//            pausa();
//        } // Fim da função.

//        //*******************************************
//        //*  Função "despedida()"
//        //********************************************
//        public static void despedida()
//        {
//            Console.WriteLine("Obrigado por ter usado o programa!");
//        } // Fim da função.

//        //*******************************************
//        //*  Função "pausa()"
//        //********************************************
//        public static void pausa()
//        {
//            Console.Write("Prima qq tecla para " +
//                           "continuar... ");
//            Console.ReadLine();
//        }
//    } // Fim da Classe
//} // Fim do espaço de nomes "namespace"

