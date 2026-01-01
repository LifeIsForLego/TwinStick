using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody2D rb;
    Animator anim;
    public float speed;
    public float wait;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        rb.velocity = (transform.up * speed); //adds velocity to the bullet object
    }

    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "wall")
            Destroy(gameObject); //destroys the game obejct

        if(collision.gameObject.tag == "EnemyTag" || collision.gameObject.tag == "PlayerTag")//on collision with enemies and player
        {
            speed = 0;//stops object from moving
            anim.SetBool("HitPerson", true);//plays a blood splatter animation
            StartCoroutine("Delay", wait);
        }
    }

    IEnumerator Delay()//destroys object after animation has finished
    {
        yield return new WaitForSeconds(wait);
        Destroy(gameObject);
    }
}
