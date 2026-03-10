using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GoapAction : MonoBehaviour
{
    public string ActionName;
    public int Cost = 1;

    public Dictionary<string, bool> Preconditions = new Dictionary<string, bool>();
    public Dictionary<string, bool> Effects = new Dictionary<string, bool>();

    public bool ArePreconditionsMet(WorldState state)
    {
        return state.MeetsConditions(Preconditions);
    }

    public abstract IEnumerator Execute(GoapAgent agent);
}