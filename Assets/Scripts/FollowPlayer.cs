using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player; 
    public Vector3 offset = new Vector3(0, 10, -10); 

    void LateUpdate()
    {
        if (player != null)
        {
            // The camera moves with the car but does NOT rotate
            transform.position = player.transform.position + offset;
        }
    }
}