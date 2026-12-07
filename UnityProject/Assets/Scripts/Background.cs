using UnityEngine;

// Quản lý nền trời, cầu vồng và đồi núi parallax bám theo Camera
public class Background : MonoBehaviour
{
    public Transform cam;
    public Transform skyLayer;
    public Transform farHillsLayer;
    public Transform nearHillsLayer;

    [Range(0f, 1f)] public float skyParallax = 0.95f;
    [Range(0f, 1f)] public float farParallax = 0.7f;
    [Range(0f, 1f)] public float nearParallax = 0.45f;

    float startCamX;
    float skyStartX, farStartX, nearStartX;

    void Start()
    {
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
        if (cam == null) return;

        startCamX = cam.position.x;
        if (skyLayer != null) skyStartX = skyLayer.position.x;
        if (farHillsLayer != null) farStartX = farHillsLayer.position.x;
        if (nearHillsLayer != null) nearStartX = nearHillsLayer.position.x;
    }

    void LateUpdate()
    {
        if (cam == null) return;
        float dx = cam.position.x - startCamX;

        if (skyLayer != null)
        {
            var p = skyLayer.position;
            p.x = skyStartX + dx * skyParallax;
            skyLayer.position = p;
        }
        if (farHillsLayer != null)
        {
            var p = farHillsLayer.position;
            p.x = farStartX + dx * farParallax;
            farHillsLayer.position = p;
        }
        if (nearHillsLayer != null)
        {
            var p = nearHillsLayer.position;
            p.x = nearStartX + dx * nearParallax;
            nearHillsLayer.position = p;
        }
    }
}
