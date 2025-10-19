namespace App6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите строку: ");
            string str = Console.ReadLine();
            if(string.IsNullOrEmpty(str))
            {
                Console.WriteLine("Ошибка, строка пустая или null.");
                return;
            }
            Console.Write("Введите индекс: ");
            if(!int.TryParse(Console.ReadLine(), out int index) || index < 0 || index >= str.Length)
            {
                Console.WriteLine("Ошибка ввода.");
                return;
            }
            Console.Write("Введите длину подстроки: ");
            if(!int.TryParse(Console.ReadLine(),out int subStr) || index + subStr > str.Length)
            {
                Console.WriteLine("Ошибка диапазона.");
                return;
            }
            GetSubstringAndUpdateIndex(str, ref index, subStr, out string strOut);
            Console.WriteLine("Извлеченная подстрока: "+strOut);
            Console.WriteLine("Новый начальный индекс: "+index);
        }
        static bool GetSubstringAndUpdateIndex(string strInput, ref int index, int length, out string strOut)
        {
            strOut = strInput.Substring(index, length);
            index += length;
            return true;
        }
    }
}
