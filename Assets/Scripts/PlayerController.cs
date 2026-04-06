using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 20f;      // Your normal driving speed
    public float turnSpeed = 60f;   // Your turning speed
    
    [Range(0, 1)] 
    public float slowFactor = 0.5f; // 0.5 means it slows down by 50% when turning

    void Update()
    {
        // 1. Get the horizontal input (Left/Right)
        float turnInput = Input.GetAxis("Horizontal");

        // 2. Determine Speed
        // If turnInput is not 0, multiply speed by the slowFactor
        float currentSpeed = speed;
        if (turnInput != 0)
        {
            currentSpeed = speed * slowFactor; 
        }

        // 3. AUTO-PLAY: The car always moves forward at currentSpeed
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);

        // 4. Turn the car
        transform.Rotate(Vector3.up * turnInput * turnSpeed * Time.deltaTime);
    }
}