namespace Exercicio11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double totalCompras = 0.0;
            char continuarComprando = 's';

            Console.WriteLine("--- Carrinho de Compras ---");

            while (continuarComprando == 's')
            {
                Console.WriteLine("Digite o preço do item:");
                totalCompras = totalCompras + Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Deseja continuar comprando? (digite 's' para sim e 'n' para não");
                continuarComprando = Convert.ToChar(Console.ReadLine().ToLower());
            }

            Console.WriteLine($"Total de compras: {totalCompras:F2}");
        }
    }
}