using System;

namespace Baitap
{
    internal class bai_5
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a character: ");
            char ch = Convert.ToChar(Console.ReadLine());

            char c = Char.ToLower(ch);

            if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
            {
                Console.WriteLine("It is a vowel.");
            }
            else if (Char.IsDigit(ch))
            {
                Console.WriteLine("It is a digit.");
            }
            else
            {
                Console.WriteLine("It is another symbol.");
            }

            Console.ReadLine();
        }
    }
}
