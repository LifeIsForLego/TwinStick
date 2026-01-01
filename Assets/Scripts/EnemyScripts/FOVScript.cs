using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;

public class FOVScript : MonoBehaviour
{

    public float viewRadius;
    public float viewAngle;

    public float soundRadius;

    public bool canSeePlayer;
    bool canHearPlayer = false;
    public bool canShoot = false;
    bool shot = false;

    public LayerMask playerMask;
    public LayerMask obstacleMask;

    GameObject player;

    void Start()
    {
        StartCoroutine("DelayFOV", 0.2f);
        player = GameObject.FindGameObjectWithTag("PlayerTag");
    }


    IEnumerator DelayFOV(float delay)   //used to prevent script from running hundreds of times a second, improves performance
    {
        while (true)
        {
            yield return new WaitForSeconds(delay); //delays exection of FindPlayer for 0.2 seconds
            FindPlayer();
            listenForShot();
        }
    }

    void FindPlayer()
    {
        canSeePlayer = false;
        canShoot = false;
        Collider2D[] playerInRadius = Physics2D.OverlapCircleAll(new Vector2(transform.position.x, transform.position.y), viewRadius, playerMask);//creates an overlap circle at the enemy's position that checks for objects with playerMask
        for (int i = 0; i < playerInRadius.Length; i++)//for every object within the overlap circle
        {
            Transform target = playerInRadius[i].transform;//gets the transform of the overlapping object
            Vector2 playerDirection = (target.position - transform.position).normalized;//gets the direction of the overlapping object
            if (Vector2.Angle(transform.up, playerDirection) < viewAngle / 2 || canHearPlayer == true)//gets an unsigned angle based on playerDirection, returns true if the angle is less than half of view angle
            {
                float playerDistance = Vector2.Distance(transform.position, target.position);//gets the distance to the player
                if (!Physics2D.Raycast(transform.position, playerDirection, playerDistance, obstacleMask))//sends a raycast in the player direction for playerDistance, raycast can collide with objects of the obstacleMask
                    canSeePlayer = true;//can see player if raycast is successful
            }

            if (Vector2.Angle(transform.up, playerDirection) < viewAngle / 10)//an enemy can shoot when the player enters a much smaller angle
            {
                float playerDistance = Vector2.Distance(transform.position, target.position);
                if (!Physics2D.Raycast(transform.position, playerDirection, playerDistance, obstacleMask))//sends raycast
                    canShoot = true;//if ! raycast can see player
            }
        }
    }


    void listenForShot()
    {
        shot = player.GetComponent<Player>().hasShot;//true when player has shot
        canHearPlayer = false;
        Collider2D[] playerInHearRadius = Physics2D.OverlapCircleAll(new Vector2(transform.position.x, transform.position.y), soundRadius, playerMask);//creates an array of colliders set to all playerMask objects within the overlap circle
        if (playerInHearRadius.Length > 0 && shot == true)//if player shoots within overlap circle
            this.canHearPlayer = true;//enemies can hear the player shooting
    }
}