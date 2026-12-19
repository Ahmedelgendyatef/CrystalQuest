using UnityEngine;

/// <summary>Constant rotation (saw blades, decorations).</summary>
public class Spinner : MonoBehaviour
{
    public float rotationSpeed = 180f;

    private void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }
}
