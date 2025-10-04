namespace Exercicio14
{
    public class CentroFormacao
    {
        public List<Sala> Salas { get; set; }

        public CentroFormacao()
        {
            Salas = new List<Sala>();
            for (int i = 1; i <= 10; i++)
            {
                Salas.Add(new Sala(i));
            }
        }
    }
}
