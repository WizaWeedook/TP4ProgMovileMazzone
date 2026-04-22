using UnityEngine;

public class PaddleController : MonoBehaviour
{
    public float speed = 10f;
    public float limit = 2.5f;

    void Update()
    {
        float tilt = Input.acceleration.x;

        Vector3 movement = new Vector3(tilt, 0, 0);
        transform.Translate(movement * speed * Time.deltaTime);

        // Limitar movimiento
        float clampedX = Mathf.Clamp(transform.position.x, -limit, limit);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
}