using UnityEngine;

public class GoalZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D o)
    {
        if (o.GetComponent<PlayerController>() != null) GameManager.I.Win();
    }
}
