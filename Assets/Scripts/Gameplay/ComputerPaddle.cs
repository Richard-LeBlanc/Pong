using UnityEngine;

public class ComputerPaddle : Paddle
{
    public Rigidbody2D ball;

    private void Update()
    {
        transform.position = new Vector2(rBody.position.x, Mathf.Clamp(rBody.position.y, -4.5f, 4.5f));
    }
    private void FixedUpdate()
    {

        if (this.ball.linearVelocity.x > 0.0f)
        {

            Vector2 targetPosition = new Vector2(rBody.position.x, ball.position.y);
            rBody.position = Vector2.MoveTowards(rBody.position, targetPosition, speed * Time.fixedDeltaTime);
        }
        else
        {
            // place paddle near the center of the screen when ball is moving away
            if (rBody.position.y > 0.2f)
            {
                rBody.AddForce(Vector2.down * speed);
            }
            else if (rBody.position.y < -0.2f)
            {
                rBody.AddForce(Vector2.up * speed);
            }
        }
    }
}
