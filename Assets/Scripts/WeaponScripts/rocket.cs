using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rocket : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;

    public GameObject explosion;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.velocity = (transform.up * speed); //adds velocity to the bullet object
    }

    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "wall" || collision.gameObject.tag == "EnemyTag" || collision.gameObject.tag == "PlayerTag") //on any collision
            Explosion();
    }

    void Explosion()//destroys the game obejct after instantiating an explosion
    {
        Instantiate(explosion, gameObject.transform.position, explosion.transform.rotation);
        Destroy(gameObject);
    }

}
