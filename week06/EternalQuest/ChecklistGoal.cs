using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0) :  base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("This checklist goal is already complete!");
            return 0;
        }

        _amountCompleted++;
        int earnedPoints = GetPoints();

        if(_amountCompleted == _target)
        {
            earnedPoints += _bonus;
            Console.WriteLine($"***BONUS UNLOCKED! You earned an extra {_bonus} points!***");
        }

        return earnedPoints;
    }
    public override bool IsComplete()
    {
        if(_amountCompleted >= _target)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
        

    public override string GetDetailsString()
    {
        string statusSymbol = IsComplete() ? "[X]" : "[ ]";
        return $"{statusSymbol} {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_bonus}|{_target}|{_amountCompleted}";
    }
}