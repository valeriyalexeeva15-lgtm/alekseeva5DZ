namespace alekseeva5DZ
{
    internal class Program
    {
        static int[] ReverseArray(int[] array)
        {
            int[] reversed = new int[array.Length];
            for (int i = 0; i < array.Length; i++)
                reversed[i] = array[array.Length - 1 - i];
            return reversed;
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
            int[] nums = { 1, 2, 3, 4, 5 };
            int[] reversed = ReverseArray(nums);
            Console.WriteLine(string.Join(", ", reversed));



        }
    }
}

        
    

