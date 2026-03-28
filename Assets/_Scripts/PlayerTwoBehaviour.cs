using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTwoBehaviour : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector2 speed = new Vector2(0.0f, 3.0f);

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        PlayerMovement();
    }
    void PlayerMovement()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            rb.MovePosition(rb.position + speed * Time.fixedDeltaTime); 
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            rb.MovePosition(rb.position - speed * Time.fixedDeltaTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Border"))
        {
            Debug.Log("STOP");
        }
    }
}
