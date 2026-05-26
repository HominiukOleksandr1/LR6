using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Random o = new Random();
        int N = 15;

        Console.WriteLine("Завдання 1:");
        List<int> list1 = new List<int>();
        for (int i = 0; i < N; i++) list1.Add(o.Next(-5, 6));
        Console.WriteLine("Початкова: " + string.Join(" ", list1));
        for (int i = list1.Count - 1; i >= 0; i--)
        {
            if (list1[i] % 3 == 0 || list1[i] % 5 == 0)
                list1.RemoveAt(i);
        }
        Console.WriteLine("Результат: " + string.Join(" ", list1));

        Console.WriteLine("\nЗавдання 2:");
        List<int> list2 = new List<int>();
        for (int i = 0; i < N; i++) list2.Add(o.Next(5, 51));
        int X = 25;
        Console.WriteLine($"Колекція (X={X}): " + string.Join(" ", list2));
        int targetIndex = -1;
        for (int i = 0; i < list2.Count; i++)
        {
            if (list2[i] > X) targetIndex = i;
        }
        if (targetIndex != -1) list2.Insert(targetIndex, -1);
        Console.WriteLine("Результат: " + string.Join(" ", list2));

        Console.WriteLine("\nЗавдання 3:");
        List<int> col1 = new List<int>();
        List<int> col2 = new List<int>();
        List<int> col3 = new List<int>();
        for (int i = 0; i < N; i++)
        {
            col1.Add(o.Next(1, 11));
            col2.Add(o.Next(1, 11));
            col3.Add(col1[i] * col2[i]);
        }
        Console.WriteLine("Колекція 1: " + string.Join(" ", col1));
        Console.WriteLine("Колекція 2: " + string.Join(" ", col2));
        Console.WriteLine("Результат:  " + string.Join(" ", col3));

        Console.ReadKey();
    }
}