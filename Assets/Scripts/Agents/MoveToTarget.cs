using System.Collections;
using UnityEngine;

public class MoveToTarget : MonoBehaviour
{
    public IEnumerator MoveTowards(Transform target, float speed)
    {
        while (target != null && Vector3.Distance(transform.position, target.position) > 0.1f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target.position,
                speed * Time.deltaTime
            );

            yield return null;
        }
    }
}