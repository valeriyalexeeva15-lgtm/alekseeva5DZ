namespace alekseeva5DZ
{
    internal class Program
    {
        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i * i <= n; i++)
                if (n % i == 0) return false;
            return true;
        }
        static void PrintPrimesUpTo(int n)
        {
            for (int i = 2; i <= n; i++)
                if (IsPrime(i))
                    Console.Write(i + " ");
        }
        static void Main(string[] args)
        {
            //1 задание
            //1 вопрос 
            //Ничего
            //2 вопрос
            //void ShowWelcomeMessage()
            //3 вопрос
            //Метод вызовет ошибку компиляции
            //4 вопрос
            //void PrintNumber(int number)
            //5 вопрос
            //PrintMessage('Hello, World!')
            //2 задание
            //GreetUser("Лера");
            //3 задание
            //int result = AddNumbers(2,6);
            //Console.WriteLine(result);
            //4 задание
            //Console.WriteLine(IsEven(5)); 
            //Console.WriteLine(IsEven(2));
            //5 задание
            //int[] nums = { 1, 5, 3, 9, 2 };
            //Console.WriteLine(FindMax(nums));
            //6 задание
            //Console.WriteLine(ConvertCelsiusToFahrenheit(0));
            //Console.WriteLine(ConvertCelsiusToFahrenheit(100));
            //7 задание
            //Console.WriteLine(CountVowels("soul"));
            //8 задание
            //Console.WriteLine(GeneratePassword(12));
            //9 задание
            //Console.WriteLine(IsPalindrome("программист")); 
            //Console.WriteLine(IsPalindrome("казак"));
            //10
            //int[] nums = { 1, 2, 3, 4, 5 };
            //int[] reversed = ReverseArray(nums);
            //Console.WriteLine(string.Join(", ", reversed));
            //11
            //Console.WriteLine("1. Сложение");
            //Console.WriteLine("2. Вычитание");
            //Console.WriteLine("3. Умножение");
            //Console.WriteLine("4. Деление");
            //Console.Write("Выберите операцию: ");

            //int choice = int.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Введите первое число: ");
            //double num1 = double.Parse(Console.ReadLine() ?? "0");
            //Console.Write("Введите второе число: ");
            //double num2 = double.Parse(Console.ReadLine() ?? "0");

            //double result = 0;
            //switch (choice)
            //{
            //    case 1: result = Add(num1, num2); break;
            //    case 2: result = Subtract(num1, num2); break;
            //    case 3: result = Multiply(num1, num2); break;
            //    case 4: result = Divide(num1, num2); break;
            //    default:
            //        Console.WriteLine("Неверный выбор.");
            //        return;
            //}
            //Console.WriteLine($"Результат: {result}");
            //12 задание
            PrintPrimesUpTo(14);
        }
    }
}

        
    

