using System;


public class ProgressGoal : Goal
{
    private double _currentProgress;
    private double _targetProgress;
    private string _unitName;
    private int _completionBonus;

    public ProgressGoal(string name, string description, int pointPerUnit, double targetProgress, string unitName, int completionBonus, double currentProgress = 0) : base(name, description, pointPerUnit)
    {
        _targetProgress = targetProgress;
        _unitName = unitName;
        _completionBonus = completionBonus;
        _currentProgress = currentProgress;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("You have already reached 100% of this goal!");
            return 0;
        }
        
        Console.WriteLine($"How many {_unitName} did you complete today? ");
        if(!double.TryParse(Console.ReadLine(), out double progressAdded) || progressAdded <= 0)
        {
            Console.WriteLine("Invalid amount entered. No progress recorded");
            return 0;
        }

        _currentProgress += progressAdded;
        int earned = (int)Math.Round(progressAdded * GetPoints());

        if(_currentProgress >= _targetProgress)
        {
            _currentProgress = _targetProgress;
            earned += _completionBonus;
            Console.WriteLine($"***MILESTONE ACHIEVED! You earned a {_completionBonus}-point completion bonus!***");
        }
        return earned;
    }
        
        public override bool IsComplete()
    {
        if(_currentProgress >= _targetProgress)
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
        double percent = Math.Min(100.0, (_currentProgress / _targetProgress)*100.0);
        return $"{statusSymbol} {GetName()} ({GetDescription()}) -- Progress: {_currentProgress}/{_targetProgress} {_unitName} ({percent:F1}%)";
    }

    public override string GetStringRepresentation()
    {
        return $"ProgressGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_targetProgress}|{_unitName}|{_completionBonus}|{_currentProgress}";
    }
}