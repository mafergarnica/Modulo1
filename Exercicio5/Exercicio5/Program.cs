namespace Exercicio5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idadeParticipante = 17;
            bool temAutorizacaoPais = true;
            bool jaJogou = false;

            Console.WriteLine($"Idade: {idadeParticipante}");
            Console.WriteLine($"Tem autorização dos pais: {temAutorizacaoPais}");
            Console.WriteLine($"Já jogou antes: {jaJogou}");

            bool maiorOuIgual16 = idadeParticipante >= 16;
            bool exatamente17 = idadeParticipante == 17;

            Console.WriteLine();
            Console.WriteLine($"Maior ou igual a 16 anos? {maiorOuIgual16}");
            Console.WriteLine($"Exatamente 17 anos? {exatamente17}");

            Console.WriteLine();
            Console.WriteLine($"Pode jogar 1 (idade >= 16 E autorização)? {maiorOuIgual16 && temAutorizacaoPais}");
            Console.WriteLine($"Pode jogar 2 (idade >= 16 OU já jogou)? {maiorOuIgual16 || jaJogou}");
            Console.WriteLine($"Não pode jogar (não tem autorização)? {!temAutorizacaoPais}");
        }
    }
}
