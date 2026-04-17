using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 10.0f;
    private Rigidbody2D rBody;

    private void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        ResetPosition();
        Launch();
    }

    public void Launch()
    {
        float xVelocity = Random.value < 0.5f ? -1.0f : 1.0f;
        float yVelocity = Random.value < 0.5f ? Random.Range(-1.0f, -0.25f) :
                                          Random.Range(0.25f, 1.0f);
        rBody.AddForce(new Vector2(xVelocity, yVelocity) * speed);
    }

    public void AddForce(Vector2 force)
    {
        rBody.AddForce(force);
    }

    public void ResetPosition()
    {
        rBody.position = Vector2.zero;
        rBody.linearVelocity = Vector2.zero;
        
    }
}
