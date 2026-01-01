using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletSpawn : MonoBehaviour
{
    Animator anim;
    private bool lftMousePressed = false;

    // Start is called before the first frame update
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameManager.instance.gamemode == 0)//when unpaused
        {
            lftMousePressed = Input.GetMouseButtonDown(0);  //Variable is set to true when the left mouse button is pressed
            if (lftMousePressed == true)
                anim.SetBool("hasShot", true);//plays a shooting animtion

            else if (Input.GetMouseButtonDown(0) == false)
                anim.SetBool("hasShot", false);//prevents from playing animation
        } 
    }
}
