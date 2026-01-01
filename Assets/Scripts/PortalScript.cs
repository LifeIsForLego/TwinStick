using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalScript : MonoBehaviour
{
    public Camera cam;

    bool placedObject = false;
    public bool teleportPlayer = false;

    public Vector3 finalPos;

    void Start()
    {
        cam = Camera.main;//sets the refernce to the main camera
    }

    void Update()
    {
        if (placedObject == false)//while object is not placed
        {
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);//gets the mouse position on screen
            transform.position = mousePos;//sets this object's position to the mouse position
        }

        bool lftMousePressed = Input.GetMouseButtonDown(0);  //Variable is set to true when the left mouse button is pressed
        if (lftMousePressed == true)
        {
            placedObject = true;
        }

        if (placedObject == true)
        {
            teleportPlayer = true;
            finalPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);//stores the final positon of the portal object for used by the player script
            finalPos = new Vector3(finalPos.x, finalPos.y, 6);//updates the z value of the vector
        }
    }
}
