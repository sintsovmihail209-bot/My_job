using System;
using System.IO.Pipes;

namespace ConsoleApp1
{
    class Program
    {
        public static void Main(string[] args)
        {
            ClassRoom A = new ClassRoom();
            A.ClassRoomPeople = new string[] { "Petr", "Mihail", "Katya"};
            
            GradesOfPersons PetrGrade  = new GradesOfPersons();
            GradesOfPersons MihailGrade = new GradesOfPersons();
            GradesOfPersons KatyaGrade = new GradesOfPersons();

            MihailGrade.RussianGrade = new[] { 2, 4, 5, 2, 5 };
            MihailGrade.EnglishGrade = new[] { 5, 4, 5, 2, 5 };
            MihailGrade.MathGrade = new[] { 5, 4, 5, 5, 5 };
            
            MihailGrade.RussianGrade = new[] { 5, 5, 5, 2, 5 };
            MihailGrade.EnglishGrade = new[] { 3, 3, 5, 2, 3 };
            MihailGrade.MathGrade = new[] { 5, 4, 3, 2, 5 };
            
            KatyaGrade.RussianGrade = new[] { 2, 2, 3, 2, 2 };
            KatyaGrade.EnglishGrade = new[] { 5, 2, 5, 2, 5 };
            KatyaGrade.MathGrade = new[] { 5, 6, 5, 2, 5 };
            
            Console.WriteLine("Здравствуйте! Вы на портале эл.дневника школы номер 7, пожалуйста, введите имя ученика:");
            string? userInput = Console.ReadLine();
            switch (userInput)
            {
                case "Petr":
                    Console.WriteLine("Вы вошли в аккаунт Петра, Пожалуйста выберите предмет: Русский, Математика, Англиский");
                    string userInput2 = Console.ReadLine();
                    if (userInput2 == "Русский")
                    {
                        List(PetrGrade.RussianGrade);
                    }

                    if (userInput2 == "Англиский")
                    {
                        List(PetrGrade.EnglishGrade);
                    }

                    if (userInput2 == "Математика")
                    {
                        List(PetrGrade.MathGrade);
                    }
                    else
                    {
                        Console.WriteLine("Нет такого предмета");
                    }
                    break;
                case "Mihail":
                    Console.WriteLine("Вы вошли в аккаунт Михаила, Пожалуйста выберите предмет:");
                    string userinput2 = Console.ReadLine();
                    if (userinput2 == "Русский")
                    {
                        List(MihailGrade.RussianGrade);
                    }

                    if (userinput2 == "Англиский")
                    {
                        List(MihailGrade.EnglishGrade);
                    }

                    if (userinput2 == "Математика")
                    {
                        List(MihailGrade.MathGrade);
                    }
                    else
                    {
                        Console.WriteLine("Нет такого предмета");
                    }
                    break;
                case "Katya":
                    Console.WriteLine("Вы вошли в аккаунт Кати, Пожалуйста выберите предмет:");
                    string userInput3 = Console.ReadLine();
                    if (userInput3 == "Русский")
                    {
                        List(KatyaGrade.RussianGrade);
                    }

                    if (userInput3 == "Англиский")
                    {
                        List(KatyaGrade.EnglishGrade);
                    }

                    if (userInput3 == "Математика")
                    {
                        List(KatyaGrade.MathGrade);
                    }
                    else
                    {
                        Console.WriteLine("Нет такого предмета");
                    }
                    break;
                default:
                    Console.WriteLine("Такого ученика не найдено");
                    break;
            }

        }

        public static void List(int[] numbers)
        {
            foreach (int element in numbers)
            {
                Console.Write(element);
            }
        }
    }
}