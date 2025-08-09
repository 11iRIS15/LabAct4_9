using System;
using System.Collections.Generic;
using System.Globalization;

class Activity9
{
    static void Main()
    {
        List<string> names = new List<string>();
        Console.WriteLine("Enter 6 full names:");

        for (int i = 0; i < 6; i++)
        {
            string input = Console.ReadLine();
            string[] words = input.Split(' ');
            for (int j = 0; j < words.Length; j++)
            {
                if (words[j].Length > 0)
                    words[j] = char.ToUpper(words[j][0]) + words[j].Substring(1).ToLower();
            }
            names.Add(string.Join(" ", words));
        }

        Console.WriteLine("\nFormatted Names:");
        foreach (string name in names)
            Console.WriteLine(name);
    }
}
