namespace App5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите число n (0-20): ");
            if(!int.TryParse(Console.ReadLine(),out int num) || num < 0 || num > 20)
                {
                Console.WriteLine("Ошибка ввода.");
                return;
                }
            Console.WriteLine($"Факториал {num}! = {CalculateFactorial(ref num)}");
        }
        static long CalculateFactorial(ref int number)
        {
            long result = 1;
            for(int i = 2; i<= number; i++)
            {
                result *= i;
            }
            return result;
        }
    }
}
