using System.Collections;
using UnityEngine;

public class PickUpFoodAction : GoapAction
{
    private void Awake()
    {
        ActionName = "PickUpFood";
        Preconditions.Add("nearFood", true);
        Preconditions.Add("hasFood", false);
        Effects.Add("hasFood", true);
        Effects.Add("nearFood", false);
    }

    public override IEnumerator Execute(GoapAgent agent)
    {
        Debug.Log("Executing: PickUpFood");

        if (agent.foodTarget == null)
        {
            Debug.Log("PickUpFood failed: no food target.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        float distance = Vector3.Distance(agent.transform.position, agent.foodTarget.position);

        if (distance > 0.25f)
        {
            Debug.Log("PickUpFood failed: too far from food.");
            agent.LastActionSucceeded = false;
            yield break;
        }

        Destroy(agent.foodTarget.gameObject);
        agent.foodTarget = null;

        agent.State.SetState("hasFood", true);
        agent.State.SetState("nearFood", false);
        agent.State.SetState("foodAvailable", GameObject.FindGameObjectsWithTag("Food").Length > 0);

        agent.LastActionSucceeded = true;
        yield return new WaitForSeconds(0.3f);
    }
}