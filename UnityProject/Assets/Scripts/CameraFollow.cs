using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX = -8f, maxX = 68f;

    void LateUpdate()
    {
        if (target == null) return;
        var cam = GetComponent<Camera>();
        float hw = cam.orthographicSize * cam.aspect;
        float x = Mathf.Clamp(target.position.x, minX + hw, maxX - hw);
        transform.position = new Vector3(x, 0f, -10f);
    }
}
