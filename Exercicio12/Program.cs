namespace Exercicio12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string usuarioCorreto = "aluno";
            string senhaCorreta = "1234";
            string usuarioDigitado;
            string senhaDigitada;

            do
            {
                Console.WriteLine("Digite o usuário:");
                usuarioDigitado = Console.ReadLine();
                Console.WriteLine("Digite a senha:");
                senhaDigitada = Console.ReadLine();

                if (usuarioDigitado != usuarioCorreto || senhaDigitada != senhaCorreta)
                    Console.WriteLine("Usuário ou senha inválido");
            } while (usuarioDigitado != usuarioCorreto && senhaDigitada != senhaCorreta);

            Console.WriteLine("Login efetuado com sucesso!");
        }
    }
}
