using System;

namespace ConsoleApp2
{
    class Program
    {
        public static void Main()
        {
            Console.WriteLine("Hello, bro)");
            Console.WriteLine("I want to show you my homework");
            Console.WriteLine("Please, choose a number of my task(1, 3 or 7)");
            var correctParse = int.TryParse(Console.ReadLine(), out var result);
            if (correctParse == false)
            {
                Console.WriteLine("It is not number");
                return;
            }
            switch (result)
            {
                case 1:
                    Task1();
                    break;
                case 3:
                    Task3();
                    break;
                case 7:
                    Task7();
                    break;
                default:
                    Console.WriteLine("It is wrong number");
                    break;
            }
            
        }

        public static void Task1()
        {
            for (int i = 10; i <= 20; i++)
            {
                Console.WriteLine(Math.Pow(i, 2));
            }
        }

        public static void Task3()
        {
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }
            Console.WriteLine(sum);
        }

        public static void Task7()
        {
            const int curd100Grams = 12;
            for (int i = 1; i <= 9; i++ )
            {
                int price = i * curd100Grams;
                Console.WriteLine($"{i * 100} грамм за {price}");
            }
        }
    }
}
