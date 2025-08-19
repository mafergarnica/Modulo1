namespace Exercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int quantSalgadinho = 14;
            double precoSalgadinho = 2.00;
            int quantRefrigerante = 8;
            double precoRefrigerante = 2.00;
            double valorSalgadinho = quantSalgadinho * precoSalgadinho;
            double valorRefrigerante = quantRefrigerante * precoRefrigerante;
            double valorTotal = valorRefrigerante + valorSalgadinho;

            Console.WriteLine($"Custo salgadinho: {valorSalgadinho}");
            Console.WriteLine($"Custo refrigerante: {valorRefrigerante}");
            Console.WriteLine($"Total da compra: {valorTotal:F2}");
        }
    }
}
