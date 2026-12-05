

// I added colors to the program and made sure
// all prompts and questions are used before repeating.


using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathing = new BreathingActivity();
        ReflectingActivity reflecting = new ReflectingActivity();
        ListingActivity listing = new ListingActivity();

        string choice = "";

        while (choice != "4")
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("====================================");
            Console.WriteLine("          MINDFUL MOMENTS");
            Console.WriteLine("====================================");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");

            Console.ResetColor();

            Console.WriteLine();
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine();
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine();
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine();
            Console.WriteLine("  4. Quit");
            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Select a choice from the menu: ");
            Console.ResetColor();

            choice = Console.ReadLine();

            if (choice == "1")
            {
                breathing.Run();
            }
            else if (choice == "2")
            {
                reflecting.Run();
            }
            else if (choice == "3")
            {
                listing.Run();
            }
            else if (choice == "4")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option.");
                Thread.Sleep(2000);
            }
        }
    }
}