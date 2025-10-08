namespace alekseeva5DZ
{
    internal class Program
    {
        static string GeneratePassword(int length)
        {
            string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZабвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ0123456789";
            Random random = new Random();
            string password = "";

            for (int i = 0; i < length; i++)
                password += chars[random.Next(chars.Length)];

            return password;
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
            //7
            //Console.WriteLine(CountVowels("soul"));
            //8
            Console.WriteLine(GeneratePassword(12));

        }
    }
}

        
    

