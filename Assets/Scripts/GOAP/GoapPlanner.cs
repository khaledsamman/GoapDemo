using System.Collections.Generic;
using System.Linq;

public class GoapPlanner
{
    public Queue<GoapAction> Plan(WorldState startState, GoapGoal goal, List<GoapAction> actions)
    {
        List<GoapAction> plan = new List<GoapAction>();
        WorldState currentState = startState.Clone();

        int safety = 20;

        while (!currentState.MeetsConditions(goal.DesiredStates) && safety > 0)
        {
            GoapAction nextAction = actions
                .Where(a => a.ArePreconditionsMet(currentState))
                .Where(a => !EffectsAlreadySatisfied(a, currentState))
                .OrderBy(a => a.Cost)
                .FirstOrDefault();

            if (nextAction == null)
                return null;

            plan.Add(nextAction);
            currentState.ApplyEffects(nextAction.Effects);
            safety--;
        }

        if (!currentState.MeetsConditions(goal.DesiredStates))
            return null;

        return new Queue<GoapAction>(plan);
    }

    private bool EffectsAlreadySatisfied(GoapAction action, WorldState state)
    {
        foreach (var effect in action.Effects)
        {
            if (state.GetState(effect.Key) != effect.Value)
                return false;
        }

        return true;
    }
}