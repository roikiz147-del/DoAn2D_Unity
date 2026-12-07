using System.Collections;
using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public Sprite[] portalFrames;
    public float portalFps = 10f;
    public SpriteRenderer portalSr;
    public SpriteRenderer sparkleSr;
    public Sprite[] sparkleFrames;

    bool triggered;

    void Awake()
    {
        if (portalSr == null) portalSr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (portalFrames != null && portalFrames.Length > 0 && portalSr != null)
            portalSr.sprite = portalFrames[(int)(Time.time * portalFps) % portalFrames.Length];
    }

    void OnTriggerEnter2D(Collider2D o)
    {
        if (triggered) return;
        var pc = o.GetComponent<PlayerController>();
        if (pc == null) return;

        triggered = true;
        StartCoroutine(PlayEndingSequence(pc));
    }

    IEnumerator PlayEndingSequence(PlayerController pc)
    {
        // Khóa điều khiển nhân vật và hút nhẹ vào tâm cổng
        pc.enabled = false;
        var rb = pc.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.SetVel(Vector2.zero);
            rb.bodyType = RigidbodyType2D.Kinematic;
        }

        AudioManager.Win();

        Vector3 startPos = pc.transform.position;
        Vector3 endPos = transform.position;
        Vector3 startScale = pc.transform.localScale;
        float duration = 0.85f;
        float elapsed = 0f;

        if (sparkleSr != null) sparkleSr.enabled = true;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            pc.transform.position = Vector3.Lerp(startPos, endPos, t);
            pc.transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            if (sparkleSr != null && sparkleFrames != null && sparkleFrames.Length > 0)
            {
                int idx = Mathf.Min(sparkleFrames.Length - 1, (int)(t * sparkleFrames.Length));
                sparkleSr.sprite = sparkleFrames[idx];
            }
            elapsed += Time.deltaTime;
            yield return null;
        }

        pc.transform.localScale = Vector3.zero;
        if (sparkleSr != null) sparkleSr.enabled = false;
        if (GameManager.I != null) GameManager.I.Win();
    }
}
