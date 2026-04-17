using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPaddle : Paddle
{
    private Vector2 moveInput;

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void Update()
    {
        transform.position = new Vector2(rBody.position.x, Mathf.Clamp(rBody.position.y, -4.5f, 4.5f));
    }

    private void FixedUpdate()
    {

        if (moveInput.y != 0)
        {
            rBody.AddForce(moveInput * speed);
        }
    }
}
