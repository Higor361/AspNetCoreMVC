using System;

namespace Exercicios12
{
    internal struct Sala
    {
        public int Numero;
        public int Capacidade;
        public string Tipo;
        public bool EstaOcupada;

        public void MostrarInfo()
        {
            Console.WriteLine($"Sala {Numero} - Capacidade: {Capacidade} - Tipo: {Tipo} - Ocupada: {EstaOcupada}");
        }

        public void AlterarEstado(bool novoEstado)
        {
            EstaOcupada = novoEstado;
        }
    }

    internal class SalaStruct
    {
        static void Main(string[] args)
        {
            Sala sala1 = new Sala
            {
                Numero = 101,
                Capacidade = 30,
                Tipo = "Laboratório",
                EstaOcupada = false
            };

            sala1.MostrarInfo();
            sala1.AlterarEstado(true);
            Console.WriteLine("\nApós alteração de estado:");
            sala1.MostrarInfo();
        }
    }
}
