using System.Collections.Generic;

public class GoapGoal
{
    public string Name;
    public Dictionary<string, bool> DesiredStates;

    public GoapGoal(string name, Dictionary<string, bool> desiredStates)
    {
        Name = name;
        DesiredStates = desiredStates;
    }
}