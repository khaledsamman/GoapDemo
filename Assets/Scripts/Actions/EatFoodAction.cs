using System.Collections;
using UnityEngine;

public class EatFoodAction : GoapAction
{
    private void Awake()
    {
        ActionName = "EatFood";
        Preconditions.Add("hasFood", true);
        Preconditions.Add("isHungry", true);
        Effects.Add("isHungry", false);
        Effects.Add("hasFood", false);
    }

    public override IEnumerator Execute(GoapAgent agent)
    {
        Debug.Log("Executing: EatFood");

        if (!agent.State.GetState("hasFood"))
        {
            Debug.Log("EatFood failed: agent has no food.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        agent.State.SetState("isHungry", false);
        agent.State.SetState("hasFood", false);

        agent.LastActionSucceeded = true;
        yield return new WaitForSeconds(0.3f);
    }
}