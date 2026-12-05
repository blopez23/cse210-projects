using System;

public class NegativeGoal : Goal
{
    private int _slipCount;

    public NegativeGoal(string name, string description, int penaltyPoints, int slipCount = 0) : base(name, description, Math.Abs(penaltyPoints))
    {
        _slipCount = slipCount;

    }

    public override int RecordEvent()
    {
        _slipCount++;
        Console.WriteLine($"Ouch! You lost {GetPoints()} points for slipping up on '{GetName()}'.");
        return -GetPoints();
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[!] {GetName()} ({GetDescription()}) -- Penalty: -{GetPoints()}pts | Slip-ups: {_slipCount}";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{GetName()}|{GetDescription()}|{GetPoints()}|{_slipCount}";
    }

}