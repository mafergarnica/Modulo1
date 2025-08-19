namespace Exercicio8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double nota = 8.5;

            Console.WriteLine($"Nota do aluno: {nota}");

            if (nota >= 9.0)
            {
                Console.WriteLine("Conceito: A");
            }
            else if (nota >= 8.0)
            {
                Console.WriteLine("Conceito: B");
            }
            else if (nota >= 7.0)
            {
                Console.WriteLine("Conceito: C");
            }
            else if (nota >= 6.0)
            {
                Console.WriteLine("Conceito: D");
            }
            else
            {
                Console.WriteLine("Conceito: F");
            }
        }
    }
}
