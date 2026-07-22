using System;

public class Program
{
    static void Main(string[] args)
    {
        // This project is here for you to use as a "Sandbox" to play around
        // with any code or ideas you have that do not directly apply to
        // one of your projects.

        // Console.Write("What is your favorite color? ");
        // string color = Console.ReadLine();
        // Console.WriteLine($"Your favorite color is {color}.");
        // int x = 1;
        // int y = 4;
        // if (x > y)
        // {
        //     Console.WriteLine("greater");
        // }
        // else
        // {
        //     Console.WriteLine("less than");
        // }
        // Console.Write("What is your first name? ");
        // string first = Console.ReadLine();
        // Console.Write("What is your last name? ");
        // string last = Console.ReadLine();
        // Console.WriteLine($"Your name is {last}, {first} {last}.");

        // Console.Write("Enter your name: ");
        // string name = Console.ReadLine();
        // if (!(name == "Peter" || name == "James" || name == "John"))
        // {
        //     Console.WriteLine("This is a not one of those three");
        // }

        // Console.Write("What is your favorite number? ");
        // string userInput = Console.ReadLine();
        // int number = int.Parse(userInput);

        // Console.WriteLine(number * 45);

        // int number = 42;
        // string textVersion = number.ToString();
        // int number2 = 19;
        // Console.WriteLine(number2 + textVersion);



        var letters = new[] { 'A', 'A', 'B', 'G', 'C', 'G', 'G', 'D', 'B' };
        var summaryTable = new Dictionary<char, int>();

        foreach (var letter in letters)
        {
            // If the letter is not in our summary table yet, add it
            if (!summaryTable.ContainsKey(letter))
            {
                // The key is the letter since we want to summarize how
                // many letters we have.  Since it the first time we 
                // have seen this letter, we will set the value to 1.
                summaryTable[letter] = 1;
            }

            // If the letter is in the table, then update the value
            else
            {
                // We want to increase the value by 1 since we have 
                // already seen this letter before
                summaryTable[letter] += 1;
            }
        }

        Console.WriteLine(string.Join(", ", summaryTable));
        // [A, 2], [B, 2], [G, 3], [C, 1], [D, 1]

    }
}