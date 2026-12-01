using System.Net.WebSockets;

internal class Program
{
    static void Main(string[] args)
    {
        int z = 0;
        Console.WriteLine("Лабораторная работа #6 Бужлаков Арсений 6102-020302D");
        do
        {
            Console.WriteLine("Выберите желаемую программу: ");
            Console.WriteLine("1.Поиск и замена в строке");
            Console.WriteLine("2.Выход из программы");
            Console.Write("Введите число (1,2): ");
            int select = Convert.ToInt32(Console.ReadLine());
            switch (select)
            {
                case 1:
                    {
                        int q = 0;
                        do
                        {
                            Console.WriteLine("Выберете желаемое действие: ");
                            Console.WriteLine("1.Подсчет числа букв в строке");
                            Console.WriteLine("2.Подсчет средней длины слова в строке");
                            Console.WriteLine("3.Замена всех вхождений слова новым словом");
                            Console.WriteLine("4.Посдчет количество вхождений подстроки");
                            Console.WriteLine("5.Проверка на палиндром");
                            Console.WriteLine("6.Проверка строки на дату");
                            int select1 = Convert.ToInt32(Console.ReadLine());
                            switch (select1)
                            {
                                case 1:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        Console.WriteLine($"Кол-во букв в строке: {StringClass.CountLetters(req)}");
                                        q = 1;
                                        break;
                                    }
                                case 2:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        Console.WriteLine($"Средняя длина слова: {StringClass.AverageWordLength(req)}");
                                        q = 1;
                                        break;
                                    }
                                case 3:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        Console.WriteLine("Введите слово, которое хотите заменить: ");
                                        string oldWord = Console.ReadLine();
                                        Console.WriteLine("Введите новое слово: ");
                                        string newWord = Console.ReadLine();
                                        Console.WriteLine($"Строка после замены: {StringClass.ReplaceWord(req, oldWord, newWord)}");
                                        q = 1;
                                        break;
                                    }
                                case 4:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        Console.WriteLine("Введите подстроку, которую хотите найти: ");
                                        string value = Console.ReadLine();
                                        Console.WriteLine($"Кол-во вхождений подстроки: {StringClass.CountSubString(req, value)}");
                                        q = 1;
                                        break;
                                    }
                                case 5:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        if (StringClass.Palindrome(req))
                                        {
                                            Console.WriteLine("Строка является палиндромом");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Строка не является палиндромом");
                                        }
                                        q = 1;
                                        break;
                                    }
                                case 6:
                                    {
                                        Console.WriteLine("Введите строку: ");
                                        string req = Console.ReadLine();
                                        if (StringClass.IsDate(req))
                                        {
                                            Console.WriteLine("Строка является датой");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Строка не является датой");
                                        }
                                        q = 1;
                                        break;
                                    }
                                default:
                                    {
                                        Console.WriteLine("Ошибка ввода");
                                        break;
                                    }
                            }
                        } while (q != 1);
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Выполнен выход из программы");
                        z = z + 1;
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Ошибка ввода");
                        break;
                    }
            }
        } while (z != 1);
    }
}