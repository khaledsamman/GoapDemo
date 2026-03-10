using System.Collections;
using UnityEngine;

public class FindFoodAction : GoapAction
{
    private void Awake()
    {
        ActionName = "FindFood";
        Preconditions.Add("foodAvailable", true);
        Preconditions.Add("nearFood", false);
        Preconditions.Add("hasFood", false);
        Effects.Add("nearFood", true);
    }

    public override IEnumerator Execute(GoapAgent agent)
    {
        Debug.Log("Executing: FindFood");

        if (!agent.FindClosestFood() || agent.foodTarget == null)
        {
            Debug.Log("FindFood failed: no food target found.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        MoveToTarget mover = agent.GetComponent<MoveToTarget>();

        if (mover == null)
        {
            Debug.LogError("MoveToTarget component missing on agent.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        yield return mover.MoveTowards(agent.foodTarget, 2f);

        if (agent.foodTarget == null)
        {
            Debug.Log("FindFood failed: target disappeared while moving.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        float distance = Vector3.Distance(agent.transform.position, agent.foodTarget.position);

        if (distance <= 0.2f)
        {
            agent.State.SetState("nearFood", true);
            agent.LastActionSucceeded = true;
        }
        else
        {
            Debug.Log("FindFood failed: not close enough to target.");
            agent.LastActionSucceeded = false;
        }
    }
}