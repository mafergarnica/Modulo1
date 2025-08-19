namespace Exercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- Cartão de Visistas Digital ---");

            string nomeProfissional = "João Programador";
            string emailContato = "joaoprog@exemplo.com";
            int anoNascimento = 2009;
            bool estaDisponivel = true;
            int idade = DateTime.Now.Year - 2009;
            

            Console.WriteLine("Nome: " + nomeProfissional);
            Console.WriteLine("Email: " + emailContato);
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine("Status: " + (estaDisponivel ? "Disponível para projetos!" : "Não está disponível no momento!"));


            estaDisponivel = false;
            Console.WriteLine();
            Console.WriteLine("--- Status Atualizado ---");
            Console.WriteLine("Nome: " + nomeProfissional);
            Console.WriteLine("Email: " + emailContato);
            Console.WriteLine($"Idade: {idade} anos");
            Console.WriteLine("Status: " + (estaDisponivel ? "Disponível para projetos!" : "Não está disponível no momento!"));
        }
    }
}
