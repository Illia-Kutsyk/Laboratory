using System;

namespace MovieRentalService
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Movie Rental Service";
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Welcome to the Movie Rental Service ===");
            Console.ResetColor();

            string movie1 = "Dune 2";
            string movie2 = "Oppenheimer";
            string movie3 = "Avatar 2";
            string movie4 = "Barbie";
            string movie5 = "Joker";

            double price1 = 90.0;
            double price2 = 85.5;
            double price3 = 100.0;
            double price4 = 70.0;
            double price5 = 80.0;

            Console.WriteLine("\nAvailable movies for rent:");
            Console.WriteLine($"1. {movie1} — {price1} UAH/day");
            Console.WriteLine($"2. {movie2} — {price2} UAH/day");
            Console.WriteLine($"3. {movie3} — {price3} UAH/day");
            Console.WriteLine($"4. {movie4} — {price4} UAH/day");
            Console.WriteLine($"5. {movie5} — {price5} UAH/day");

            Console.Write($"\nDays for {movie1}: ");
            int days1 = Convert.ToInt32(Console.ReadLine());
            Console.Write($"Days for {movie2}: ");
            int days2 = Convert.ToInt32(Console.ReadLine());
            Console.Write($"Days for {movie3}: ");
            int days3 = Convert.ToInt32(Console.ReadLine());
            Console.Write($"Days for {movie4}: ");
            int days4 = Convert.ToInt32(Console.ReadLine());
            Console.Write($"Days for {movie5}: ");
            int days5 = Convert.ToInt32(Console.ReadLine());

            double cost1 = price1 * days1;
            double cost2 = price2 * days2;
            double cost3 = price3 * days3;
            double cost4 = price4 * days4;
            double cost5 = price5 * days5;

            double total = cost1 + cost2 + cost3 + cost4 + cost5;

            Random rnd = new Random();
            double discount = Math.Round(rnd.NextDouble() * 10, 1);
            double discountedTotal = total - total * discount / 100;

            Console.WriteLine($"\nDiscount: {discount}%");
            Console.WriteLine($"Total to pay: {Math.Round(discountedTotal, 2)} UAH");
        }
    }
}
