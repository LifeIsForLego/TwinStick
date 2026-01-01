using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedBarrel : MonoBehaviour
{
    public Camera cam;
    public GameObject explosion;

    bool placedObject = false;

    void Start()
    {
        cam = Camera.main;//sets the camera reference
    }

    void Update()
    {
        if(placedObject == false)
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);//gets the mouse position on screen
            transform.position = mousePos;//sets this object's position to the mouse position
        }

        bool lftMousePressed = Input.GetMouseButtonDown(0);  //Variable is set to true when the left mouse button is pressed
        if (lftMousePressed == true)
        {
            if (placedObject == false)//unpauses when barrel is first placed
                GameManager.instance.Unpause();
            placedObject = true;
        }


    }

    private void OnTriggerEnter2D(Collider2D collision) //Trigger when a collision is detected
    {
        if (collision.gameObject.tag == "BulletTag") //Checks if the colliding object has a specific tag
        {
            explode();
        }
    }


    void explode()
    {
        Instantiate(explosion, gameObject.transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
