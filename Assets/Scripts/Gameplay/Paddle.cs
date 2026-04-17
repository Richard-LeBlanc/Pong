using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 10f;
    protected Rigidbody2D rBody;


    private void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
    }


}
