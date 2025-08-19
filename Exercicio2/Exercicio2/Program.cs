namespace Exercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precoItem1 = 12.50;
            double precoItem2 = 5.99;
            double precoItem3 = 20.00;

            double valorTotal = precoItem1 + precoItem2 + precoItem3;

            Console.WriteLine("Preço item 1: R$" + precoItem1);
            Console.WriteLine("Preço item 2: R$" + precoItem2);
            Console.WriteLine("Preço item 3: R$" + precoItem3);
            Console.WriteLine($"O valor total da compra é: {valorTotal:F2}");

        }
    }
}
