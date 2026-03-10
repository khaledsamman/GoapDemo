using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoapAgent : MonoBehaviour
{
    public WorldState State { get; private set; }
    public Transform foodTarget;

    private GoapGoal currentGoal;
    private List<GoapAction> actions = new List<GoapAction>();
    private Queue<GoapAction> currentPlan;
    private GoapPlanner planner;
    public bool LastActionSucceeded { get; set; }

    private void Start()
    {
        State = new WorldState();
        planner = new GoapPlanner();

        State.SetState("isHungry", true);
        State.SetState("nearFood", false);
        State.SetState("hasFood", false);
        FindClosestFood();

        currentGoal = new GoapGoal("SatisfyHunger", new Dictionary<string, bool>
        {
            { "isHungry", false }
        });

        actions.AddRange(GetComponents<GoapAction>());

        CreatePlan();
        StartCoroutine(ExecutePlan());
    }

    private void CreatePlan()
    {
        currentPlan = planner.Plan(State, currentGoal, actions);

        if (currentPlan == null)
        {
            Debug.Log("No valid plan found.");
            return;
        }

        Debug.Log("Plan created:");
        foreach (var action in currentPlan)
        {
            Debug.Log("- " + action.ActionName);
        }
    }

 private IEnumerator ExecutePlan()
{
    if (currentPlan == null)
        yield break;

    while (currentPlan.Count > 0)
    {
        GoapAction action = currentPlan.Dequeue();
        Debug.Log("Current action: " + action.ActionName);

        LastActionSucceeded = false;
        yield return StartCoroutine(action.Execute(this));

        if (!LastActionSucceeded)
        {
            Debug.Log("Action failed. Replanning...");
            Replan();
            yield break;
        }
    }

    Debug.Log("Goal reached: " + currentGoal.Name);
}
    private void Update()
{
    if (currentPlan == null || currentPlan.Count == 0)
    {
        if (State.GetState("isHungry"))
        {
            Debug.Log("Replanning...");
            CreatePlan();
            StartCoroutine(ExecutePlan());
        }
    }
}
public bool FindClosestFood()
{
    GameObject[] foods = GameObject.FindGameObjectsWithTag("Food");

    if (foods.Length == 0)
    {
        foodTarget = null;
        State.SetState("foodAvailable", false);
        return false;
    }

    GameObject closest = null;
    float closestDistance = Mathf.Infinity;

    foreach (GameObject food in foods)
    {
        float distance = Vector3.Distance(transform.position, food.transform.position);

        if (distance < closestDistance)
        {
            closestDistance = distance;
            closest = food;
        }
    }

    foodTarget = closest.transform;
    State.SetState("foodAvailable", true);
    return true;
}
public void Replan()
{
    StopAllCoroutines();

    State.SetState("nearFood", false);
    FindClosestFood();
    CreatePlan();
    StartCoroutine(ExecutePlan());
}
}