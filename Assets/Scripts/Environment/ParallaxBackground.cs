using UnityEngine;

/// <summary>
/// Classic 2D parallax: each layer follows the camera at a fraction of
/// its movement, which creates depth between background and gameplay.
/// </summary>
public class ParallaxBackground : MonoBehaviour
{
    public Transform[] layers;
    public float[] factors = { 0.3f, 0.6f };

    private Vector3 camStart;
    private Vector3[] layerStart;
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
        if (cam == null) return;
        camStart = cam.transform.position;
        if (layers == null) return;
        layerStart = new Vector3[layers.Length];
        for (int i = 0; i < layers.Length; i++)
            if (layers[i] != null) layerStart[i] = layers[i].position;
    }

    private void LateUpdate()
    {
        if (cam == null || layers == null) return;
        Vector3 delta = cam.transform.position - camStart;
        for (int i = 0; i < layers.Length; i++)
        {
            if (layers[i] == null) continue;
            float f = i < factors.Length ? factors[i] : 0.5f;
            Vector3 p = layerStart[i];
            p.x += delta.x * f;
            p.y += delta.y * f;
            layers[i].position = p;
        }
    }
}
