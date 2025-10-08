namespace alekseeva5DZ
{
    internal class Program
    {
        static int FindMax(int[] numbers)
        {
            int max = numbers[0];
            foreach (int n in numbers) 
                if (n > max) max = n;
            return max;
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
            int[] nums = { 1, 5, 3, 9, 2 };
            Console.WriteLine(FindMax(nums));
        }
    }
}

        
    

