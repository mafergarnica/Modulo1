namespace Exercicio14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota1, nota2, nota3;
            nota1 = 8.0;
            nota2 = 5.6;
            nota3 = 7.6;

            double resultado = CalcularMedia(nota1, nota2, nota3);
            Console.WriteLine($"A média das notas é: {resultado:F2}");
        }

        public static double CalcularMedia(double nota1, double nota2, double nota3)
        {
            double resultado = (nota1 + nota2 + nota3) / 3;
            return resultado;
        }
    }
}
