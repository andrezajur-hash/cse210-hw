using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. Create New Goal");
            Console.WriteLine("2. List Goals");
            Console.WriteLine("3. Save Goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");
            Console.Write("Select a choice: ");

            choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    SaveGoals();
                    break;

                case "4":
                    LoadGoals();
                    break;

                case "5":
                    RecordEvent();
                    break;

                case "6":
                    Console.WriteLine("Keep working on your goals!");
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 100) + 1;

        Console.WriteLine();
        Console.WriteLine($"You have {_score} points.");
        Console.WriteLine($"Current level: {level}");
        Console.WriteLine();
    }

    public void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string type = Console.ReadLine();

        if (type != "1" && type != "2" && type != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        string name = ReadGoalText("What is the name of your goal? ");
        string description = ReadGoalText("What is a short description? ");
        int points = ReadPositiveNumber("How many points is it worth? ");

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else
        {
            int target = ReadPositiveNumber("How many times must it be accomplished? ");
            int bonus = ReadPositiveNumber("What is the bonus? ");

            _goals.Add(new ChecklistGoal(name, description,
                points, target, bonus));
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created.");
            return;
        }

        Console.WriteLine("The goals are:");
        ListGoalNames();

        int choice = ReadPositiveNumber("Which goal did you accomplish? ");

        if (choice > _goals.Count)
        {
            Console.WriteLine("Invalid goal.");
            return;
        }

        int earnedPoints = _goals[choice - 1].RecordEvent();

        _score += earnedPoints;

        Console.WriteLine($"You earned {earnedPoints} points!");
        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("Enter the filename: ");
        string filename = Console.ReadLine();

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals saved successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unable to save goals: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        Console.Write("Enter the filename: ");
        string filename = Console.ReadLine();

        try
        {
            string[] lines = File.ReadAllLines(filename);

            int savedScore = int.Parse(lines[0]);
            List<Goal> savedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(':', 2);

                string type = parts[0];
                string[] data = parts[1].Split(',');

                string name = data[0];
                string description = data[1];
                int points = int.Parse(data[2]);

                switch (type)
                {
                    case "SimpleGoal":
                        bool isComplete = bool.Parse(data[3]);

                        savedGoals.Add(new SimpleGoal(name,
                            description, points, isComplete));
                        break;

                    case "EternalGoal":
                        savedGoals.Add(new EternalGoal(name,
                            description, points));
                        break;

                    case "ChecklistGoal":
                        int target = int.Parse(data[3]);
                        int bonus = int.Parse(data[4]);
                        int amountCompleted = int.Parse(data[5]);

                        savedGoals.Add(new ChecklistGoal(name,
                            description, points, target,
                            bonus, amountCompleted));
                        break;

                    default:
                        throw new FormatException("Unknown goal type.");
                }
            }

            _score = savedScore;
            _goals = savedGoals;

            Console.WriteLine("Goals loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unable to load goals: {ex.Message}");
        }
    }

    private int ReadPositiveNumber(string prompt)
    {
        int number;

        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out number)
                && number > 0)
            {
                return number;
            }

            Console.WriteLine("Enter a positive integer.");
        }
    }

    private string ReadGoalText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string text = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(text)
                && !text.Contains(","))
            {
                return text;
            }

            Console.WriteLine("Enter text without commas.");
        }
    }
}
