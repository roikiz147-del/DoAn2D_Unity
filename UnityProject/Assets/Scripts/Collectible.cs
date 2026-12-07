using UnityEngine;

// Xu (points = 10) hoặc quả thông (points = 5): chỉ tính một lần rồi biến mất
public class Collectible : MonoBehaviour
{
    public int points = 10;
    bool taken;

    void OnTriggerEnter2D(Collider2D o)
    {
        if (taken || o.GetComponent<PlayerController>() == null) return;
        taken = true;
        GameManager.I.AddScore(points);
        AudioManager.Coin();
        Destroy(gameObject);
    }
}
