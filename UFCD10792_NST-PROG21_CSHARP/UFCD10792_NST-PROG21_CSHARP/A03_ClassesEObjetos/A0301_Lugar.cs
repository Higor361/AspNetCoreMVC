using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static UFCD10792_NST_PROG21_CSHARP.A02_Structs.A0202_ParqueV5_func;

namespace UFCD10792_NST_PROG21_CSHARP.A03_ClassesEObjetos
{
    // Definição de um dado Enumerado
    enum ESTADOLUGAR
    {
        LIVRE,
        OCUPADO
    }


    internal class A0301_Lugar
    {
        // 1. Dados - Propriedades
        public ESTADOLUGAR EstadoLugar {  get; set; }
        public string? Matricula { get; set; }
        public string? DataEntrada { get; set; }
        public string? HoraEntrada { get; set; }

        // 2. Funções 
        // 2.1 Funções Construtoras
        public A0301_Lugar()
        {
            this.LimpaLugar();
        } // Fim da função.

        // 2.2 Funções "Setters"
        // Já definidas com as propriedades.

        // 2.3 Funções "Getters"
        // Já definidas com as propriedades.

        // 2.4 Outras funções
        // Função "ValidaLugar()"
        public bool ValidaLugar(char Estado)
        {
            ESTADOLUGAR EstadoATestar = ESTADOLUGAR.LIVRE;
            if (Estado == 'O')
                EstadoATestar = ESTADOLUGAR.OCUPADO;

            if (EstadoLugar == EstadoATestar)
            {
                Console.Write("O lugar já está ");
                if (EstadoATestar == ESTADOLUGAR.LIVRE)
                    Console.WriteLine("livre!!");
                else if (EstadoATestar == ESTADOLUGAR.OCUPADO)
                    Console.WriteLine("ocupado!!");
                return false;
            }
            else
            {
                return true;
            }
        } // Fim da função.
        // Função "ValidaLugar()"
        public bool ValidaLugar(ESTADOLUGAR EstadoATestar)
        {
            if (EstadoLugar == EstadoATestar)
            {
                Console.Write("O lugar já está ");
                if (EstadoATestar == ESTADOLUGAR.LIVRE)
                    Console.WriteLine("livre!!");
                else if (EstadoATestar == ESTADOLUGAR.OCUPADO)
                    Console.WriteLine("ocupado!!");
                return false;
            }
            else
            {
                return true;
            }
        } // Fim da função.

        // Função "OcupaLugar()"
        public void PreencheLugar()
        {
            EstadoLugar = ESTADOLUGAR.OCUPADO;
            Console.Write("Qual é a matricula? ");
            Matricula = Console.ReadLine();
            DataEntrada = DateTime.Now.ToString("dd/MM/yyyy");
            HoraEntrada = DateTime.Now.ToString("HH:mm:ss");
        } // Fim da função.

        
        // Função "LimpaLugar()"
        public void LimpaLugar()
        {
            EstadoLugar = ESTADOLUGAR.LIVRE;
            Matricula = ""; DataEntrada = ""; HoraEntrada = "";
        } // Fim da função.

        // Função "MostraLugar()"
        public void MostraLugar()
        {
            if (EstadoLugar == ESTADOLUGAR.LIVRE)
                Console.WriteLine("livre.");
            else
            {
                Console.Write(Matricula);
                Console.Write(" - ");
                Console.Write(DataEntrada);
                Console.Write(" - ");
                Console.Write(HoraEntrada);
                Console.WriteLine(".");
            }

        } // Fim da função.




    } // Fim da classe.
} // Fim do namespace - espaço de nomes.
