using UnityEngine;

public class RotationCamera : MonoBehaviour
{
    private float speedRotation = 50f;
    void Start()
    {
        
    }

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        transform.Rotate(Vector3.up * horizontalInput * speedRotation * Time.deltaTime);
    }
}
