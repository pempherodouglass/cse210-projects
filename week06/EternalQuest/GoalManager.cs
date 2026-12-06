using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;
    private int _streak;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
        _streak = 0;
    }

    public void Start()
    {
        string choice = "";

        while (choice != "6")
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();

            if (choice == "1")
            {
                CreateGoal();
            }
            else if (choice == "2")
            {
                ListGoalDetails();
            }
            else if (choice == "3")
            {
                SaveGoals();
            }
            else if (choice == "4")
            {
                LoadGoals();
            }
            else if (choice == "5")
            {
                RecordEvent();
            }
            else if (choice == "6")
            {
                Console.WriteLine("Goodbye!");
            }
            else
            {
                Console.WriteLine("Invalid option. Please try again.");
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        string rank = "Apprentice";

        if (level >= 7)
        {
            rank = "Master";
        }
        else if (level >= 5)
        {
            rank = "Champion";
        }
        else if (level >= 3)
        {
            rank = "Adventurer";
        }

        Console.WriteLine($"You have {_score} points. | Level {level} ({rank}) | Current Streak: {_streak}");
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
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
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal");
        Console.Write("Which type of goal would you like to create? ");
        string type = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (type == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }
        else
        {
            Console.WriteLine("Invalid goal type.");
        }
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record yet.");
            return;
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < _goals.Count)
        {
            int oldLevel = (_score / 500) + 1;
            int pointsEarned = _goals[index].RecordEvent();

            if (pointsEarned > 0)
            {
                _score += pointsEarned;
                _streak++;
                Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");

                if (_streak % 3 == 0)
                {
                    _score += 25;
                    Console.WriteLine($"Streak Bonus! You completed 3 goals in a row and earned 25 extra points!");
                }

                Console.WriteLine($"You now have {_score} points.");
            }
            else if (pointsEarned < 0)
            {
                _score += pointsEarned;
                if (_score < 0)
                {
                    _score = 0;
                }
                _streak = 0;
                Console.WriteLine($"You lost {Math.Abs(pointsEarned)} points and your streak was reset.");
                Console.WriteLine($"You now have {_score} points.");
            }
            else
            {
                Console.WriteLine("This goal is already completed.");
            }

            int newLevel = (_score / 500) + 1;
            if (newLevel > oldLevel)
            {
                Console.WriteLine($"Level Up! You reached Level {newLevel}!");
            }
        }
        else
        {
            Console.WriteLine("Invalid goal number.");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine($"{_score},{_streak}");

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Goals saved.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals.Clear();

        string[] header = lines[0].Split(",");
        _score = int.Parse(header[0]);
        if (header.Length > 1)
        {
            _streak = int.Parse(header[1]);
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string goalType = parts[0];
            string[] details = parts[1].Split(",");

            if (goalType == "SimpleGoal")
            {
                string name = details[0];
                string desc = details[1];
                int points = int.Parse(details[2]);
                bool isComplete = bool.Parse(details[3]);

                _goals.Add(new SimpleGoal(name, desc, points, isComplete));
            }
            else if (goalType == "EternalGoal")
            {
                string name = details[0];
                string desc = details[1];
                int points = int.Parse(details[2]);

                _goals.Add(new EternalGoal(name, desc, points));
            }
            else if (goalType == "ChecklistGoal")
            {
                string name = details[0];
                string desc = details[1];
                int points = int.Parse(details[2]);
                int bonus = int.Parse(details[3]);
                int target = int.Parse(details[4]);
                int amountCompleted = int.Parse(details[5]);

                _goals.Add(new ChecklistGoal(name, desc, points, target, bonus, amountCompleted));
            }
            else if (goalType == "NegativeGoal")
            {
                string name = details[0];
                string desc = details[1];
                int points = int.Parse(details[2]);

                _goals.Add(new NegativeGoal(name, desc, points));
            }
        }

        Console.WriteLine("Goals loaded.");
    }
}
