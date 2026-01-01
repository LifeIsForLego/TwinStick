using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickCheck : MonoBehaviour
{
    bool lftMousePressed;

    // Update is called once per frame
    void Update()
    {
        lftMousePressed = Input.GetMouseButtonDown(0);  //Variable is set to true when the left mouse button is pressed
        if (lftMousePressed == true)
        {
            GameManager.instance.Restart();//calls the Restart function which loads the level scene
        }
    }
}
