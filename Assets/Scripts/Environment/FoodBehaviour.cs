using UnityEngine;
using UnityEngine.InputSystem;

public class FoodBehaviour : MonoBehaviour
{
    public GoapAgent agent;

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit) && hit.transform == transform)
            {
                Debug.Log("CLICKED FOOD: " + gameObject.name);

                Destroy(gameObject);

                if (agent != null && agent.State != null)
                {
                    agent.State.SetState("nearFood", false);
                    agent.FindClosestFood();
                    agent.Replan();
                }
            }
        }
    }
}