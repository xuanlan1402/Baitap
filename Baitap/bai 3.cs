using System;

namespace Baitap
{
    internal class bai_3
    {
        static void Main(string[] args)
        {
            Console.Write("Enter distance (in kilometers): ");
            double distance = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter time - hours: ");
            int hours = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter time - minutes: ");
            int minutes = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter time - seconds: ");
            int seconds = Convert.ToInt32(Console.ReadLine());

            // Đổi toàn bộ thời gian sang giờ
            double timeInHours = hours + (minutes / 60.0) + (seconds / 3600.0);

            // Tính tốc độ
            double speedKmH = distance / timeInHours;
            double speedMilesH = speedKmH * 0.621371;

            Console.WriteLine("\nSpeed in km/h: " + speedKmH);
            Console.WriteLine("Speed in miles/h: " + speedMilesH);

            Console.ReadLine();
        }
    }
}
