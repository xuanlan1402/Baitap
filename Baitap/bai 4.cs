using System;

namespace Baitap
{
    internal class bai_4
    {
        static void Main(string[] args)
        {
            Console.Write("Enter radius of the sphere: ");
            double r = Convert.ToDouble(Console.ReadLine());

            double surfaceArea = 4 * Math.PI * r * r;
            double volume = (4.0 / 3.0) * Math.PI * r * r * r;

            Console.WriteLine("\nSurface Area: " + surfaceArea);
            Console.WriteLine("Volume: " + volume);

            Console.ReadLine();
        }
    }
}
