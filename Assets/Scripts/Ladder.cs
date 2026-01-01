using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ladder : MonoBehaviour
{
    public GameObject exitLadder;
    public GameObject Player;

    public bool ladderCheck = false;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && ladderCheck == true)//if 'E' is pressed while colliding with this ladder object
            Player.transform.position = exitLadder.transform.position;//sets the player position to the poisiton of the exit gameObject

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        ladderCheck = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        ladderCheck = false;
    }
}
