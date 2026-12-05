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
        while(choice != "6")
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine(" 1. Create New Goal");
            Console.WriteLine(" 2. List Goals");
            Console.WriteLine(" 3. Save Goals");
            Console.WriteLine(" 4. Load Goals");
            Console.WriteLine(" 5. Record Event");
            Console.WriteLine(" 6. Quit");
            Console.WriteLine("Select a choice from the menu: ");
            choice = Console.ReadLine();

            Console.WriteLine();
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
                Console.WriteLine("Keep up the Eternal Quest! Goodbye.");
                break;
                default:
                Console.WriteLine("Invalid option. Please enter a number from 1 to 6.");
                break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string title = GetRankTitle(level);
        Console.WriteLine("=====================================================");
        Console.WriteLine($"You have {_score} points | Level {level}: {title}");
        Console.WriteLine("=====================================================");
    }

    private int GetLevel()
    {
        if(_score < 0)
        {
            return 1;
        }
        return (_score / 1000) + 1;
    }

    private string GetRankTitle(int level)
    {
        return level switch
        {
            1 => "Novice Seeker",
            2 => "Diligent Apprentice",
            3 => "Disciplined Squire",
            4 => "Shadow Tracker",
            5 => "Iron-Willed Knigth",
            6 => "Celestial Ranger",
            7 => "Ninja Unicorn",
            _ => "Grand Eternal Champion",
        };
            
    }

    public void ListGoalNames()
    {
       Console.WriteLine("The goals are: ");
       for(int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($" {i+1}. {_goals[i].GetName()}");
        }
    }

    public void ListGoalDetails()
    {
        if(_goals.Count == 0)
        {
            Console.WriteLine("You currently have no goals. Create or load some first!");
            return;
        }

        Console.WriteLine("Your Goals:");
        for(int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($" {i+1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine(" 1. Simple Goal (One-time completion)");
        Console.WriteLine(" 2. Eternal Goal (Never-habit completion)");
        Console.WriteLine(" 3. Checklist Goal (Complete X times for a bonus)");
        Console.WriteLine(" 4. Negative Goal (Lose points for a bad habit)");
        Console.WriteLine(" 5. Progress Goal (Track units toward a large milestone");
        Console.WriteLine("Which type of goal would you like to create? ");
        string typeChoice = Console.ReadLine();

        Console.WriteLine("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.WriteLine("What is a short description of it? ");
        string description = Console.ReadLine();

        if(typeChoice == "4")
        {
            Console.WriteLine("How many points should be deducted when you slip up");
            int penalty = int.Parse(Console.ReadLine());
            _goals.Add(new NegativeGoal(name, description, penalty));
            return;
        }

        if(typeChoice == "5")
        {
            Console.WriteLine("What unit are you measuring (e.g, miles, pages, hours)? ");
            string unit = Console.ReadLine();
            Console.WriteLine($"How many {unit} is your total target? ");
            double targetUnits = double.Parse(Console.ReadLine());
            Console.WriteLine($"How many points do you earn per 1 {unit}? ");
            int pointsPerUnit = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the bonus for reaching 100% of the target? ");
            int milestoneBonus = int.Parse(Console.ReadLine());

            _goals.Add(new ProgressGoal(name, description, pointsPerUnit, targetUnits, unit, milestoneBonus));
            return;
        }

        Console.WriteLine("What is the amount of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        switch (typeChoice)
        {
            case "1":
            _goals.Add(new SimpleGoal(name, description, points));
            break;
            case "2":
            _goals.Add(new EternalGoal(name, description, points));
            break;
            case "3":
            Console.WriteLine("How many times does this goal need to be accomplished for a bonus? ");
            int target = int.Parse(Console.ReadLine());
            Console.WriteLine("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
            break;
            default:
            Console.WriteLine("Unknow goal type. Goal creation canceled.");
            break;
        }
    }

    public void RecordEvent()
    {
        if(_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record");
            return;
        }

        ListGoalNames();
        Console.WriteLine("Which Goal did you accomplish? ");
        if(!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > _goals.Count)
        {
            Console.WriteLine("Invalid selection");
            return;
        }

        int previousLevel = GetLevel();
        Goal selectedGoal = _goals[index - 1];
        int pointsChange = selectedGoal.RecordEvent();

        _score += pointsChange;
        int newLevel = GetLevel();

        if(pointsChange > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {pointsChange} points!");
        }

        if(newLevel > previousLevel)
        {
            Console.WriteLine($"***LEVEL UP! You are now level {newLevel}: {GetRankTitle(newLevel)}!***");
        }
        else if(newLevel < previousLevel)
        {
            Console.WriteLine($"---LEVEL DOWN! You dropped to level {newLevel}: {GetRankTitle(newLevel)}!---");
        }

    }

    public void SaveGoals()
    {
        Console.WriteLine("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using(StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach(Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals succesfully saved to {filename}.");
    }

    public void LoadGoals()
    {
        Console.WriteLine("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if(lines.Length == 0)
        {
            return;
        }

        _goals.Clear();
        _score = int.Parse(lines[0]);

        for(int i = 1; i < lines.Length; i++)
        {
            string[] typeAndData = lines[i].Split(':');
            string goalType = typeAndData[0];
            string[] data = typeAndData[1].Split('|');

            switch (goalType)
            {
                case "SimpleGoal":
                _goals.Add(new SimpleGoal(data[0], data[1], int.Parse(data[2]), bool.Parse(data[3])));
                break;
                case "EternalGoal":
                _goals.Add(new EternalGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[3])));
                break;
                case "ChecklistGoal":
                _goals.Add(new ChecklistGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[4]), int.Parse(data[3]), int.Parse(data[5])));
                break;
                case "NegativeGoal":
                _goals.Add(new NegativeGoal(data[0], data[1], int.Parse(data[2]), int.Parse(data[3])));
                break;
                case "ProgressGoal":
                _goals.Add(new ProgressGoal(data[0], data[1], int.Parse(data[2]), double.Parse(data[3]), data[4], int.Parse(data[5]), double.Parse(data[6])));
                break;
            }
        }
        Console.WriteLine($"Loaded {_goals.Count} goals and score of {_score} points.");
    }

}
    