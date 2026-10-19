using UnityEngine;

public class Driver : MonoBehaviour
{

    float moveSpeed = 0.1f

    float steerSpeed = -0.2f;

    float initSteer = -45;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.Rotate(0,0,-45);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(0,moveSpeed,0);
        transform.Rotate(0,0,steerSpeed);
    }
}