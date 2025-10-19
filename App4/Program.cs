using System.Reflection.Metadata.Ecma335;

namespace App4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            if (SplitIntoWords(out string FirstWord, out int size) == true)
            {
                Console.WriteLine("Первое слово: "+FirstWord);
                Console.WriteLine("Количество слов: "+size);
                return;
            }
            else
            {
                Console.WriteLine("Ошибка ввода.");
            }
        }
        static bool SplitIntoWords(out string word, out int size)
        {
            word = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(word))
            {
                word = string.Empty;
                size = 0;
                return false;
            }
            string[] arr = word.Split(" ");
            size = arr.Length;
            word = arr[0];
            return true;
        }
    }
}
