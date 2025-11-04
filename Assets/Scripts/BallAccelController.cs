using UnityEngine;

public class BallAccelController : MonoBehaviour
{
    public float speed = 30f;
    public float Deadzone = 0.012f;
    public bool autoCalibrateOnStart = true;
    Rigidbody rb;
    Vector2 calib; /* eixo X e Y */
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (autoCalibrateOnStart) calib = ReadTiltXY();
    }
    Vector2 ReadTiltXY()
    {
        Vector2 acceleration = Input.acceleration;
        return new Vector2(acceleration.x, acceleration.y);
    }
    public void CalibrateNow() => calib = ReadTiltXY();
   
    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 Tilt = ReadTiltXY() - calib;

        if (Tilt.magnitude < Deadzone) 
        {
         Tilt = Vector2.zero;   
        }

        Vector3 force = new Vector3(Tilt.x, 0f , Tilt.y) * speed;
        rb.AddForce(force, ForceMode.Acceleration);
    }
}
