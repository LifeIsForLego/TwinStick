using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public GameObject healthBar;
    public GameObject healthBar2;
    public GameObject healthBar3;

    public Player player;

    // Update is called once per frame
    void Update()
    {
        if(player.health < 3)//decreases the player's healthbar
        {
            healthBar3.SetActive(false);
            if (player.health < 2)
                healthBar2.SetActive(false);
            if (player.health < 1)
                healthBar.SetActive(false);
        }

        if (player.health > 0)//used to increase player healthbar
        {
            healthBar.SetActive(true);
            if (player.health > 1)
                healthBar2.SetActive(true);
            if (player.health > 2)
                healthBar3.SetActive(true);
        }
    }
}
