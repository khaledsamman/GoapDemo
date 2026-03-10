using System.Collections.Generic;

public class WorldState
{
    private Dictionary<string, bool> states = new Dictionary<string, bool>();

    public void SetState(string key, bool value)
    {
        states[key] = value;
    }

    public bool GetState(string key)
    {
        return states.ContainsKey(key) && states[key];
    }

    public Dictionary<string, bool> GetAllStates()
    {
        return new Dictionary<string, bool>(states);
    }

    public WorldState Clone()
    {
        WorldState clone = new WorldState();

        foreach (var pair in states)
        {
            clone.SetState(pair.Key, pair.Value);
        }

        return clone;
    }

    public bool MeetsConditions(Dictionary<string, bool> conditions)
    {
        foreach (var condition in conditions)
        {
            if (!states.ContainsKey(condition.Key) || states[condition.Key] != condition.Value)
                return false;
        }

        return true;
    }

    public void ApplyEffects(Dictionary<string, bool> effects)
    {
        foreach (var effect in effects)
        {
            states[effect.Key] = effect.Value;
        }
    }
}