namespace Exercicio15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double precoProduto = 45.0;
            double precoMaxPromo = 50.0;
            Console.WriteLine($"Verificando produto 1:{precoProduto} com máximo de {precoMaxPromo}");
            Console.WriteLine(VerificarPrecoPromocional(precoProduto, precoMaxPromo));

            double precoProduto2 = 55.0;
            double precoMaxPromo2 = 50.0;
            Console.WriteLine($"Verificando produto 1:{precoProduto2} com máximo de {precoMaxPromo2}");
            Console.WriteLine(VerificarPrecoPromocional(precoProduto2, precoMaxPromo2));
        }

        public static bool VerificarPrecoPromocional(double precoProduto, double precoMaxPromo)
        {
            if (precoProduto <= precoMaxPromo)
            {
                Console.WriteLine("Está em promoção!");
                return true;
            }
            else
            {
                Console.WriteLine("Não está em promoção!");
                return false;
            }
        }
    }
}
