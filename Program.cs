using System;

class Program
{
    static void Main()
    {

        //int[] num = { 1, 2, 3, 4, 5 };
        //int[] num2 = new int[5] { 1, 2, 3, 4, 5 };

        //num[0] = 32;
        //Console.WriteLine(num[1]);
        //Console.WriteLine(num.Length);

        //List<string> people = new List<string> { "Danara" };
        //List<string> people2 = new List<string>();
        //Console.WriteLine(people.Count);

        //int[] numbers = { -1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, 45, 96, 4, 3, 5, 76, 6, 8, 59 };
        //int result = 0;
        //foreach (int number in numbers)
        //{
        //    if (number > 0)
        //        result++;
        //}
        //Console.WriteLine($"Число элементов больше нуля: {result}");

        //int[] numbers2 = { -1, -2, -3, 4, 5, -6, 0, 43, 56, -34, 12, 45, -102, 76, -45, 96, -4, -3, 5, 76, 6, 8, 2, 0, 5, -91 };
        //int n = numbers2.Length;
        //int k = n / 2;
        //int temp;
        //for (int i = 0; i < k; i++)
        //{
        //    temp = numbers2[i];
        //    numbers2[i] = numbers2[n - i - 1];
        //    numbers2[n - i - 1] = temp;
        //}

        //foreach (int i in numbers2)
        //{
        //    Console.Write($"{i}/t");
        //}
        //Console.WriteLine();

        //int[] nums = { 54, 7, -41, 2, 4, 2, 89, 33, -5, 12 };

        //for (int i = 0; i < nums.Length - 1; i++)
        //{
        //    for (int j = i + 1; j < nums.Length; j++)
        //    {
        //        if (nums[i] > nums[j])
        //        {
        //            temp = nums[i];
        //            nums[i] = nums[j];
        //            nums[j] = temp;
        //        }
        //    }
        //}

        //Задание 1

        //string[] s = { "sword", "shield", "potion", "sword", "potion", "potion" };

        //Console.WriteLine("Созданный массив предметов:");
        //foreach (string n in s)
        //{
        //    Console.WriteLine(n);
        //}

        //Задание 2

        //int[] ochki = { 10, 20, 15, 30, 25 };
        //int k = 0;

        //foreach (int och in ochki)
        //{
        //    k += och;
        //}
        //Console.WriteLine($"Общее количество очков: {k}");

        //Задание 3

        //int[] num = { 1, 3, 7, 2, 5 };
        //int max = num[0];
        //for (int i = 1; i < num.Length; i++)
        //{
        //    if (num[i] > max)
        //    {
        //        max = num[i];
        //    }
        //}
        //Console.WriteLine($"Максимальный элемент: {max}");

        //Задание 4

        //int[] nums = { 1, 2, 3, 4, 5 };
        //int c = 0;
        //int k = 0;
        //foreach (int num in nums)
        //{
        //    if (num % 2 == 0)
        //    {
        //        c++;
        //    }
        //    else
        //    {
        //        k++;
        //    }
        //}
        //Console.WriteLine($"Четных чисел: {c}, нечетных чисел: {k}");

        //Задание 5

        //int[] time = { 120, 95, 110, 105, 100 };
        //int times = time[0];

        //for (int i = 1; i < time.Length; i++)
        //{
        //    if (time[i] < times)
        //    {
        //        times = time[i];
        //    }
        //}
        //Console.WriteLine($"Самое быстрое время: {times} секунд");

        //Задание 6

        //string[] results = { "win", "loss", "win", "win", "loss" };
        //int wins = 0;
        //int loss = 0;
        //foreach (string result in results)
        //{
        //    if (result.ToLower() == "win")
        //    {
        //        wins++;
        //    }
        //    else if (result.ToLower() == "loss")
        //    {
        //        loss++;
        //    }
        //}
        //Console.WriteLine($"{wins} побед и {loss} поражений");

        //Задание 7

        //int[] ochki = { 15, 20, 25, 30, 10 };
        //int k = 0;

        //foreach (int ochk in ochki)
        //{
        //    k += ochk;
        //}
        //double sr = (double)k / ochki.Length;
        //Console.WriteLine($"Среднее количество очков: {sr}");

        //Задание 8

        //string[] inventory = { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
        //for (int i = 0; i < inventory.Length; i++)
        //{
        //    if (inventory[i] == "Ласточка")
        //    {
        //        inventory[i] = "Кошка";
        //    }
        //}
        //Console.WriteLine("Обновленный инвентарь:");
        //foreach (string item in inventory)
        //{
        //    Console.WriteLine(item);
        //}

        //Задание 9

        //string[] companions = { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
        //string[] role = { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };

        //Console.WriteLine("Распределение ролей:");
        //for (int i = 0; i < companions.Length; i++)
        //{
        //    Console.WriteLine($"{role[i]}: {companions[i]}");
        //}
    }
}