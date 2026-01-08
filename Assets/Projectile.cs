using UnityEngine;

public class Projectile : MonoBehaviour
{
    float speed = 7;


    // Update is called once per frame
    void FixedUpdate()
    {
        transform.position += Vector3.right * speed * Time.fixedDeltaTime;
    }
}
