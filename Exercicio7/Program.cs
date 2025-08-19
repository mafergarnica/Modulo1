namespace Exercicio7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string senhaCorreta = "aulaCsharp";
            string senhaDigitada = "aulaCsharp";

            Console.WriteLine($"Senha digitada: {senhaDigitada}");

            if (senhaDigitada == senhaCorreta)
            {
                Console.WriteLine("Acesso liberado");
            }
            else
            {
                Console.WriteLine("Senha incorreta, acesso negado");
            }

            
        }
    }
}
