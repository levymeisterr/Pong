using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed;
    private Vector2 startingPosition;
    private GameManager gm;

    // Start is called before the first frame update
    void Start()
    {
        Bounce();
        startingPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Bounce ()
    {
        float x = Random.Range(0, 2) == 0 ? -1 : 1;
        float y = Random.Range(0, 2) == 0 ? -1 : 1;
    
        rb.velocity = new Vector2 (speed * x, speed * y);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player1Goal")
        {
            rb.velocity = Vector2.zero;
            transform.position = startingPosition;
            Bounce();
            GameManager.Instance.AddPlayerTwoScore();
        }
        if (collision.gameObject.name == "Player2Goal")
        {
            rb.velocity = Vector2.zero;
            transform.position = startingPosition;
            Bounce();
            GameManager.Instance.AddPlayerOneScore();
        }
    }


}
